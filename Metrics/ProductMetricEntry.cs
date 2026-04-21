using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public class ProductMetricEntry
    {
        public string Metric { get; set; }
        public string Process { get; set; }
        public string Dot { get; set; }
        public string Tool { get; set; }
        public string Step { get; set; }
        public string ProductGroup { get; set; }
        public decimal Value { get; set; }
        public List<TimeValueEntry> TimeValues { get; set;  }
    }
}