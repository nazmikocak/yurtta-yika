using YurttaYika.Entity.Models;

namespace YurttaYika.Service.Abstract
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllRolesAsync();
    }
}