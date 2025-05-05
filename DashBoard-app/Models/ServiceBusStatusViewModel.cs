using Microsoft.Extensions.Logging.Abstractions;

namespace DashBoard_app.Models
{
    public class ServiceBusStatusViewModel
    {
        public string ServiceName { get; set; }
        public bool IsActive { get; set; }
        public string Version { get; set; }
        public DateTime LastMessageTime { get; set; }
        public string StatusMessage { get; set; }

        public int MessagesProcessed { get; set; }
        public double AvgProcessingTime { get; set; }
        public double MaxProcessingTime { get; set; }

        public int DeadLetteredMessages { get; set; }
        public string LatestFailureReason { get; set; }
        public int AlertsTriggered { get; set; }

        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
        public double NetworkUsage { get; set; }

        public List<DependencyStatus> Dependencies { get; set; }
        public List<LogEntry> Logs { get; set; }
        public List<TimeSeriesPoint> MessageTrends { get; set; }
    }

}
