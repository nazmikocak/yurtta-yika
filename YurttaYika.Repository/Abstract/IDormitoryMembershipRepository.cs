using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads and writes the link between a user and a dormitory.
    /// </summary>
    public interface IDormitoryMembershipRepository
    {
        /// <summary>
        /// Returns a filtered page of the students and applications of a dormitory.
        /// </summary>
        Task<List<DormitoryMembership>?> GetAllStudentsAsync(Guid dormitoryId, string? search, StudentStatus? status, string? floor, DateTime? createdFrom, DateOnly monthStartsOn, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of students and applications that match the filters.
        /// </summary>
        Task<int> GetStudentCountAsync(Guid dormitoryId, string? search, StudentStatus? status, string? floor, DateTime? createdFrom, CancellationToken ct = default);

        /// <summary>
        /// Returns the membership of a student with the block and the appointment totals.
        /// </summary>
        Task<DormitoryMembership?> GetStudentAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of the attendants of a dormitory.
        /// </summary>
        Task<List<DormitoryMembership>?> GetAllAttendantsAsync(Guid dormitoryId, string? search, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of attendants that match the search.
        /// </summary>
        Task<int> GetAttendantCountAsync(Guid dormitoryId, string? search, CancellationToken ct = default);

        /// <summary>
        /// Returns the membership of an attendant.
        /// </summary>
        Task<DormitoryMembership?> GetAttendantAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the attendant a card belongs to; <c>null</c> when the card is no longer valid.
        /// </summary>
        Task<DormitoryMembership?> GetAttendantByCardKeyAsync(string cardKey, CancellationToken ct = default);

        /// <summary>
        /// Adds a student application or a manager membership.
        /// </summary>
        Task<DormitoryMembership> CreateAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes a pending or approved membership.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Adds an attendant with the next card number of the dormitory.
        /// </summary>
        Task<DormitoryMembership> CreateAttendantAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates the status, the review and the rooms; returns <c>null</c> when the membership has changed since it was read.
        /// </summary>
        Task<DormitoryMembership?> UpdateAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
