using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace YurttaYika.Infrastructure.Security;

public sealed class TokenHasher : ITokenHasher
{
    /// <inheritdoc />
    public string CreateToken()
        => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));


    /// <inheritdoc />
    public string Hash(string token)
        => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
