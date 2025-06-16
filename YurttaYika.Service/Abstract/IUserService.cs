using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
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
        /// <remarks>Future bookings are cancelled when it is allowed; otherwise nothing is saved and a conflict is thrown.</remarks>
        Task<UserResponseDto> UpdateActiveAsync(Guid userId, Guid id, UpdateUserActiveRequestDto request, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Deletes an account with its membership.
        /// </summary>
        /// <remarks>Future bookings are cancelled when it is allowed; otherwise nothing is saved and a conflict is thrown.</remarks>
        Task DeleteAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default);

        /// <summary>
        /// Returns the account details.
        /// </summary>
        Task<UserAccountResponseDto> GetAccountAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Tells whether the account has a password to change; accounts opened with Google or Microsoft may have none.
        /// </summary>
        Task<ChangePasswordPageResponseDto> GetPasswordPageAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Updates the name and the e-mail preference.
        /// </summary>
        /// <remarks>
        /// The name of an approved student stays as it is, because the dormitory has approved the student under that name.
        /// </remarks>
        Task<UserAccountResponseDto> UpdateAccountAsync(Guid userId, UpdateUserAccountRequestDto request, CancellationToken ct = default);
    }
}
