using YurttaYika.Entity.Models;

namespace YurttaYika.Web.ViewModels
{
    public class LaundryManagementViewModel
    {
        public Laundry Laundry { get; set; } = new();
        public IEnumerable<Machine> Machines { get; set; } = new List<Machine>();
    }
}