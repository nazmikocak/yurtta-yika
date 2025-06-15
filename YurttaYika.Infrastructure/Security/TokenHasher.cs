using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace YurttaYika.Infrastructure.Security
{
    /// <summary>
    /// Creates the random values in links and cards, and their SHA-256 hashes, which are stored in their place.
    /// </summary>
    public static class TokenHasher
    {
        public static string CreateToken()
            => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));


        public static string Hash(string token)
            => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
