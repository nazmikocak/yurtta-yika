using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The lists a student picks the dormitory from.
    /// </summary>
    public interface ILocationService
    {
        /// <summary>
        /// Returns all provinces by name.
        /// </summary>
        Task<IReadOnlyList<CityResponseDto>> GetCitiesAsync(CancellationToken ct = default);

        /// <summary>
        /// Returns the districts of a province by name.
        /// </summary>
        Task<IReadOnlyList<DistrictResponseDto>> GetDistrictsAsync(Guid cityId, CancellationToken ct = default);

        /// <summary>
        /// Returns the dormitories of a district that accept students.
        /// </summary>
        Task<IReadOnlyList<DormitoryOptionResponseDto>> GetDormitoriesAsync(Guid districtId, CancellationToken ct = default);
    }
}
