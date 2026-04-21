using System.Collections.Generic;

namespace FcsFactoryLoader
{
    public class ProcessEntry
    {
        public string Name { get; set; }

        public string DefaultTimePeriod { get; set; }

        public string PublishedDate { get; set; }

        public decimal EdbMultiplier { get; set; }

        public decimal AmhsSpaceScalar { get; set; }

        public decimal ToolSpaceScalar { get; set; }

        public List<string> Dots { get; set; }

        public List<CorridorEntry> Corridors { get; set; }

        public List<LinkEntry> LinkTools { get; set; }
    }

    public class CorridorEntry
    {
        public string Name { get; set; }

        public List<MetricEntry> Metrics { get; set; }
    }

    public class MetricEntry
    {
        public string Name { get; set; }

        public List<TimeValueEntry> TimeValues { get; set; }
    }
}