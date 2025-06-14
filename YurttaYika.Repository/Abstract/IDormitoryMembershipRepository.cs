using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract;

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
}
