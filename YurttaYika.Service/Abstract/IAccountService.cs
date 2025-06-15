using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The signed-in user's own account.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Returns the content of the home page.
        /// </summary>
        Task<HomeResponseDto> GetHomeAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Returns the account details.
        /// </summary>
        Task<AccountResponseDto> GetAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Updates the name and the e-mail preference.
        /// </summary>
        /// <remarks>
        /// The name of an approved student stays as it is, because the dormitory has approved the student under that name.
        /// </remarks>
        Task UpdateAsync(Guid userId, UpdateAccountRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Asks the dormitory to change the room of an approved student; a new request replaces the open one.
        /// </summary>
        Task RequestRoomChangeAsync(Guid userId, RequestRoomChangeRequestDto request, CancellationToken ct = default);
    }
}
