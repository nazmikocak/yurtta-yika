using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The districts of the provinces.
    /// </summary>
    public interface IDistrictService
    {
        /// <summary>
        /// Returns the districts of a province by name.
        /// </summary>
        Task<List<LookupResponseDto>> GetLookupsAsync(Guid? cityId, CancellationToken ct = default);
    }
}
