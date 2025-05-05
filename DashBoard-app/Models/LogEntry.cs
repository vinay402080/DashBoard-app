namespace DashBoard_app.Models
{
    // File: ViewModels/Shared/LogEntry.cs
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }
        public string LogLevel { get; set; } // Info, Warning, Error
    }

}
