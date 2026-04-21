using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public class RoadEntry : IAnalysisEntry
    {
        public int Id { get; set; }

        public int MorId { get; set; }

        public string Name { get; set; }

        public string PublishedWorkweek { get; set; }

        public string DefaultTimePeriod => PublishedWorkweek;

        public List<TimePeriodEntry> TimePeriods { get; set; }

        public List<string> Processes { get; set; }

        public List<string> Factories { get; set; }
    }
}
