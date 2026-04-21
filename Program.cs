using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Reflection;
using Newtonsoft.Json;

namespace FcsFactoryLoader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var watch = new Stopwatch();

            var fcsApi = new FcsApi();

            Console.WriteLine("[LOG] Starting loader...");
            Console.WriteLine($"[LOG] Connection: {FcsMorHelper.ConnectionString}");

            TruncateBackendData();

            var analysisTypes = FcsAnalysisHelper.GetAnalysisTypes();
            Console.WriteLine($"[LOG] GetAnalysisTypes() returned {analysisTypes.Count} type(s)");
            analysisTypes.ForEach(analysisType =>
            {
                Console.WriteLine($"[LOG]   AnalysisType: Id={analysisType.Id}, Name={analysisType.Name}, Factories=[{string.Join(";", analysisType.Factories)}], MorTypeId={analysisType.MorTypeId}");
                analysisType.Factories.ForEach(factory =>
                {
                    try
                    {
                        Console.WriteLine($"[LOG]   Getting analysis entry for TypeId={analysisType.Id}, Factory={factory}...");
                        var analysisEntry = FcsAnalysisHelper.GetAnalysisEntry(fcsApi, analysisType.Id, factory);
                        if (analysisEntry == null)
                        {
                            Console.WriteLine($"[LOG]   WARNING: GetAnalysisEntry returned NULL for TypeId={analysisType.Id}, Factory={factory} - skipping");
                            return;
                        }
                        Console.WriteLine($"[LOG]   AnalysisEntry: Id={analysisEntry.Id}, Name={analysisEntry.Name}, MorId={analysisEntry.MorId}");

                        FcsAnalysisHelper.TryAddLatest(analysisEntry, analysisType);
                        Console.WriteLine($"[LOG]   Using MorId={analysisEntry.MorId} from AnalysisEntry");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[LOG]   WARNING: Factory={factory} failed - {ex.InnerException?.Message ?? ex.Message} - skipping");
                    }
                });
            });

            var analysisProcessFeeds = new List<BaseFeed>
            {
                new FactoryToolMetricsFeed(),
                new FactoryDotCalcsFeed(),
                new FactoryProductMetricsFeed(),
               
            };

            var analysisModels = FcsAnalysisHelper.GetAnalysisModels();
            Console.WriteLine($"[LOG] Eligible Analysis model(s): {analysisModels.Count}");
            analysisModels.ForEach(m => Console.WriteLine($"[LOG]   AnalysisModel: Id={m.Id}, TypeId={m.TypeId}, MorId={m.MorId}, Title={m.Title}, Factories=[{string.Join(";", m.Factories)}]"));

            if (analysisModels.Count == 0)
            {
                Console.WriteLine("[LOG] No eligible Analysis rows found.");
            }

            analysisModels.ForEach(analysisModel =>
            {
                Console.WriteLine($"[LOG] Processing Analysis model Id={analysisModel.Id}, Title={analysisModel.Title}...");
                watch.Start();
                var status = "Success";
                try
                {
                    FcsAnalysisHelper.SetStatuses(analysisModel.Id);

                    analysisModel.Factories.ForEach(factory =>
                    {
                        try
                        {
                            Console.WriteLine($"[LOG]   Factory={factory}");
                            var excludedFeeds = FcsAnalysisHelper.GetExcludedFeedsByType(analysisModel.TypeId); // new List<string>()
                            Console.WriteLine($"[LOG]   ExcludedFeeds ({excludedFeeds.Count}): [{string.Join(", ", excludedFeeds)}]");

                        var processWatch = new Stopwatch();

                        var processFeeds = analysisProcessFeeds.FindAll(bf => !excludedFeeds.Contains(bf.Name));
                        Console.WriteLine($"[LOG]   Active processFeeds ({processFeeds.Count}): [{string.Join(", ", processFeeds.ConvertAll(f => f.Name))}]");

                        if (processFeeds.Count > 0)
                        {
                            Console.WriteLine($"[LOG]   Getting process entries for factory={factory}...");
                            var processEntries = FcsAnalysisHelper.GetProcessEntries(fcsApi, analysisModel, factory);
                            Console.WriteLine($"[LOG]   GetProcessEntries returned {processEntries.Count} process(es)");
                            processEntries.ForEach(pe => Console.WriteLine($"[LOG]     Process: {pe.Name}"));
                            processEntries.ForEach(processEntry =>
                        {
                            processWatch.Start();

                            processFeeds.ForEach(typeFeed =>
                            {
                                if (!typeFeed.TryLoad(fcsApi, analysisModel, processEntry, factory)) status = "Failure";
                            });

                            WatchTime($"{processEntry.Name} OData feeds loaded", processWatch);
                        });
                        }

                        WatchTime($"ALL data loaded for {factory} on {analysisModel.Title}", watch);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[LOG]   WARNING: Factory={factory} failed - {ex.InnerException?.Message ?? ex.Message} - skipping");
                        }
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LOG] ERROR in Analysis loop for Id={analysisModel.Id}: {ex.Message}");
                    if (ex.InnerException != null) Console.WriteLine($"[LOG]   InnerException: {ex.InnerException.Message}");
                    Console.WriteLine($"[LOG]   StackTrace: {ex.StackTrace}");
                    status = "Failure";
                }
                finally
                {
                    FcsAnalysisHelper.SetLastLoadDate(analysisModel, status);
                }
            });

            analysisModels.ForEach(FcsAnalysisHelper.SetLatest);

            //Console.ReadLine();
        }

        public static void WatchTime(string message, Stopwatch watch)
        {
            watch.Stop();
            var msg = $"{message} in {watch.Elapsed.TotalSeconds:n3} seconds.";
            Console.WriteLine(msg);
            watch.Reset();
        }

        private static void TruncateBackendData()
        {
            Console.WriteLine("[LOG] Truncating backend metric tables before fresh load...");

            using (var con = new SqlConnection(FcsMorHelper.ConnectionString))
            {
                con.Open();

                var tablesToTruncate = new[]
                {
                    "dbo.Analysis",
                    "dbo.FactoryToolMetrics",
                    "dbo.FactoryProductMetrics",
                    "dbo.FactoryDotCalcs"
                };

                foreach (var table in tablesToTruncate)
                {
                    using (var cmd = new SqlCommand($"TRUNCATE TABLE {table}", con))
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine($"[LOG] Truncated {table}");
                    }
                }
            }
        }
    }

    public class FcsApi
    {
        private const int QuartersForward = 5;
        private static readonly MethodInfo IntelGetWorkWeekMethod;
        private static readonly PropertyInfo IntelWorkWeekIdProperty;

        public HttpClient Client { get; }
        public string BaseUrl { get; }

        public FcsApi()
        {
            Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true, UseDefaultCredentials = true });
            Client.Timeout = TimeSpan.FromMinutes(20);
            BaseUrl = $"{ConfigurationManager.AppSettings["FcsUrl"]}/odata/";
            Console.WriteLine($"[LOG] FCS API BaseUrl: {BaseUrl}");
        }

        static FcsApi()
        {
            try
            {
                var calendarType = Type.GetType("Intel.Business.Finance.Calendar.Calendar, Intel.Calendar", throwOnError: false);
                IntelGetWorkWeekMethod = calendarType?.GetMethod("GetWorkWeek", new[] { typeof(DateTime) });
                var workWeekType = IntelGetWorkWeekMethod?.ReturnType;
                IntelWorkWeekIdProperty = workWeekType?.GetProperty("Id");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LOG] WARNING: Intel.Calendar initialization failed - {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private string GetApi(string sourceApi, string query)
        {
            var url = $"{BaseUrl}{sourceApi}{query}";
            Console.WriteLine($"API URL: {url}");
            return url;
        }

        private string GetDefaultQuery(string process = "", int id = 0, string factory = "")
        {
            var query = (process == "" ? "" : $"?process={process}");
            query += id > 0 ? (query == "" ? $"?id={id}" : $"&id={id}") : "";
            query += factory != "" ? (query == "" ? $"?factory={factory}" : $"&factory={factory}") : "";
            return query;
        }

        private string AppendQueryParam(string query, string paramName, string paramValue)
        {
            if (paramName != "" && paramValue != "")
            {
                var encodedParamValue = Uri.EscapeDataString(paramValue);
                query += query == "" ? $"?{paramName}={encodedParamValue}" : $"&{paramName}={encodedParamValue}";
            }

            return query;
        }

        private string GetJson(string sourceApi, string process = "", int id = 0, string factory = "")
        {
            return GetJson(sourceApi, GetDefaultQuery(process, id, factory));
        }

        private string GetJson(string sourceApi, string query)
        {
            return Client.GetStringAsync(GetApi(sourceApi, query)).Result;
        }

        private string GetIntelWorkWeek(DateTime date)
        {
            try
            {
                var workWeek = IntelGetWorkWeekMethod?.Invoke(null, new object[] { date });
                var workWeekId = IntelWorkWeekIdProperty?.GetValue(workWeek)?.ToString();

                if (!string.IsNullOrWhiteSpace(workWeekId))
                {
                    return workWeekId.Trim();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LOG] WARNING: Intel.Calendar lookup failed - {ex.InnerException?.Message ?? ex.Message}");
            }

            // Fallback keeps the loader running if the Intel calendar assembly is unavailable.
            var fallbackWeek = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return $"{date.Year} W{fallbackWeek:00}";
        }

        private (string StartWeek, string EndWeek) ResolveWeekRange(string startWeek = "")
        {
            var today = DateTime.Today;
            var resolvedStartWeek = string.IsNullOrWhiteSpace(startWeek)
                ? GetIntelWorkWeek(today)
                : startWeek.Trim();
            var resolvedEndWeek = GetIntelWorkWeek(today.AddMonths(QuartersForward * 3));
            return (resolvedStartWeek, resolvedEndWeek);
        }

        private string AppendWeekRange(string query, string startWeek, string endWeek)
        {
            query = AppendQueryParam(query, "StartWeek", startWeek);
            query = AppendQueryParam(query, "EndWeek", endWeek);
            return query;
        }

        private List<T> GetValues<T>(string sourceApi, string query)
        {
            var response = JsonConvert.DeserializeObject<Results<T>.Response>(GetJson(sourceApi, query));
            return response?.value ?? new List<T>();
        }

        public ProcessEntry GetMorProcessEntry(int morId, string timePeriod, ProcessEntry processEntry)
        {
            return GetMor(morId, timePeriod).Processes.Find(pe => pe.Name == processEntry.Name);
        }

        public MorEntry GetMor(int id = 0, string timePeriod = "")
        {
            var query = GetDefaultQuery(id: id);
            if (!string.IsNullOrEmpty(timePeriod)) query = AppendQueryParam(query, "timePeriod", timePeriod);
            return JsonConvert.DeserializeObject<MorEntry>(GetJson("mor", query));
        }
        
        public RoadEntry GetRoad(string factory, int id = 0)
        {
            return JsonConvert.DeserializeObject<RoadEntry>(GetJson("road", id:id, factory:factory));
        }

        private string MetricsQuery(string process, int id = 0, string factory = "", bool oneTimePeriod = false, bool projectMetrics = false, string timePeriod = "")
        {
            var query = CalcsQuery(process, id, factory, oneTimePeriod, timePeriod);
            if (projectMetrics) query = AppendQueryParam(query, "projectMetrics", "true");
            return query;
        }

        public List<ToolMetricEntry> GetToolMetrics(string process, int id = 0, string factory = "", bool oneTimePeriod = false, bool projectMetrics = false)
        {
            if (!FactoryProcessFilter.IsAllowed(factory, process))
            {
                Console.WriteLine($"[LOG] SKIP OData toolmetrics call: Factory={factory}, Process={process} not allowed by FactoryProcessInclude.");
                return new List<ToolMetricEntry>();
            }

            var weekRange = ResolveWeekRange();
            var query = MetricsQuery(process, id, factory, oneTimePeriod, projectMetrics);
            query = AppendWeekRange(query, weekRange.StartWeek, weekRange.EndWeek);
            return GetValues<ToolMetricEntry>("toolmetrics", query);
        }

        public List<ProductMetricEntry> GetProductMetrics(string process, int id = 0, string factory = "", bool oneTimePeriod = false, bool projectMetrics = false)
        {
            if (!FactoryProcessFilter.IsAllowed(factory, process))
            {
                Console.WriteLine($"[LOG] SKIP OData productmetrics call: Factory={factory}, Process={process} not allowed by FactoryProcessInclude.");
                return new List<ProductMetricEntry>();
            }

            var weekRange = ResolveWeekRange();
            var query = MetricsQuery(process, id, factory, oneTimePeriod, projectMetrics);
            query = AppendWeekRange(query, weekRange.StartWeek, weekRange.EndWeek);
            return GetValues<ProductMetricEntry>("productmetrics", query);
        }
        
        private string CalcsQuery(string process, int id = 0, string factory = "", bool oneTimePeriod = false, string timePeriod = "")
        {
            factory = factory == "MOR" ? "" : factory;
            var query = GetDefaultQuery(process, id:id, factory:factory);
            query = AppendQueryParam(query, "oneTimePeriod", oneTimePeriod.ToString().ToLower());
            if (!string.IsNullOrEmpty(timePeriod)) query = AppendQueryParam(query, "timePeriod", timePeriod);
            return query;
        }

        public List<DotCalcEntry> GetDotCalcs(string process, int id = 0, bool oneTimePeriod = false, string factory = "", string timePeriod = "")
        {
            if (!FactoryProcessFilter.IsAllowed(factory, process))
            {
                Console.WriteLine($"[LOG] SKIP OData dotcalcs call: Factory={factory}, Process={process} not allowed by FactoryProcessInclude.");
                return new List<DotCalcEntry>();
            }

            var weekRange = ResolveWeekRange(timePeriod);
            var query = CalcsQuery(process, id, factory, oneTimePeriod);
            query = AppendWeekRange(query, weekRange.StartWeek, weekRange.EndWeek);
            return GetValues<DotCalcEntry>("dotcalcs", query);
        }
    }

    public class Results<T>
    {
        public class Response
        {
            public List<T> value { get; set; }
        }
    }

    public static class FcsMorHelper
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["DestinationSqlServer"].ConnectionString;

        public static List<ProcessEntry> GetProcessesByType(int typeId, List<ProcessEntry> morProcesses, bool returnAllWhenEmpty = true)
        {
            var processes = new List<string>();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT Process FROM dbo.MorTypeProcess WHERE TypeId = @typeId", con))
                {
                    cmd.Parameters.AddWithValue("@typeId", typeId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            processes.Add(reader["Process"].ToString());
                        }
                    }
                }
            }

            if (processes.Count == 0)
            {
                return returnAllWhenEmpty ? morProcesses : new List<ProcessEntry>();
            }

            var configuredNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            processes.ForEach(p =>
            {
                if (!string.IsNullOrWhiteSpace(p)) configuredNames.Add(p.Trim());
            });

            return morProcesses.FindAll(pe => pe?.Name != null && configuredNames.Contains(pe.Name.Trim()));
        }

    }

    public static class FcsAnalysisHelper
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["DestinationSqlServer"].ConnectionString;
        
        public static List<string> GetExcludedFeedsByType(int typeId)
        {
            var feeds = new List<string>();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT FeedName FROM dbo.FeedTypes FT INNER JOIN dbo.AnalysisTypeFeedExcludes FE ON FE.FeedId = FT.FeedId AND FE.TypeId = @typeId", con))
                {
                    cmd.Parameters.AddWithValue("@typeId", typeId);
                    //cmd.CommandType = CommandType.StoredProcedure
                    //cmd.ExecuteNonQuery()
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            feeds.Add(reader["FeedName"].ToString());
                        }
                    }
                }
            }

            return feeds;
        }

        public static List<AnalysisType> GetAnalysisTypes()
        {
            var types = new List<AnalysisType>();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT AT.TypeId, AT.TypeName, AT.Factories, AT.ScheduleId, MT.TypeId AS MorTypeId FROM dbo.AnalysisTypes AT INNER JOIN dbo.MorTypes MT ON MT.TypeName = AT.TypeName", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new AnalysisType { Id = int.Parse(reader["TypeId"].ToString()), Name = reader["TypeName"].ToString(), Factories = new List<string>(reader["Factories"].ToString().Split(new []{";"}, StringSplitOptions.RemoveEmptyEntries)), ScheduleId = int.Parse(reader["ScheduleId"].ToString()), MorTypeId = int.Parse(reader["MorTypeId"].ToString())});
                    }
                }
            }

            types.Sort();

            return types;
        }

        public static IAnalysisEntry GetAnalysisEntry(FcsApi fcsApi, int analysisTypeId, string factory, int analysisId = 0)
        {
            return fcsApi.GetRoad(factory, analysisId);
        }

        public static List<ProcessEntry> GetProcessEntries(FcsApi fcsApi, AnalysisModel analysisModel, string factory)
        {
            Console.WriteLine($"[LOG]     GetProcessEntries: TypeId={analysisModel.TypeId}, Factory={factory}, AnalysisId={analysisModel.Id}");
            var analysisEntry = GetAnalysisEntry(fcsApi, analysisModel.TypeId, factory, analysisModel.Id);
            if (analysisEntry == null)
            {
                Console.WriteLine($"[LOG]     WARNING: GetAnalysisEntry returned NULL for TypeId={analysisModel.TypeId}, Factory={factory}");
                return new List<ProcessEntry>();
            }
            Console.WriteLine($"[LOG]     AnalysisEntry: Id={analysisEntry.Id}, MorId={analysisEntry.MorId}, Processes={analysisEntry.Processes?.Count ?? 0}");
           
            var morEntry = fcsApi.GetMor(analysisEntry.MorId);
            Console.WriteLine($"[LOG]     MorEntry: Id={morEntry.Id}, Processes={morEntry.Processes?.Count ?? 0}");
            
            //NOTE: WSA = 2
            if (analysisModel.TypeId == 2) 
                morEntry.Processes.ForEach(pe => pe.DefaultTimePeriod = analysisEntry.DefaultTimePeriod); 

            var morTypeId = GetMorTypeIdByAnalysisType(analysisModel.TypeId);
            var filterCandidates = new List<int> { morEntry.Id, morTypeId, analysisModel.TypeId };
            var configuredByType = new List<ProcessEntry>();
            var selectedFilterTypeId = 0;

            foreach (var candidate in filterCandidates)
            {
                if (candidate <= 0 || selectedFilterTypeId == candidate) continue;
                var candidateConfigured = FcsMorHelper.GetProcessesByType(candidate, morEntry.Processes, false);
                if (candidateConfigured.Count > 0)
                {
                    configuredByType = candidateConfigured;
                    selectedFilterTypeId = candidate;
                    break;
                }
            }

            if (configuredByType.Count == 0)
            {
                // If no MorTypeProcess configuration exists for any key, do not block feed loading.
                configuredByType = morEntry.Processes;
                Console.WriteLine($"[LOG]     WARNING: No MorTypeProcess rows found for MorId={morEntry.Id}, MorTypeId={morTypeId}, AnalysisTypeId={analysisModel.TypeId}. Using MOR processes.");
            }

            var analysisNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            analysisEntry.Processes?.ForEach(p =>
            {
                if (!string.IsNullOrWhiteSpace(p)) analysisNames.Add(p.Trim());
            });

            var matched = configuredByType.FindAll(pe => pe?.Name != null && analysisNames.Contains(pe.Name.Trim()));
            var factoryMatched = FactoryProcessFilter.Apply(factory, matched);
            Console.WriteLine($"[LOG]     MorTypeProcess key={selectedFilterTypeId}, configured: {configuredByType.Count}, matched processes: {matched.Count}, factory-filtered: {factoryMatched.Count}");
            return factoryMatched;
        }

        public static int GetMorTypeIdByAnalysisType(int analysisTypeId)
        {
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT MT.TypeId AS MorTypeId FROM dbo.AnalysisTypes AT INNER JOIN dbo.MorTypes MT ON MT.TypeName = AT.TypeName WHERE AT.TypeId = @analysisTypeId", con))
                {
                    cmd.Parameters.AddWithValue("@analysisTypeId", analysisTypeId);
                    var result = cmd.ExecuteScalar();
                    return result == null || result == DBNull.Value ? 0 : int.Parse(result.ToString());
                }
            }
        }

        public static List<AnalysisModel> GetAnalysisModels()
        {
            var types = new List<AnalysisModel>();

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT M.AnalysisId, M.Title, M.MorId, M.TypeId, MT.Factories, M.LastLoadDate, ST.Frequency FROM dbo.Analysis M INNER JOIN dbo.AnalysisTypes MT ON MT.TypeId = M.TypeId INNER JOIN dbo.ScheduleTypes ST ON ST.ScheduleId = M.ScheduleId WHERE M.LastLoadDate IS NULL OR (ST.ScheduleName != 'Static' AND M.Status != 'Failure' AND M.Latest = 1)", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new AnalysisModel { Id = int.Parse(reader["AnalysisId"].ToString()), Title = reader["Title"].ToString(), MorId = int.Parse(reader["MorId"].ToString()), TypeId = int.Parse(reader["TypeId"].ToString()), Factories = new List<string>(reader["Factories"].ToString().Split(new []{";"}, StringSplitOptions.RemoveEmptyEntries)), LastLoadDate = reader["LastLoadDate"] == DBNull.Value ? null : reader["LastLoadDate"].ToString(), Frequency = byte.Parse(reader["Frequency"].ToString())});
                    }
                }
            }

            types.Sort();

            return types.FindAll(ShouldLoadAnalysis);
        }

        private static bool ShouldLoadAnalysis(AnalysisModel analysisModel)
        {
            return analysisModel.LastLoadDate == null || (DateTime.Now - DateTime.Parse(analysisModel.LastLoadDate, CultureInfo.InvariantCulture)).TotalHours > analysisModel.Frequency;
        }

        private static bool AnalysisExists(int analysisId, int typeId)
        {
            AnalysisModel analysis = null;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT AnalysisId, TypeId FROM dbo.Analysis WHERE AnalysisId = @analysisId AND TypeId = @typeId", con))
                {
                    cmd.Parameters.AddWithValue("@analysisId", analysisId);
                    cmd.Parameters.AddWithValue("@typeId", typeId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            analysis = new AnalysisModel { Id = analysisId, TypeId = int.Parse(reader["TypeId"].ToString()) };
                        }
                    }
                }
            }

            return analysis != null;
        }

        public static void TryAddLatest(IAnalysisEntry analysisEntry, AnalysisType type)
        {
            if (AnalysisExists(analysisEntry.Id, type.Id)) return;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                
                using (var cmd = new SqlCommand("INSERT INTO Analysis (AnalysisId, Title, MorId, TypeId, ScheduleId) VALUES (@analysisId, @title, @morId, @typeId, @scheduleId)", con))
                {
                    cmd.Parameters.AddWithValue("@analysisId", analysisEntry.Id);
                    cmd.Parameters.AddWithValue("@morId", analysisEntry.MorId);
                    cmd.Parameters.AddWithValue("@title", analysisEntry.Name);
                    cmd.Parameters.AddWithValue("@typeId", type.Id);
                    cmd.Parameters.AddWithValue("@scheduleId", type.ScheduleId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SetStatuses(int analysisId)
        {
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("UPDATE Analysis SET Status = 'Loading' WHERE AnalysisId = @analysisId", con))
                {
                    cmd.Parameters.AddWithValue("@analysisId", analysisId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand("DELETE FROM FeedStatus WHERE Id = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", analysisId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SetLastLoadDate(AnalysisModel analysisModel, string status)
        {
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("UPDATE Analysis SET LastLoadDate = @lastLoadDate, Status = @status WHERE AnalysisId = @analysisId", con))
                {
                    cmd.Parameters.AddWithValue("@lastLoadDate", DateTime.Today);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@analysisId", analysisModel.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SetLatest(AnalysisModel analysisModel)
        {
            if (!IsLatest(analysisModel)) return;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("UPDATE Analysis SET Latest = 0 WHERE TypeId = @typeId", con))
                {
                    cmd.Parameters.AddWithValue("@typeId", analysisModel.TypeId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand("UPDATE Analysis SET Latest = 1 WHERE AnalysisId = @analysisId", con))
                {
                    cmd.Parameters.AddWithValue("@analysisId", analysisModel.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static bool IsLatest(AnalysisModel analysisModel)
        {
            var latest = true;

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("SELECT 1 FROM dbo.Analysis WHERE AnalysisId > @analysisId AND TypeId = @typeId", con))
                {
                    cmd.Parameters.AddWithValue("@analysisId", analysisModel.Id);
                    cmd.Parameters.AddWithValue("@typeId", analysisModel.TypeId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            latest = false;
                        }
                    }
                }
            }

            return latest;
        }
    }

    public static class FactoryProcessFilter
    {
        private static readonly Dictionary<string, HashSet<string>> IncludeMap = LoadIncludeMapFromDb();

        public static bool IsAllowed(string factory, string process)
        {
            if (string.IsNullOrWhiteSpace(factory) || string.IsNullOrWhiteSpace(process)) return true;

            if (!IncludeMap.TryGetValue(factory.Trim(), out var allowedProcesses) || allowedProcesses.Count == 0)
            {
                return true;
            }

            return allowedProcesses.Contains(process.Trim());
        }

        public static List<ProcessEntry> Apply(string factory, List<ProcessEntry> processEntries)
        {
            if (processEntries == null || processEntries.Count == 0) return processEntries ?? new List<ProcessEntry>();
            if (string.IsNullOrWhiteSpace(factory)) return processEntries;

            if (!IncludeMap.TryGetValue(factory.Trim(), out var allowedProcesses) || allowedProcesses.Count == 0)
            {
                return processEntries;
            }

            return processEntries.FindAll(processEntry => processEntry?.Name != null && allowedProcesses.Contains(processEntry.Name.Trim()));
        }

        private static Dictionary<string, HashSet<string>> LoadIncludeMapFromDb()
        {
            var includeMap = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var con = new SqlConnection(FcsAnalysisHelper.ConnectionString))
                {
                    con.Open();

                    using (var cmd = new SqlCommand("SELECT Factory, Process FROM dbo.FactoryProcessInclude", con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var factory = reader["Factory"]?.ToString()?.Trim();
                            var process = reader["Process"]?.ToString()?.Trim();

                            if (string.IsNullOrWhiteSpace(factory) || string.IsNullOrWhiteSpace(process)) continue;

                            if (!includeMap.TryGetValue(factory, out var allowed))
                            {
                                allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                includeMap[factory] = allowed;
                            }

                            allowed.Add(process);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LOG]     WARNING: FactoryProcessInclude lookup failed - {ex.InnerException?.Message ?? ex.Message}. No factory process filter applied.");
            }

            return includeMap;
        }
    }

    public class AnalysisType : IComparable<AnalysisType>
    {
        public int Id { get; set;  }
        public string Name { get; set;  }
        public List<string> Factories { get; set;  }
        public int ScheduleId { get; set;  }
        public int MorTypeId { get; set;  }

        public int CompareTo(AnalysisType other)
        {
            return Id.CompareTo(other.Id);
        }
    }

    public interface IModel
    {
        int Id { get; set; }
        int MorId { get; set; }
        string Title { get; set; }
        int TypeId { get; set; }
        List<string> Factories { get; set; }
        string LastLoadDate { get; set; }
        byte Frequency { get; set; }
    }

    public class AnalysisModel : IComparable<AnalysisModel>, IModel
    {
        public int Id { get; set;  }
        public int MorId { get; set;  }
        public string Title { get; set;  }
        public int TypeId { get; set;  }
        public List<string> Factories { get; set;  }
        public string LastLoadDate { get; set;  }
        public byte Frequency { get; set;  }

        public int CompareTo(AnalysisModel other)
        {
            var compareTo = TypeId.CompareTo(other.TypeId);
            if (compareTo == 0) compareTo = Id.CompareTo(other.Id);
            return compareTo;
        }
    }

    public class ScheduleType : IComparable<ScheduleType>
    {
        public int Id { get; set;  }
        public string Name { get; set;  }
        public byte Frequency { get; set;  }

        public int CompareTo(ScheduleType other)
        {
            return Id.CompareTo(other.Id);
        }
    }

    public abstract class BaseFeed
    {
        public string Name { get; }
        public int Id { get; }

        protected BaseFeed(string name, int id)
        {
            Name = name;
            Id = id;
        }

        public bool TryLoad(FcsApi fcsApi, IModel model, ProcessEntry processEntry = null, string factory = null)
        {
            var loaded = true;
            var watch = new Stopwatch();
            watch.Start();
            try
            {
                if (!FactoryProcessFilter.IsAllowed(factory, processEntry?.Name))
                {
                    Console.WriteLine($"[LOG] SKIP {Name}: Factory={factory ?? "ALL"}, Process={processEntry?.Name ?? "ALL"} not allowed by FactoryProcessInclude.");
                    return true;
                }

                //TODO: What about analysis feed status?
                AddFeedStatus(model.Id, Id, processEntry, factory);
                RefreshData(fcsApi, model, processEntry);
                SetStatusAndLoadDate(model.Id, Id, "Success", processEntry, factory:factory);
            }
            catch (Exception e)
            {
                Console.WriteLine($"[LOG] ERROR in TryLoad {Name}: {e.Message}");
                if (e.InnerException != null) Console.WriteLine($"[LOG]   InnerException: {e.InnerException.Message}");
                SetStatusAndLoadDate(model.Id, Id, "Failure", processEntry, e.InnerException?.Message ?? e.Message);
                loaded = false;
            }
            watch.Stop();
            Console.WriteLine($"{processEntry?.Name ?? "Feed"} {Name}, loaded in {watch.Elapsed.TotalSeconds:n3} seconds.");
            return loaded;
        }
        
        private void AddFeedStatus(int id, int feedId, ProcessEntry processEntry = null, string factory = null)
        {
            if (feedId == 0) return;
            using (var con = new SqlConnection(FcsMorHelper.ConnectionString))
            {
                con.Open();
                
                using (var cmd = new SqlCommand("INSERT INTO FeedStatus (Id, Process, Factory, FeedId, Status) VALUES (@id, @process, @factory, @feedId, 'Loading')", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@process", processEntry?.Name ?? "ALL");
                    cmd.Parameters.AddWithValue("@factory", factory ?? "ALL");
                    cmd.Parameters.AddWithValue("@feedId", feedId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void SetStatusAndLoadDate(int id, int feedId, string status, ProcessEntry processEntry = null, string message = "", string factory = null)
        {
            if (feedId == 0) return;
            using (var con = new SqlConnection(FcsMorHelper.ConnectionString))
            {
                con.Open();

                using (var cmd = new SqlCommand("UPDATE FeedStatus SET Status = @status, LoadedDate = GETDATE(), Message = @message WHERE Id = @id AND Process = @process AND FeedId = @feedId AND Factory = @factory", con))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@message", TryShortenMessage(message));
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@process", processEntry?.Name ?? "ALL");
                    cmd.Parameters.AddWithValue("@feedId", feedId);
                    cmd.Parameters.AddWithValue("@factory", factory ?? "ALL");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string TryShortenMessage(string message)
        {
            const int maxLength = 1000;

            message = message.Replace("\n", string.Empty).Replace("\r", string.Empty);
            
            if (message.Length > maxLength)
                message = message.Substring(0, maxLength - 3) + "...";

            return message;
        }

        protected abstract void RefreshData(FcsApi fcsApi, IModel model, ProcessEntry processEntry);
    }

    public class FactoryToolMetricsFeed  : BaseFeed
    {
        public bool OneTimePeriod { get; }

        public FactoryToolMetricsFeed(bool oneTimePeriod = false) : this("FactoryToolMetrics", 13, oneTimePeriod) { }
        protected FactoryToolMetricsFeed(string feedName, int feedId, bool oneTimePeriod = false) : base(feedName, feedId)
        {
            OneTimePeriod = oneTimePeriod;
        }

        protected override void RefreshData(FcsApi fcsApi, IModel model, ProcessEntry processEntry)
        {
            //NOTE: Availability, EFL, PC
            var dataTable = GetDataTable();

            model.Factories.ForEach(factory =>
            {
                dataTable.DeleteFactoryProcessRows(model.MorId, factory, processEntry.Name);

                GetToolMetrics(fcsApi, model, processEntry, factory).ForEach(toolMetric =>
                {
                    if (!FactoryProcessFilter.IsAllowed(factory, toolMetric.Process))
                    {
                        Console.WriteLine($"[LOG]   SKIP FactoryToolMetrics row: Factory={factory}, Process={toolMetric.Process} not allowed by FactoryProcessInclude.");
                        return;
                    }

                    if (OneTimePeriod)
                    {
                        dataTable.AddRow(model.MorId, factory, toolMetric.Process, toolMetric.Tool, toolMetric.Metric, processEntry.DefaultTimePeriod, toolMetric.Value);
                    }
                    else
                    {
                        toolMetric.TimeValues.ForEach(tv =>
                        {
                            dataTable.AddRow(model.MorId, factory, toolMetric.Process, toolMetric.Tool, toolMetric.Metric, tv.Time, tv.Value);
                        });
                    }
                });
            });

            dataTable.WriteToDb();
        }

        protected virtual FactoryToolMetricsDataTable GetDataTable()
        {
            return new FactoryToolMetricsDataTable();
        }

        protected virtual List<ToolMetricEntry> GetToolMetrics(FcsApi fcsApi, IModel model, ProcessEntry processEntry, string factory)
        {
            return fcsApi.GetToolMetrics(processEntry.Name, model.MorId, factory, OneTimePeriod);
        }
    }

    public class FactoryProductMetricsFeed : BaseFeed
    {
        public bool OneTimePeriod { get; }

        public FactoryProductMetricsFeed(bool oneTimePeriod = false) : this("FactoryProductMetrics", 15, oneTimePeriod) { }
        protected FactoryProductMetricsFeed(string feedName, int feedId, bool oneTimePeriod = false) : 
            base(feedName, feedId)
        {
            OneTimePeriod = oneTimePeriod;
        }

        protected override void RefreshData(FcsApi fcsApi, IModel model, ProcessEntry processEntry)
        {
            //NOTE: Run Rate
            var dataTable = GetDataTable();

            model.Factories.ForEach(factory =>
            {
                dataTable.DeleteFactoryProcessRows(model.MorId, factory, processEntry.Name);

                GetProductMetrics(fcsApi, model, processEntry, factory).ForEach(productMetric =>
                {
                    if (!FactoryProcessFilter.IsAllowed(factory, productMetric.Process))
                    {
                        Console.WriteLine($"[LOG]   SKIP FactoryProductMetrics row: Factory={factory}, Process={productMetric.Process} not allowed by FactoryProcessInclude.");
                        return;
                    }

                    if (OneTimePeriod)
                    {
                        dataTable.AddRow(model.MorId, factory, productMetric.Process, productMetric.Dot, productMetric.ProductGroup, productMetric.Tool, productMetric.Step, productMetric.Metric, processEntry.DefaultTimePeriod, productMetric.Value);
                    }
                    else
                    {
                        productMetric.TimeValues.ForEach(tv =>
                        {
                            dataTable.AddRow(model.MorId, factory, productMetric.Process, productMetric.Dot, productMetric.ProductGroup, productMetric.Tool, productMetric.Step, productMetric.Metric, tv.Time, tv.Value);
                        });
                    }
                });
            });

            dataTable.WriteToDb();
        }

        protected virtual FactoryProductMetricsDataTable GetDataTable()
        {
            return new FactoryProductMetricsDataTable();
        }

        protected virtual List<ProductMetricEntry> GetProductMetrics(FcsApi fcsApi, IModel model, ProcessEntry processEntry, string factory)
        {
            return fcsApi.GetProductMetrics(processEntry.Name, model.MorId, factory, OneTimePeriod);
        }
    }

    public class FactoryDotCalcsFeed : BaseFeed
    {
        public bool OneTimePeriod { get; }
        public string TimePeriod { get; }

        public FactoryDotCalcsFeed(bool oneTimePeriod = false, string timePeriod = "") : base("FactoryDotCalcs", 37)
        {
            OneTimePeriod = oneTimePeriod;
            TimePeriod = OneTimePeriod ? timePeriod : "";
        }

        protected override void RefreshData(FcsApi fcsApi, IModel model, ProcessEntry processEntry)
        {
            //NOTE: Dot USC, etc.
             var dataTable = new FactoryDotCalcsDataTable();
            
            model.Factories.ForEach(factory =>
            {
                dataTable.DeleteFactoryProcessRows(model.MorId, factory, processEntry.Name);

                if (OneTimePeriod) processEntry = fcsApi.GetMorProcessEntry(model.MorId, TimePeriod, processEntry);

                fcsApi.GetDotCalcs(processEntry.Name, model.MorId, oneTimePeriod:OneTimePeriod, timePeriod:"", factory:factory).FindAll(dotCalc => dotCalc.Metric == "Dot Step Count").ForEach(dotCalc =>
                {
                    if (!FactoryProcessFilter.IsAllowed(factory, dotCalc.Process))
                    {
                        Console.WriteLine($"[LOG]   SKIP FactoryDotCalcs row: Factory={factory}, Process={dotCalc.Process} not allowed by FactoryProcessInclude.");
                        return;
                    }

                    if (OneTimePeriod)
                    {
                        dataTable.AddRow(model.MorId, factory, dotCalc.Process, dotCalc.Dot, dotCalc.Tool, dotCalc.FuncArea, dotCalc.Metric, processEntry.DefaultTimePeriod, dotCalc.Value);
                    }
                    else
                    {
                        dotCalc.TimeValues.ForEach(tv =>
                        {
                            dataTable.AddRow(model.MorId, factory, dotCalc.Process, dotCalc.Dot, dotCalc.Tool, dotCalc.FuncArea, dotCalc.Metric, tv.Time, tv.Value);
                        });
                    }
                });
            });
                    
            dataTable.WriteToDb();
        }
    }

    public abstract class BaseDataTable
    {
        protected internal const int Timeout = 300;
        private static string ConnectionString => FcsMorHelper.ConnectionString;
        public string TableName { get; }
        public DataTable Table { get; } = new DataTable();
        public abstract string ColumnDefinitions { get; }
        protected BaseDataTable(string tableName)
        {
            TableName = tableName;
        }
        public void WriteToDb()
        {
            using (var writer = new SqlBulkCopy(ConnectionString))
            {
                writer.BulkCopyTimeout = Timeout;
                writer.DestinationTableName = TableName;
                writer.WriteToServer(Table);
                writer.Close();
            }
        }
        public void DeleteFactoryProcessRows(int morId, string factoryName, string processName)
        {
            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand($"DELETE FROM {TableName} WHERE MorId = @morId AND Factory = @factory AND Process = @process", con))
                {
                    cmd.CommandTimeout = Timeout;
                    cmd.Parameters.AddWithValue("@morId", morId);
                    cmd.Parameters.AddWithValue("@factory", factoryName);
                    cmd.Parameters.AddWithValue("@process", processName);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
    public class FactoryDotCalcsDataTable : BaseDataTable
    {
        public override string ColumnDefinitions
        {
            get
            {
                return @"[MorId] [int] NOT NULL,
                     [Factory] [nvarchar](100) NOT NULL,
                     [Process] [nvarchar](100) NOT NULL,
                     [Dot] [nvarchar](100) NOT NULL,
                     [Tool] [nvarchar](100) NOT NULL,
                     [FuncArea] [nvarchar](100) NOT NULL,
                     [Metric] [nvarchar](100) NOT NULL,
                     [TimePeriod] [nvarchar](10) NOT NULL,
                     [Value] [decimal](20, 5) NOT NULL";
            }
        }
        public FactoryDotCalcsDataTable() : base("FactoryDotCalcs")
        {
            Table.Columns.Add("MorId", typeof(int));
            Table.Columns.Add("Factory", typeof(string));
            Table.Columns.Add("Process", typeof(string));
            Table.Columns.Add("Dot", typeof(string));
            Table.Columns.Add("Tool", typeof(string));
            Table.Columns.Add("FuncArea", typeof(string));
            Table.Columns.Add("Metric", typeof(string));
            Table.Columns.Add("TimePeriod", typeof(string));
            Table.Columns.Add("Value", typeof(decimal));
        }
        public void AddRow(int morId, string factory, string process, string dot, string tool, string funcArea, string metric, string timePeriod, decimal value)
        {
            var row = Table.NewRow();
            row["MorId"] = morId;
            row["Factory"] = factory;
            row["Process"] = process;
            row["Dot"] = dot;
            row["Tool"] = tool;
            row["FuncArea"] = funcArea;
            row["Metric"] = metric;
            row["TimePeriod"] = timePeriod;
            row["Value"] = value;
            Table.Rows.Add(row);
        }
    }

    public class FactoryToolMetricsDataTable : BaseDataTable
    {
        public override string ColumnDefinitions
        {
            get
            {
                return @"[MorId] [int] NOT NULL,
                     [Factory] [nvarchar](100) NOT NULL,
                     [Process] [nvarchar](100) NOT NULL,
                     [Tool] [nvarchar](100) NOT NULL,
                     [Metric] [nvarchar](100) NOT NULL,
                         [TimePeriod] [nvarchar](10) NOT NULL,
                     [Value] [decimal](20, 5) NOT NULL";
            }
        }

        public FactoryToolMetricsDataTable() : this("FactoryToolMetrics") { }
        protected FactoryToolMetricsDataTable(string tableName) : base(tableName)
        {
            Table.Columns.Add("MorId", typeof(int));
            Table.Columns.Add("Factory", typeof(string));
            Table.Columns.Add("Process", typeof(string));
            Table.Columns.Add("Tool", typeof(string));
            Table.Columns.Add("Metric", typeof(string));
            Table.Columns.Add("TimePeriod", typeof(string));
            Table.Columns.Add("Value", typeof(decimal));
        }

        public void AddRow(int morId, string factory, string process, string tool, string metric, string timePeriod, decimal value)
        {
            var row = Table.NewRow();
            row["MorId"] = morId;
            row["Factory"] = factory;
            row["Process"] = process;
            row["Tool"] = tool;
            row["Metric"] = metric;
            row["TimePeriod"] = timePeriod;
            row["Value"] = value;
            Table.Rows.Add(row);
        }
    }

    public class FactoryProductMetricsDataTable : BaseDataTable
    {
        public override string ColumnDefinitions
        {
            get
            {
                return @"[MorId] [int] NOT NULL,
                     [Factory] [nvarchar](100) NOT NULL,
                     [Process] [nvarchar](100) NOT NULL,
                     [Dot] [nvarchar](100) NOT NULL,
                     [ProductGroup] [nvarchar](100) NOT NULL,
                     [Tool] [nvarchar](100) NOT NULL,
                     [Step] [nvarchar](100) NOT NULL,
                     [Metric] [nvarchar](100) NOT NULL,
                         [TimePeriod] [nvarchar](10) NOT NULL,
                     [Value] [decimal](20, 5) NOT NULL";
            }
        }

        public FactoryProductMetricsDataTable() : this("FactoryProductMetrics") { }
        protected FactoryProductMetricsDataTable(string tableName) : base(tableName)
        {
            Table.Columns.Add("MorId", typeof(int));
            Table.Columns.Add("Factory", typeof(string));
            Table.Columns.Add("Process", typeof(string));
            Table.Columns.Add("Dot", typeof(string));
            Table.Columns.Add("ProductGroup", typeof(string));
            Table.Columns.Add("Tool", typeof(string));
            Table.Columns.Add("Step", typeof(string));
            Table.Columns.Add("Metric", typeof(string));
            Table.Columns.Add("TimePeriod", typeof(string));
            Table.Columns.Add("Value", typeof(decimal));
        }

        public void AddRow(int morId, string factory, string process, string dot, string productGroup, string tool, string step, string metric, string timePeriod, decimal value)
        {
            var row = Table.NewRow();
            row["MorId"] = morId;
            row["Factory"] = factory;
            row["Process"] = process;
            row["Dot"] = dot;
            row["ProductGroup"] = productGroup;
            row["Tool"] = tool;
            row["Step"] = step;
            row["Metric"] = metric;
            row["TimePeriod"] = timePeriod;
            row["Value"] = value;
            Table.Rows.Add(row);
        }
    }



}