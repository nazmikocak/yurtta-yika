using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    public interface IUserRepository : IRepositoryBase<User>
    {
        Task<User?> GetUserByEmailAsync(string email);

        Task UpdatePasswordAsync(int userId, string passwordHash);
    }
}