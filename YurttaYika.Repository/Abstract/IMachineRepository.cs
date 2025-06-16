using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Washing and drying machines with their places in the room.
    /// </summary>
    public interface IMachineRepository
    {
        /// <summary>
        /// Returns the machines of a laundry room with their places.
        /// </summary>
        Task<List<Machine>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, CancellationToken ct = default);

        /// <summary>
        /// Returns the machines of every laundry room of a dormitory.
        /// </summary>
        Task<List<Machine>?> GetAllByDormitoryIdAsync(Guid dormitoryId, CancellationToken ct = default);

        /// <summary>
        /// Returns a machine with its laundry room.
        /// </summary>
        Task<Machine?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Inserts a machine at its place.
        /// </summary>
        Task<Machine> CreateAsync(Machine machine, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates the details of a machine; its place stays the same.
        /// </summary>
        Task<Machine> UpdateAsync(Machine machine, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Moves the machines of a laundry room at once, so two machines can change places.
        /// </summary>
        Task BulkUpdateAsync(List<Machine> machines, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Soft deletes a machine. A booking that is still open stops it.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
