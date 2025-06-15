namespace YurttaYika.Infrastructure.Caching
{
    /// <summary>
    /// Keeps copies of database data in the memory of the application.
    /// </summary>
    /// <remarks>
    /// Everything is lost when the application restarts. The same instance is returned to every caller, so cached objects
    /// must not be changed.
    /// </remarks>
    public interface ICacheProvider
    {
        /// <summary>
        /// Returns the value stored under <paramref name="key"/>, or <c>null</c> if it does not exist or has expired.
        /// </summary>
        T? Get<T>(string key) where T : class;

        /// <summary>
        /// Stores <paramref name="value"/> under <paramref name="key"/>, replacing any existing value.
        /// </summary>
        /// <param name="expiration">How long the value is kept, counted from now.</param>
        void Set<T>(string key, T value, TimeSpan expiration) where T : class;

        /// <summary>
        /// Removes the value stored under <paramref name="key"/>. A missing key is not an error.
        /// </summary>
        void Remove(string key);
    }
}
