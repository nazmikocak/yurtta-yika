using YurttaYika.Entity.DTOs.Requests;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Washing and drying machines of a dormitory.
    /// </summary>
    public interface IMachineService
    {
        /// <summary>
        /// Updates the details of a machine; its place is changed in the drawing.
        /// </summary>
        /// <remarks>
        /// When open bookings would be lost and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are.
        /// </remarks>
        Task UpdateAsync(Guid userId, Guid id, UpdateMachineRequestDto request, bool cancelAppointments, CancellationToken ct = default);
    }
}
