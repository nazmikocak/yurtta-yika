using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The page a user sees after signing in, collected from several models.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Returns the content of the dashboard for the role of the user.
        /// </summary>
        Task<DashboardResponseDto> GetAsync(Guid userId, CancellationToken ct = default);
    }
}
