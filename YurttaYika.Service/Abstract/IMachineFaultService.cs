using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Faults that the staff of a dormitory reports and follows.
    /// </summary>
    public interface IMachineFaultService
    {
        /// <summary>
        /// Returns a filtered page of the faults of the manager's dormitory.
        /// </summary>
        Task<PaginationResponseDto<MachineFaultResponseDto>> GetAllAsync(Guid userId, MachineFaultFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a fault of the manager's dormitory.
        /// </summary>
        Task<MachineFaultResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Reports a fault, closes the machine for booking and cancels its bookings of today.
        /// </summary>
        /// <remarks>
        /// When there are bookings today and <paramref name="cancelAppointments"/> is not set, nothing changes and the
        /// error <c>AppointmentsAffected</c> tells how many they are. Bookings of later days stay.
        /// </remarks>
        Task<MachineFaultResponseDto> CreateAsync(Guid userId, CreateMachineFaultRequestDto request, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Moves a fault to service or resolves it; a resolved fault opens the machine for booking again.
        /// </summary>
        Task<MachineFaultResponseDto> UpdateAsync(Guid userId, Guid id, UpdateMachineFaultRequestDto request, CancellationToken ct = default);
    }
}
