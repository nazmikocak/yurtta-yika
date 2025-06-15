using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The application of a signed-in student to a dormitory.
    /// </summary>
    public interface IApplicationService
    {
        /// <summary>
        /// Returns what the application form needs, with the values of the last application.
        /// </summary>
        Task<ApplicationFormResponseDto> GetFormAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Applies to a dormitory; a pending application is replaced.
        /// </summary>
        Task CreateAsync(Guid userId, CreateApplicationRequestDto request, CancellationToken ct = default);
    }
}
