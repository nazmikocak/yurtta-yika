using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete
{
    public class RoleService : IRoleService
    {
        private readonly IRepositoryManager _repositoryManager;


        public RoleService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }


        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _repositoryManager.Role.GetAllAsync();
        }
    }
}