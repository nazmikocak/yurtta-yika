using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Opening hours of the laundry rooms, one row for each open weekday.
    /// </summary>
    public interface ILaundryRoomHourRepository
    {
        /// <summary>
        /// Returns the opening hours of a laundry room by weekday.
        /// </summary>
        Task<List<LaundryRoomHour>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, CancellationToken ct = default);


        /// <summary>
        /// Replaces all opening hours of a laundry room. A weekday without a row is closed.
        /// </summary>
        Task<List<LaundryRoomHour>> ReplaceAsync(Guid laundryRoomId, Guid dormitoryId, List<LaundryRoomHour> hours, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
