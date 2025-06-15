using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Bookings of the machines.
    /// </summary>
    public interface IAppointmentRepository
    {
        /// <summary>
        /// Books a machine; the procedure rejects a taken slot, a blocked student and a full daily limit.
        /// </summary>
        Task<Appointment> CreateAsync(Appointment appointment, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Returns a booking of a dormitory with its machine, room and student.
        /// </summary>
        Task<Appointment?> GetByIdAsync(Guid id, Guid dormitoryId, DateTime now, CancellationToken ct = default);


        /// <summary>
        /// Returns a page of the bookings of a student; the next one comes first, then the past ones from new to old.
        /// </summary>
        Task<(List<Appointment> Items, int TotalCount)?> GetAllByUserIdAsync(Guid userId, bool? isUpcoming, AppointmentStatus? status, DateTime now, int page, int pageSize, CancellationToken ct = default);


        /// <summary>
        /// Returns the taken times of a laundry room; only the machine and the times are filled.
        /// </summary>
        Task<List<Appointment>?> GetAllBusyByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, DateTime startsFrom, DateTime startsTo, CancellationToken ct = default);


        /// <summary>
        /// Returns the bookings that have not started yet and match every given value.
        /// </summary>
        Task<List<Appointment>?> GetAllUpcomingAsync(Guid dormitoryId, Guid? laundryRoomId, Guid? machineId, Guid? userId, DateOnly? localDate, DateTime now, CancellationToken ct = default);


        /// <summary>
        /// Cancels a booking of a student; returns null when it is not open any more.
        /// </summary>
        Task<Appointment?> CancelAsync(Guid id, Guid userId, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Cancels the given bookings of a dormitory and returns the ones that were still open.
        /// </summary>
        Task<List<Appointment>> CancelAllAsync(List<Guid> ids, Guid dormitoryId, Guid cancelledById, CancellationReason reason, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
