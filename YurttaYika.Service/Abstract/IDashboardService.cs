using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The page a user sees after signing in, collected from several models.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Returns the totals of all dormitories and the ones that need attention.
        /// </summary>
        Task<SuperAdminDashboardResponseDto> GetSuperAdminAsync(CancellationToken ct = default);

        /// <summary>
        /// Returns the bookings of today, the state of the machines and the waiting students of a dormitory.
        /// </summary>
        Task<ManagerDashboardResponseDto> GetManagerAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the bookings of today and the next students of a dormitory.
        /// </summary>
        Task<AttendantDashboardResponseDto> GetAttendantAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the next booking, the idle machines and the last announcement of a student.
        /// </summary>
        Task<StudentDashboardResponseDto> GetStudentAsync(Guid userId, CancellationToken ct = default);
    }
}
