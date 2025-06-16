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
        Task<Appointment> CreateAsync(Appointment appointment, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Returns a booking with its machine, room and student.
        /// </summary>
        Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the booking a QR code belongs to.
        /// </summary>
        Task<Appointment?> GetByTicketKeyAsync(string ticketKey, CancellationToken ct = default);

        /// <summary>
        /// Returns the booking a typed ticket code belongs to.
        /// </summary>
        Task<Appointment?> GetByTicketCodeAsync(string ticketCode, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of the bookings of a dormitory; the earliest comes first unless another order is given.
        /// </summary>
        Task<List<Appointment>?> GetAllByDormitoryIdAsync(Guid dormitoryId, string? search, Guid? laundryRoomId, DateOnly? dateFrom, DateOnly? dateTo, AppointmentStatus? status, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the bookings of a dormitory that match the filters.
        /// </summary>
        Task<int> GetCountByDormitoryIdAsync(Guid dormitoryId, string? search, Guid? laundryRoomId, DateOnly? dateFrom, DateOnly? dateTo, AppointmentStatus? status, CancellationToken ct = default);

        /// <summary>
        /// Returns a page of the bookings of a student; the next one comes first, then the past ones from new to old.
        /// </summary>
        Task<List<Appointment>?> GetAllByUserIdAsync(Guid userId, bool? isUpcoming, AppointmentStatus? status, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the bookings of a student that match the filters.
        /// </summary>
        Task<int> GetCountByUserIdAsync(Guid userId, bool? isUpcoming, AppointmentStatus? status, CancellationToken ct = default);

        /// <summary>
        /// Returns the taken times of a laundry room.
        /// </summary>
        Task<List<Appointment>?> GetAllBusyByLaundryRoomIdAsync(Guid laundryRoomId, DateTime startsFrom, DateTime startsTo, CancellationToken ct = default);

        /// <summary>
        /// Returns the bookings that have not started yet and match every given value.
        /// </summary>
        Task<List<Appointment>?> GetAllUpcomingAsync(Guid dormitoryId, Guid? laundryRoomId, Guid? machineId, Guid? userId, DateOnly? localDate, CancellationToken ct = default);

        /// <summary>
        /// Lets the student of a booking in; the procedure rejects a ticket that is used, cancelled, early or late.
        /// </summary>
        Task<Appointment?> CheckInAsync(Appointment appointment, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Stores the missed and the completed bookings whose time has passed and returns how many they were.
        /// </summary>
        Task<int> UpdateFinishedAsync(IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Cancels a booking; returns <c>null</c> when it is not open any more.
        /// </summary>
        Task<Appointment?> CancelAsync(Appointment appointment, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Cancels the given bookings at once and returns the ones that were still open.
        /// </summary>
        Task<List<Appointment>> BulkUpdateAsync(List<Appointment> appointments, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
