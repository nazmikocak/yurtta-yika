using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace YurttaYika.Infrastructure.Utilities;

/// <summary>
/// Creates the secret values in links and tickets, and the hashes stored in their place.
/// </summary>
public static class TokenHasher
{
    public static string CreateToken()
        => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));


    public static string Hash(string token)
        => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
