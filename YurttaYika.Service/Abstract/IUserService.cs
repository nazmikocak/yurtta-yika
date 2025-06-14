using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract;

/// <summary>
/// All accounts of the system; only the super admin uses it.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Returns a filtered page of accounts.
    /// </summary>
    Task<PaginationResponseDto<UserResponseDto>> GetAllAsync(UserFilterRequestDto request, CancellationToken ct = default);

    /// <summary>
    /// Opens or closes an account; a closed account is signed out with its next request.
    /// </summary>
    Task UpdateActiveAsync(Guid id, UpdateUserActiveRequestDto request, CancellationToken ct = default);

    /// <summary>
    /// Deletes an account with its membership.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
