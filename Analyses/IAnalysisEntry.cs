using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public interface IAnalysisEntry
    {
        int Id { get; set; }
        int MorId { get; set; }
        string Name { get; set; }
        string DefaultTimePeriod { get; }
        List<TimePeriodEntry> TimePeriods { get; set; }
        List<string> Processes { get; set; }
        List<string> Factories { get; set; }
    }
}