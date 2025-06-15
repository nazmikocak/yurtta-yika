using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads the districts.
    /// </summary>
    public interface IDistrictRepository
    {
        /// <summary>
        /// Returns the districts of a province by name.
        /// </summary>
        Task<List<District>?> GetAllByCityIdAsync(Guid cityId, CancellationToken ct = default);
    }
}
