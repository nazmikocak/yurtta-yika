using YurttaYika.Entity.Models;

namespace YurttaYika.Web.ViewModels
{
    public class AdminDashboardViewModel
    {
        public DateTime SelectedDate { get; set; } = DateTime.Today;
        public IEnumerable<Appointment> TodaysAppointments { get; set; } = new List<Appointment>();
        public IEnumerable<LaundryManagementViewModel> LaundryManagements { get; set; } = new List<LaundryManagementViewModel>();
    }
}
