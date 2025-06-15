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
        Task<List<Machine>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, CancellationToken ct = default);


        /// <summary>
        /// Returns a machine of a dormitory.
        /// </summary>
        Task<Machine?> GetByIdAsync(Guid id, Guid dormitoryId, CancellationToken ct = default);


        /// <summary>
        /// Inserts a machine at its place.
        /// </summary>
        Task<Machine> CreateAsync(Machine machine, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Updates the details of a machine; its place stays the same.
        /// </summary>
        Task<Machine> UpdateAsync(Machine machine, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Moves the machines of a laundry room at once, so two machines can change places.
        /// </summary>
        Task<List<Machine>> UpdatePositionsAsync(Guid laundryRoomId, Guid dormitoryId, List<Machine> machines, IUnitOfWork unitOfWork, CancellationToken ct = default);


        /// <summary>
        /// Soft deletes a machine. A booking that is still open stops it.
        /// </summary>
        Task DeleteAsync(Guid id, Guid dormitoryId, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
