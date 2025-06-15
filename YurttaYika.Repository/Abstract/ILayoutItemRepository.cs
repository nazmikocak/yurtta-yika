using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Tables, doors and windows in the drawing of a laundry room.
    /// </summary>
    public interface ILayoutItemRepository
    {
        /// <summary>
        /// Returns the tables, doors and windows of a laundry room.
        /// </summary>
        Task<List<LayoutItem>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, CancellationToken ct = default);

        /// <summary>
        /// Adds tables, doors and windows at once.
        /// </summary>
        Task BulkCreateAsync(List<LayoutItem> items, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes all tables, doors and windows of a laundry room.
        /// </summary>
        Task DeleteByLaundryRoomIdAsync(Guid laundryRoomId, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
