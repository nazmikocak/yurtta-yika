using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The students and applications of the dormitory the signed-in manager manages.
    /// </summary>
    public interface IStudentService
    {
        /// <summary>
        /// Returns the number of students by status.
        /// </summary>
        Task<StudentStatsResponseDto> GetStatsAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of students and applications.
        /// </summary>
        Task<PaginationResponseDto<StudentResponseDto>> GetAllAsync(Guid userId, StudentFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a student with the appointment totals.
        /// </summary>
        Task<StudentResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Approves a pending application and tells the student by e-mail.
        /// </summary>
        Task ApproveAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Rejects a pending application and sends the reason to the student by e-mail.
        /// </summary>
        Task RejectAsync(Guid userId, Guid id, RejectApplicationRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sets the room of an approved student; an open room request is closed.
        /// </summary>
        Task UpdateRoomAsync(Guid userId, Guid id, UpdateStudentRoomRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Removes a student from the dormitory; the account stays and can apply again.
        /// </summary>
        /// <remarks>Future bookings are cancelled when it is allowed; otherwise nothing is saved and a conflict is thrown.</remarks>
        Task DeleteAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default);
    }
}
