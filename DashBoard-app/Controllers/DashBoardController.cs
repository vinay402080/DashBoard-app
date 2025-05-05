using DashBoard_app.Models;
using Microsoft.AspNetCore.Mvc;

namespace DashBoard_app.Controllers
{
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            var model = new DashboardViewModel
            {
                FunctionApps = GetFunctionAppsStatus(),
                ServiceBuses = GetServiceBusesStatus()   // Assume this returns multiple service buses
            };

            return View(model);
        }


        private List<FunctionAppStatusViewModel> GetFunctionAppsStatus()
        {
            return new List<FunctionAppStatusViewModel>
            {
                new FunctionAppStatusViewModel
                {
                    ServiceName = "Function App 1",
                    IsActive = true,
                    Version = "v1.0.0",
                    LastRunTime = DateTime.Now.AddMinutes(-5),
                    StatusMessage = "Active",
                    ExecutionCount = 1234,
                    AvgExecutionTime = 150,
                    MaxExecutionTime = 800,
                    ColdStarts = 3,
                    Failures = 2,
                    LatestError = "TimeoutException",
                    AlertsTriggered = 1,
                    CpuUsage = 30,
                    MemoryUsage = 512,
                    NetworkUsage = 120,
                    Dependencies = new List<DependencyStatus>
                    {
                        new DependencyStatus { Name = "Storage", IsHealthy = true, LastResponseTime = 40 },
                        new DependencyStatus { Name = "API", IsHealthy = false, LastResponseTime = 400 }
                    },
                    Logs = new List<LogEntry>
                    {
                        new LogEntry { Timestamp = DateTime.Now.AddMinutes(-1), Message = "Function executed", LogLevel = "Info" }
                    },
                    ExecutionTrends = new List<TimeSeriesPoint>
                    {
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-10), Value = 100 },
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-5), Value = 150 }
                    }
                },

                new FunctionAppStatusViewModel
                {
                    ServiceName = "Function App 2",
                    IsActive = false,
                    Version = "v1.1.0",
                    LastRunTime = DateTime.Now.AddMinutes(-15),
                    StatusMessage = "Inactive",
                    ExecutionCount = 512,
                    AvgExecutionTime = 180,
                    MaxExecutionTime = 950,
                    ColdStarts = 5,
                    Failures = 4,
                    LatestError = "NullReferenceException",
                    AlertsTriggered = 2,
                    CpuUsage = 20,
                    MemoryUsage = 600,
                    NetworkUsage = 90,
                    Dependencies = new List<DependencyStatus>
                    {
                        new DependencyStatus { Name = "DB", IsHealthy = true, LastResponseTime = 50 },
                        new DependencyStatus { Name = "Auth API", IsHealthy = true, LastResponseTime = 110 }
                    },
                    Logs = new List<LogEntry>
                    {
                        new LogEntry { Timestamp = DateTime.Now.AddMinutes(-10), Message = "Stopped by user", LogLevel = "Warning" }
                    },
                    ExecutionTrends = new List<TimeSeriesPoint>
                    {
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-20), Value = 200 },
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-15), Value = 80 }
                    }
                },

                new FunctionAppStatusViewModel
                {
                    ServiceName = "Function App 3",
                    IsActive = true,
                    Version = "v1.2.3",
                    LastRunTime = DateTime.Now.AddMinutes(-2),
                    StatusMessage = "Active",
                    ExecutionCount = 2000,
                    AvgExecutionTime = 120,
                    MaxExecutionTime = 600,
                    ColdStarts = 2,
                    Failures = 1,
                    LatestError = "None",
                    AlertsTriggered = 0,
                    CpuUsage = 35,
                    MemoryUsage = 450,
                    NetworkUsage = 150,
                    Dependencies = new List<DependencyStatus>
                    {
                        new DependencyStatus { Name = "Queue", IsHealthy = true, LastResponseTime = 30 },
                        new DependencyStatus { Name = "Blob", IsHealthy = true, LastResponseTime = 20 }
                    },
                    Logs = new List<LogEntry>
                    {
                        new LogEntry { Timestamp = DateTime.Now.AddMinutes(-2), Message = "Function triggered by timer", LogLevel = "Info" }
                    },
                    ExecutionTrends = new List<TimeSeriesPoint>
                    {
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-10), Value = 110 },
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-2), Value = 170 }
                    }
                }
            };
        }


        private List<ServiceBusStatusViewModel> GetServiceBusesStatus()
        {
            return new List<ServiceBusStatusViewModel>
            {
                new ServiceBusStatusViewModel
                {
                    ServiceName = "Service Bus 1",
                    IsActive = true,
                    Version = "v2.0.0",
                    LastMessageTime = DateTime.Now.AddMinutes(-2),
                    StatusMessage = "Operational",
                    MessagesProcessed = 5000,
                    AvgProcessingTime = 90,
                    MaxProcessingTime = 350,
                    DeadLetteredMessages = 4,
                    LatestFailureReason = "Dead-lettered due to validation",
                    AlertsTriggered = 2,
                    CpuUsage = 20,
                    MemoryUsage = 256,
                    NetworkUsage = 80,
                    Dependencies = new List<DependencyStatus>
                    {
                        new DependencyStatus { Name = "Audit DB", IsHealthy = true, LastResponseTime = 60 }
                    },
                    Logs = new List<LogEntry>
                    {
                        new LogEntry { Timestamp = DateTime.Now.AddMinutes(-3), Message = "Message processed", LogLevel = "Info" }
                    },
                    MessageTrends = new List<TimeSeriesPoint>
                    {
                        new TimeSeriesPoint { Timestamp = DateTime.Now.AddMinutes(-10), Value = 200 },
                        new TimeSeriesPoint { Timestamp = DateTime.Now, Value = 220 }
                    }
                },


            };
        }

        public IActionResult FunctionAppDetails(string id)
        {
            var app = GetFunctionAppsStatus().FirstOrDefault(f => f.ServiceName == id);
            if (app == null) return NotFound();
            return View(app);
        }

        public IActionResult ServiceBusDetails(string id)
        {
            var bus = GetServiceBusesStatus().FirstOrDefault(b => b.ServiceName == id);
            if (bus == null) return NotFound();
            return View(bus);
        }


    }

}
