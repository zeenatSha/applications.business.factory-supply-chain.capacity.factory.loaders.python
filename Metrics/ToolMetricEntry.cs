using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public class ToolMetricEntry
    {
        public string Metric { get; set; }
        public string Process { get; set; }
        public string Tool { get; set; }
        public decimal Value { get; set; }
        public List<TimeValueEntry> TimeValues { get; set;  }
    }
}