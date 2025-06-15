using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The days a laundry room is closed.
    /// </summary>
    public interface ILaundryRoomClosureService
    {
        /// <summary>
        /// Returns the closed days of a laundry room from today on.
        /// </summary>
        Task<List<LaundryRoomClosureResponseDto>> GetAllAsync(Guid userId, Guid laundryRoomId, CancellationToken ct = default);

        /// <summary>
        /// Closes a laundry room for one day.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task<LaundryRoomClosureResponseDto> CreateAsync(Guid userId, Guid laundryRoomId, CreateLaundryRoomClosureRequestDto request, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Opens a closed day again.
        /// </summary>
        Task DeleteAsync(Guid userId, Guid laundryRoomId, Guid id, CancellationToken ct = default);
    }
}
