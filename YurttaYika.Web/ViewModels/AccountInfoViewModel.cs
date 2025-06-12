using YurttaYika.Entity.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace YurttaYika.Web.ViewModels
{
    public class AccountInfoViewModel
    {
        public User User { get; set; } = new User();

        public SelectList? Dormitories { get; set; }
    }
}