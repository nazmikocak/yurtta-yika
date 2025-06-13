namespace YurttaYika.Infrastructure.Security;

/// <summary>
/// Creates the secret values in links and tickets, and the hashes stored in their place.
/// </summary>
public interface ITokenHasher
{
    /// <summary>
    /// Returns 256 random bits as 43 characters that need no escaping in an address.
    /// </summary>
    string CreateToken();

    /// <summary>
    /// Returns the SHA-256 hash of a token as 64 lowercase hexadecimal characters.
    /// </summary>
    string Hash(string token);
}
