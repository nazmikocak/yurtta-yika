using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Laundry rooms of the dormitories and their booking rules.
    /// </summary>
    public interface ILaundryRoomRepository
    {
        /// <summary>
        /// Returns the laundry rooms of a dormitory with the opening hours of the given day.
        /// </summary>
        Task<List<LaundryRoom>?> GetAllByDormitoryIdAsync(Guid dormitoryId, DateOnly localDate, CancellationToken ct = default);


        /// <summary>
        /// Returns a laundry room of a dormitory with its machine counts.
        /// </summary>
        Task<LaundryRoom?> GetByIdAsync(Guid id, Guid dormitoryId, CancellationToken ct = default);


        /// <summary>
        /// Inserts a laundry room with the default rules.
        /// </summary>
        Task<LaundryRoom> CreateAsync(LaundryRoom laundryRoom, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Updates the name, the size and the state of a laundry room.
        /// </summary>
        Task<LaundryRoom> UpdateAsync(LaundryRoom laundryRoom, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Updates the booking rules; bookings already made keep theirs.
        /// </summary>
        Task<LaundryRoom> UpdateRulesAsync(LaundryRoom laundryRoom, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Soft deletes a laundry room together with its machines. A booking that is still open stops it.
        /// </summary>
        Task DeleteAsync(Guid id, Guid dormitoryId, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
