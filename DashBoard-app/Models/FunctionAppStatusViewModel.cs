using Microsoft.Extensions.Logging.Abstractions;

namespace DashBoard_app.Models
{
    public class FunctionAppStatusViewModel
    {
        public string ServiceName { get; set; }
        public bool IsActive { get; set; }
        public string Version { get; set; }
        public DateTime LastRunTime { get; set; }
        public string StatusMessage { get; set; }

        public int ExecutionCount { get; set; }
        public double AvgExecutionTime { get; set; }
        public double MaxExecutionTime { get; set; }
        public int ColdStarts { get; set; }

        public int Failures { get; set; }
        public string LatestError { get; set; }
        public int AlertsTriggered { get; set; }

        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
        public double NetworkUsage { get; set; }

        public List<DependencyStatus> Dependencies { get; set; }
        public List<LogEntry> Logs { get; set; }
        public List<TimeSeriesPoint> ExecutionTrends { get; set; }
    }

}
