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
        Task CreateAsync(Guid userId, CreateLaundryRoomRequestDto request, CancellationToken ct = default);


        /// <summary>
        /// Updates the name, the size and the state of a laundry room.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task UpdateAsync(Guid userId, Guid id, UpdateLaundryRoomRequestDto request, bool cancelAppointments, CancellationToken ct = default);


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
        Task UpdateRulesAsync(Guid userId, Guid id, UpdateLaundryRoomRulesRequestDto request, bool cancelAppointments, CancellationToken ct = default);


        /// <summary>
        /// Returns the closed days of a laundry room from today on.
        /// </summary>
        Task<List<LaundryRoomClosureResponseDto>> GetAllClosuresAsync(Guid userId, Guid id, CancellationToken ct = default);


        /// <summary>
        /// Closes a laundry room for one day.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task CreateClosureAsync(Guid userId, Guid id, CreateLaundryRoomClosureRequestDto request, bool cancelAppointments, CancellationToken ct = default);


        /// <summary>
        /// Opens a closed day again.
        /// </summary>
        Task DeleteClosureAsync(Guid userId, Guid id, Guid closureId, CancellationToken ct = default);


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
        Task UpdateLayoutAsync(Guid userId, Guid id, UpdateLayoutRequestDto request, bool cancelAppointments, CancellationToken ct = default);
    }
}
