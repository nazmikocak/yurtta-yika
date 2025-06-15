using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Keeps the hashes of the links sent by e-mail.
    /// </summary>
    public interface IVerificationTokenRepository
    {
        /// <summary>
        /// Adds a link and cancels the older ones the user has for the same purpose.
        /// </summary>
        Task<VerificationToken> CreateAsync(VerificationToken token, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Uses a link once; returns <c>null</c> when it is unknown, used or expired.
        /// </summary>
        Task<VerificationToken?> UseAsync(string tokenHash, VerificationPurpose purpose, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
