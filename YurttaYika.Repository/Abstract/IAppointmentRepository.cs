using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract;

/// <summary>
/// Bookings of the machines.
/// </summary>
public interface IAppointmentRepository
{
    /// <summary>
    /// Returns the bookings that have not started yet and match every given value.
    /// </summary>
    Task<List<Appointment>?> GetAllUpcomingAsync(Guid dormitoryId, Guid? laundryRoomId, Guid? machineId, Guid? userId, DateOnly? localDate, DateTime now, CancellationToken ct = default);


    /// <summary>
    /// Cancels the given bookings of a dormitory and returns the ones that were still open.
    /// </summary>
    Task<List<Appointment>> CancelAllAsync(List<Guid> ids, Guid dormitoryId, Guid cancelledById, CancellationReason reason, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);
}
