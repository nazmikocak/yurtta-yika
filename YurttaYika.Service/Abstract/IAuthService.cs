using YurttaYika.Entity.DTOs;
using YurttaYika.Entity.Models;

namespace YurttaYika.Service.Abstract
{
    public interface IAuthService
    {
        Task SignUpAsync(UserForSignUpDto userForSignUpDto);

        Task<User> SignInAsync(UserForSignInDto userForSignInDto);
    }
}