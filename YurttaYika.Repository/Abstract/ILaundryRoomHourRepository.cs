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
        Task<List<LaundryRoomHour>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, CancellationToken ct = default);

        /// <summary>
        /// Adds opening hours at once.
        /// </summary>
        Task BulkCreateAsync(List<LaundryRoomHour> hours, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes all opening hours of a laundry room.
        /// </summary>
        Task DeleteByLaundryRoomIdAsync(Guid laundryRoomId, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
