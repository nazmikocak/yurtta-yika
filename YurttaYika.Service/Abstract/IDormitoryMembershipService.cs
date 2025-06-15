using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The links between users and dormitories: applications, students and attendants.
    /// </summary>
    public interface IDormitoryMembershipService
    {
        /// <summary>
        /// Returns what the application form needs, with the values of the last application.
        /// </summary>
        Task<DormitoryMembershipFormResponseDto> GetFormAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Applies to a dormitory; a pending application is replaced.
        /// </summary>
        Task<DormitoryMembershipResponseDto> CreateAsync(Guid userId, CreateDormitoryMembershipRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Asks the dormitory to change the room of an approved student; a new request replaces the open one.
        /// </summary>
        Task<DormitoryMembershipResponseDto> RequestRoomAsync(Guid userId, RequestDormitoryMembershipRoomRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of students by status.
        /// </summary>
        Task<StudentMembershipStatsResponseDto> GetStudentStatsAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of students and applications.
        /// </summary>
        Task<PaginationResponseDto<StudentMembershipResponseDto>> GetAllStudentsAsync(Guid userId, StudentMembershipFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a student with the appointment totals.
        /// </summary>
        Task<StudentMembershipResponseDto> GetStudentAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Approves a pending application and tells the student by e-mail.
        /// </summary>
        Task<StudentMembershipResponseDto> ApproveAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Rejects a pending application and sends the reason to the student by e-mail.
        /// </summary>
        Task<DormitoryMembershipResponseDto> RejectAsync(Guid userId, Guid id, RejectDormitoryMembershipRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sets the room of an approved student; an open room request is closed.
        /// </summary>
        Task<StudentMembershipResponseDto> UpdateRoomAsync(Guid userId, Guid id, UpdateDormitoryMembershipRoomRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Removes a student from the dormitory; the account stays and can apply again.
        /// </summary>
        /// <remarks>Future bookings are cancelled when it is allowed; otherwise nothing is saved and a conflict is thrown.</remarks>
        Task DeleteStudentAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of attendants.
        /// </summary>
        Task<PaginationResponseDto<AttendantMembershipResponseDto>> GetAllAttendantsAsync(Guid userId, AttendantMembershipFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Adds an attendant and sends the invitation.
        /// </summary>
        Task<AttendantMembershipResponseDto> InviteAttendantAsync(Guid userId, InviteAttendantRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sends a new link to an attendant who has not joined yet.
        /// </summary>
        Task ResendInvitationAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Changes the name of an attendant.
        /// </summary>
        Task<AttendantMembershipResponseDto> UpdateAttendantAsync(Guid userId, Guid id, UpdateAttendantRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Deletes the account of an attendant; the card is no longer valid.
        /// </summary>
        Task DeleteAttendantAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns what is printed on the card of an attendant.
        /// </summary>
        Task<AttendantCardResponseDto> GetCardAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Checks the key in the QR code of a card; anyone may ask, so an invalid card gives no name.
        /// </summary>
        Task<CardVerificationResponseDto> VerifyCardAsync(string cardKey, CancellationToken ct = default);
    }
}
