using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public class DotCalcEntry
    {
        public string Metric { get; set; }
        public string Process { get; set; }
        public string Dot { get; set; }
        public string Tool { get; set; }
        public string FuncArea { get; set; }
        public decimal Value { get; set; }
        public List<TimeValueEntry> TimeValues { get; set; }
    }
}