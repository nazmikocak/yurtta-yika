using System.Buffers.Text;
using System.Security.Cryptography;

namespace YurttaYika.Infrastructure.Utilities
{
    public static class OAuthStateGenerator
    {
        public static string Generate()
            => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
    }
}
