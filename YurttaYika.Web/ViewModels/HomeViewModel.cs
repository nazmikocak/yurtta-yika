using YurttaYika.Entity.Models;

namespace YurttaYika.Web.ViewModels
{
    public class HomeViewModel
    {
        public IEnumerable<Appointment> ActiveAppointments { get; set; } = new List<Appointment>();

        public IEnumerable<Appointment> PastAppointments { get; set; } = new List<Appointment>();

        public IEnumerable<Laundry> ActiveLaundries { get; set; } = new List<Laundry>();
    }
}