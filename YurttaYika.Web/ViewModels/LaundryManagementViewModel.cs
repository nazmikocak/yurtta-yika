using YurttaYika.Entity.Models;

namespace YurttaYika.Web.Models
{
    public class LaundryManagementViewModel
    {
        public Laundry Laundry { get; set; } = new();
        public IEnumerable<Machine> Machines { get; set; } = new List<Machine>();
    }
}