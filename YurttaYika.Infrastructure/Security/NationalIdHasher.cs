using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using YurttaYika.Infrastructure.Settings;

namespace YurttaYika.Infrastructure.Security
{
    public sealed class NationalIdHasher : INationalIdHasher
    {
        private readonly byte[] _key;


        public NationalIdHasher(IOptions<SecuritySettings> settings)
        {
            _key = Convert.FromBase64String(settings.Value.NationalIdHashKey);
        }


        /// <inheritdoc />
        public string Hash(string nationalId)
            => Convert.ToHexStringLower(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(nationalId)));


        /// <inheritdoc />
        public string GetLastDigits(string nationalId)
            => nationalId[^2..];
    }
}
