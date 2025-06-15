namespace YurttaYika.Infrastructure.Security
{
    public sealed class PasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 12;

        private static readonly Lazy<string> UnknownAccountHash = new(
            () => BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString(), WorkFactor));


        /// <inheritdoc />
        public string HashPassword(string password)
            => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);


        /// <inheritdoc />
        public bool VerifyPassword(string password, string? hash)
        {
            var isMatch = BCrypt.Net.BCrypt.Verify(password, hash ?? UnknownAccountHash.Value);
            return isMatch && hash is not null;
        }
    }
}
