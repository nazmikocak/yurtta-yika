using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads and writes user accounts.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Returns a user with the latest membership.
        /// </summary>
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the user of an e-mail address with the latest membership.
        /// </summary>
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

        /// <summary>
        /// Returns the user a Google or Microsoft account is linked to.
        /// </summary>
        Task<User?> GetByExternalLoginAsync(ExternalProvider provider, string providerUserId, CancellationToken ct = default);

        /// <summary>
        /// Tells whether another account already uses a national id.
        /// </summary>
        Task<bool> ExistsByNationalIdHashAsync(string nationalIdHash, Guid? exceptUserId, CancellationToken ct = default);

        /// <summary>
        /// Adds an account.
        /// </summary>
        Task<User> CreateAsync(User user, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates the name and the e-mail preference.
        /// </summary>
        Task<User> UpdateAsync(User user, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Stores the national id of a user who has none.
        /// </summary>
        Task<User> UpdateNationalIdAsync(Guid id, string nationalIdHash, string nationalIdLastTwo, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Sets a new password.
        /// </summary>
        Task<User> UpdatePasswordAsync(Guid id, string passwordHash, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Marks the e-mail address as verified.
        /// </summary>
        Task<User> VerifyEmailAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Stores the time of the last sign-in.
        /// </summary>
        Task<User> UpdateLastLoginAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Soft deletes a user with the logins, links and memberships.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of all accounts.
        /// </summary>
        Task<List<User>?> GetAllAsync(string? search, UserRole? role, Guid? dormitoryId, bool? isActive, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of accounts that match the filters.
        /// </summary>
        Task<int> GetCountAsync(string? search, UserRole? role, Guid? dormitoryId, bool? isActive, CancellationToken ct = default);

        /// <summary>
        /// Opens or closes an account.
        /// </summary>
        Task<User> UpdateActiveAsync(Guid id, bool isActive, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Returns the students of a dormitory, or everyone, who want announcements by e-mail.
        /// </summary>
        Task<List<User>?> GetAllAnnouncementRecipientsAsync(Guid? dormitoryId, CancellationToken ct = default);
    }
}
