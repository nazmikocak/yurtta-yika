using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The bookings and tickets of a student, and the bookings the staff of a dormitory sees and lets in.
    /// </summary>
    public interface IAppointmentService
    {
        /// <summary>
        /// Returns what the booking page starts with: the open laundry rooms, or the reason why the student cannot book.
        /// </summary>
        Task<BookingResponseDto> GetBookingAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the days that can be booked and the times of one day with the free machines.
        /// </summary>
        /// <remarks>
        /// Without a date the first open day is used. For washing and drying together, the drying time is the first one
        /// after the washing ends.
        /// </remarks>
        Task<AvailabilityResponseDto> GetAvailabilityAsync(Guid userId, Guid laundryRoomId, AvailabilityFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the drawing of an open laundry room; it may be up to ten minutes old unless the manager changes it.
        /// </summary>
        Task<LayoutResponseDto> GetLayoutAsync(Guid userId, Guid laundryRoomId, CancellationToken ct = default);

        /// <summary>
        /// Books the chosen machines together and sends a ticket for each.
        /// </summary>
        /// <remarks>The booking stands even when the e-mail cannot be sent; the result tells it.</remarks>
        Task<CreatedAppointmentResponseDto> CreateAsync(Guid userId, CreateAppointmentRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a page of the open or the past bookings.
        /// </summary>
        Task<PaginationResponseDto<AppointmentResponseDto>> GetAllAsync(Guid userId, bool isUpcoming, AppointmentFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a booking with its QR code.
        /// </summary>
        Task<TicketResponseDto> GetTicketAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the tickets of the bookings that were just made together.
        /// </summary>
        Task<BookingCompletedResponseDto> GetCompletedAsync(Guid userId, Guid id, Guid? secondId, bool isEmailSent, CancellationToken ct = default);

        /// <summary>
        /// Cancels a booking before its cancel limit and confirms it by e-mail.
        /// </summary>
        Task CancelAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of the bookings of the dormitory the staff member works in.
        /// </summary>
        Task<PaginationResponseDto<AppointmentResponseDto>> GetAllByDormitoryAsync(Guid userId, DormitoryAppointmentFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a booking of the dormitory the staff member works in.
        /// </summary>
        Task<AppointmentResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Finds the ticket of a scanned or typed code and tells whether it opens the door now.
        /// </summary>
        /// <remarks>Nothing changes. A ticket of another dormitory is reported as not found.</remarks>
        Task<CheckTicketResponseDto> CheckTicketAsync(Guid userId, CheckTicketRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Lets the student of a booking in; a ticket is accepted once and only in its check-in window.
        /// </summary>
        Task<AppointmentResponseDto> CheckInAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Cancels an open booking for the dormitory, also after the cancel limit, and tells the student by e-mail.
        /// </summary>
        Task CancelByDormitoryAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Stores the missed and the completed bookings whose time has passed.
        /// </summary>
        /// <remarks>Lists show the right status without it; this only brings the table up to date.</remarks>
        Task UpdateFinishedAsync(CancellationToken ct = default);
    }
}
