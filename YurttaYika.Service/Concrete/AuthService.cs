using YurttaYika.Entity.DTOs;
using YurttaYika.Entity.Exceptions;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;

namespace YurttaYika.Service.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IPasswordHasher _passwordHasher;


        public AuthService(IRepositoryManager repositoryManager, IPasswordHasher passwordHasher)
        {
            _repositoryManager = repositoryManager;
            _passwordHasher = passwordHasher;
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
                PasswordHash = _passwordHasher.Hash(dto.Password)
            };

            await _repositoryManager.User.CreateAsync(user);
        }


        public async Task<User> SignInAsync(UserForSignInDto dto)
        {
            var user = await _repositoryManager.User.GetUserByEmailAsync(dto.Email)
                ?? throw new BadRequestException("E-posta adresi veya şifre hatalı.", ErrorCodes.InvalidCredentials);

            if (!_passwordHasher.Verify(dto.Password, user.PasswordHash)) 
            {
                throw new BadRequestException("E-posta adresi veya şifre hatalı.", ErrorCodes.InvalidCredentials);
            }

            return user;
        }
    }
}