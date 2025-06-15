using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Days on which a laundry room is closed.
    /// </summary>
    public interface ILaundryRoomClosureRepository
    {
        /// <summary>
        /// Returns the closed days of a laundry room from the given day on.
        /// </summary>
        Task<List<LaundryRoomClosure>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, DateOnly fromDate, CancellationToken ct = default);


        /// <summary>
        /// Closes a laundry room for one day.
        /// </summary>
        Task<LaundryRoomClosure> CreateAsync(LaundryRoomClosure closure, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Opens a closed day again.
        /// </summary>
        Task DeleteAsync(Guid id, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
