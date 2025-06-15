namespace YurttaYika.Infrastructure.Security
{
    /// <summary>
    /// Hashes passwords with BCrypt.
    /// </summary>
    /// <remarks>BCrypt reads only the first 72 bytes, so longer passwords must be rejected by the request validation.</remarks>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Returns the salted hash to store.
        /// </summary>
        string HashPassword(string password);

        /// <summary>
        /// Checks a password against a stored hash.
        /// </summary>
        /// <remarks>
        /// With a <c>null</c> hash (unknown e-mail, or an account without a password) it does the same amount of work and
        /// returns <c>false</c>, so the response time does not reveal whether the account exists.
        /// </remarks>
        bool VerifyPassword(string password, string? hash);
    }
}
