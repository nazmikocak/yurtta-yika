using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Washing and drying machines of a dormitory.
    /// </summary>
    public interface IMachineService
    {
        /// <summary>
        /// Returns the machines of the dormitory the staff member works in, room by room.
        /// </summary>
        Task<List<MachineResponseDto>> GetAllAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Updates the details of a machine; its place is changed in the drawing.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task<MachineResponseDto> UpdateAsync(Guid userId, Guid id, UpdateMachineRequestDto request, bool cancelAppointments, CancellationToken ct = default);
    }
}
