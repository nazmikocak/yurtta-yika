using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads and writes the link between a user and a dormitory.
    /// </summary>
    public interface IDormitoryMembershipRepository
    {
        /// <summary>
        /// Adds a student application or a manager membership.
        /// </summary>
        Task<DormitoryMembership> CreateAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes the pending or approved membership of a user.
        /// </summary>
        Task DeleteAsync(Guid userId, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Adds an attendant with the next card number of the dormitory.
        /// </summary>
        Task<DormitoryMembership> CreateAttendantAsync(Guid userId, Guid dormitoryId, string cardKey, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Approves a pending application; returns <c>null</c> when there is none.
        /// </summary>
        Task<DormitoryMembership?> ApproveAsync(Guid userId, Guid dormitoryId, Guid reviewedById, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Rejects a pending application; returns <c>null</c> when there is none.
        /// </summary>
        Task<DormitoryMembership?> RejectAsync(Guid userId, Guid dormitoryId, string reason, Guid reviewedById, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Stores the room an approved student asks for; returns <c>null</c> when there is no approved membership.
        /// </summary>
        Task<DormitoryMembership?> RequestRoomAsync(Guid userId, string roomNumber, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Sets the room of an approved student and closes the open request; returns <c>null</c> when there is none.
        /// </summary>
        Task<DormitoryMembership?> UpdateRoomAsync(Guid userId, Guid dormitoryId, string roomNumber, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
