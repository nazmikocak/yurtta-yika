using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads the provinces.
    /// </summary>
    public interface ICityRepository
    {
        /// <summary>
        /// Returns all provinces by name.
        /// </summary>
        Task<List<City>?> GetLookupsAsync(CancellationToken ct = default);
    }
}
