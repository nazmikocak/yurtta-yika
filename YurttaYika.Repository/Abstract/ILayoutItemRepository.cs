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
        Task<List<LayoutItem>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, CancellationToken ct = default);


        /// <summary>
        /// Replaces all tables, doors and windows of a laundry room.
        /// </summary>
        Task<List<LayoutItem>> ReplaceAsync(Guid laundryRoomId, Guid dormitoryId, List<LayoutItem> items, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
