namespace DashBoard_app.Models
{
    // File: ViewModels/Shared/DependencyStatus.cs
    public class DependencyStatus
    {
        public string Name { get; set; }
        public bool IsHealthy { get; set; }
        public double LastResponseTime { get; set; }
    }

}
