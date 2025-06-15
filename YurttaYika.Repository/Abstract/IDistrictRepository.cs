using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads the districts.
    /// </summary>
    public interface IDistrictRepository
    {
        /// <summary>
        /// Returns the districts by name; only those of a province when one is given.
        /// </summary>
        Task<List<District>?> GetLookupsAsync(Guid? cityId, CancellationToken ct = default);
    }
}
