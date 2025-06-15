using Microsoft.Extensions.Caching.Memory;

namespace YurttaYika.Infrastructure.Caching
{
    public sealed class CacheProvider : ICacheProvider
    {
        private readonly IMemoryCache _cache;


        public CacheProvider(IMemoryCache cache)
        {
            _cache = cache;
        }


        /// <inheritdoc />
        public T? Get<T>(string key) where T : class
            => _cache.Get<T>(key);


        /// <inheritdoc />
        public void Set<T>(string key, T value, TimeSpan expiration) where T : class
            => _cache.Set(key, value, expiration);


        /// <inheritdoc />
        public void Remove(string key)
            => _cache.Remove(key);
    }
}
