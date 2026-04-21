using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public class MorEntry
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string ReleaseQtr { get; set; }
        
        public List<TimePeriodEntry> TimePeriods { get; set; }

        public List<ProcessEntry> Processes { get; set; }
        
        public List<MetricType> Metrics { get; set; }
    }
}