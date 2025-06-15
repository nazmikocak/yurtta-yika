using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The laundry attendants of the dormitory the signed-in manager manages, and their cards.
    /// </summary>
    public interface IAttendantService
    {
        /// <summary>
        /// Returns a filtered page of attendants.
        /// </summary>
        Task<PaginationResponseDto<AttendantResponseDto>> GetAllAsync(Guid userId, AttendantFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Adds an attendant and sends the invitation.
        /// </summary>
        Task InviteAsync(Guid userId, InviteAttendantRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sends a new link to an attendant who has not joined yet.
        /// </summary>
        Task ResendInvitationAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Changes the name of an attendant.
        /// </summary>
        Task UpdateAsync(Guid userId, Guid id, UpdateAttendantRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Deletes the account of an attendant; the card is no longer valid.
        /// </summary>
        Task DeleteAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns what is printed on the card of an attendant.
        /// </summary>
        Task<AttendantCardResponseDto> GetCardAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Checks the key in the QR code of a card; anyone may ask, so an invalid card gives no name.
        /// </summary>
        Task<CardVerificationResponseDto> VerifyCardAsync(string cardKey, CancellationToken ct = default);
    }
}
