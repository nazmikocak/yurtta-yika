using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Laundry rooms of a dormitory: their opening hours, booking rules, closed days and drawing.
    /// </summary>
    public interface ILaundryRoomService
    {
        /// <summary>
        /// Returns the laundry rooms of the manager's dormitory with today's opening hours.
        /// </summary>
        Task<List<LaundryRoomResponseDto>> GetAllAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Adds a laundry room that is open every day from 09.00 to 22.00.
        /// </summary>
        Task<LaundryRoomResponseDto> CreateAsync(Guid userId, CreateLaundryRoomRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Updates the name, the size and the state of a laundry room.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task<LaundryRoomResponseDto> UpdateAsync(Guid userId, Guid id, UpdateLaundryRoomRequestDto request, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Deletes a laundry room together with its machines.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task DeleteAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Returns the opening hours and the booking rules of a laundry room.
        /// </summary>
        Task<LaundryRoomRulesResponseDto> GetRulesAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Updates the opening hours and the booking rules. The no-show rules are shared by the whole dormitory.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task<LaundryRoomRulesResponseDto> UpdateRulesAsync(Guid userId, Guid id, UpdateLaundryRoomRulesRequestDto request, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Returns the drawing of a laundry room: its size, machines, tables, doors and windows.
        /// </summary>
        Task<LayoutResponseDto> GetLayoutAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Saves the whole drawing at once: adds, moves and removes machines and replaces the other items.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task<LayoutResponseDto> UpdateLayoutAsync(Guid userId, Guid id, UpdateLayoutRequestDto request, bool cancelAppointments, CancellationToken ct = default);
    }
}
