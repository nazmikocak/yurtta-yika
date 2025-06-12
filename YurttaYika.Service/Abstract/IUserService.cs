using YurttaYika.Entity.DTOs;
using YurttaYika.Entity.Models;

namespace YurttaYika.Service.Abstract
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<User> GetUserByIdAsync(int userId);

        Task UpdateUserAsync(int userId, User userForUpdate);

        Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    }
}