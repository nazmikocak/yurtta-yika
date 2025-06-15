using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Links Google and Microsoft accounts to users.
    /// </summary>
    public interface IExternalLoginRepository
    {
        /// <summary>
        /// Links a provider account to a user.
        /// </summary>
        Task<ExternalLogin> CreateAsync(ExternalLogin login, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
