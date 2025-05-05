namespace DashBoard_app.Models
{
    public class DashboardViewModel
    {
        public List<FunctionAppStatusViewModel> FunctionApps { get; set; }
        public List<ServiceBusStatusViewModel> ServiceBuses { get; set; }
    }


}
