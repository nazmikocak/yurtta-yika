using YurttaYika.Entity.DTOs;
using YurttaYika.Entity.Exceptions;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IRepositoryManager _repositoryManager;


        public AuthService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }


        public async Task SignUpAsync(UserForSignUpDto dto)
        {
            var existingUser = await _repositoryManager.User.GetUserByEmailAsync(dto.Email);

            if (existingUser is not null)
            {
                throw new BadRequestException("Email is already registered.", ErrorCodes.BadRequest);
            }

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                NationalNumber = dto.NationalNumber,
                DormitoryId = dto.DormitoryId,
                RoleId = 4,
                PasswordHash = PasswordHelper.HashPassword(dto.Password)
            };

            await _repositoryManager.User.CreateAsync(user);
        }


        public async Task<User> SignInAsync(UserForSignInDto dto)
        {
            var user = await _repositoryManager.User.GetUserByEmailAsync(dto.Email)
                ?? throw new BadRequestException("Invalid email or password.", ErrorCodes.BadRequest);

            if (!PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash)) 
            {
                throw new Exception("Invalid email or password.");
            }

            return user;
        }
    }
}