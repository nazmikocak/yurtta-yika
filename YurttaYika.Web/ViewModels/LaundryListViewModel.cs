using YurttaYika.Entity.Models;

namespace YurttaYika.Web.ViewModels
{
    public class LaundryAvailability
    {
        public required Laundry Laundry { get; set; }
        public IEnumerable<DateTime> AvailableSlots { get; set; } = new List<DateTime>();
    }

    public class LaundryListViewModel
    {
        public IEnumerable<LaundryAvailability> LaundriesWithSlots { get; set; } = new List<LaundryAvailability>();
        public DateTime AppointmentDate { get; set; }
        public required string MachineType { get; set; }
    }
}