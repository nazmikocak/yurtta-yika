using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The provinces.
    /// </summary>
    public interface ICityService
    {
        /// <summary>
        /// Returns all provinces by name.
        /// </summary>
        Task<List<LookupResponseDto>> GetLookupsAsync(CancellationToken ct = default);
    }
}
