using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract;

/// <summary>
/// Reads and writes dormitories.
/// </summary>
public interface IDormitoryRepository
{
    /// <summary>
    /// Returns the active dormitories of a district by name.
    /// </summary>
    Task<List<Dormitory>?> GetAllByDistrictIdAsync(Guid districtId, CancellationToken ct = default);
}
