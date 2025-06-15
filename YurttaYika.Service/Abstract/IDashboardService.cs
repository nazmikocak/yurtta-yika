using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The page a user sees after signing in, collected from several models.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Returns the dashboard of a super admin.
        /// </summary>
        Task<SuperAdminDashboardResponseDto> GetSuperAdminAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the dashboard of a dormitory manager.
        /// </summary>
        Task<ManagerDashboardResponseDto> GetManagerAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the dashboard of a laundry attendant.
        /// </summary>
        Task<AttendantDashboardResponseDto> GetAttendantAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the dashboard of a student with the next booking.
        /// </summary>
        Task<StudentDashboardResponseDto> GetStudentAsync(Guid userId, CancellationToken ct = default);
    }
}
