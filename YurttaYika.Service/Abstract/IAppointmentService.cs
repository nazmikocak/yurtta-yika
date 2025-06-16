using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The bookings and tickets of the signed-in student.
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
    }
}
