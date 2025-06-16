using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Announcements that a manager publishes for the dormitory and a super admin for everyone.
    /// </summary>
    public interface IAnnouncementService
    {
        /// <summary>
        /// Returns a page of the announcements that the user manages.
        /// </summary>
        Task<PaginationResponseDto<AnnouncementResponseDto>> GetAllAsync(Guid userId, AnnouncementFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns an announcement that the user manages.
        /// </summary>
        Task<AnnouncementResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Publishes an announcement and sends it by e-mail when asked.
        /// </summary>
        /// <remarks>
        /// The e-mail goes out at once, so an announcement that starts later cannot be sent by e-mail.
        /// </remarks>
        Task<AnnouncementResponseDto> CreateAsync(Guid userId, CreateAnnouncementRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Updates the text and the dates of an announcement; no e-mail is sent.
        /// </summary>
        Task<AnnouncementResponseDto> UpdateAsync(Guid userId, Guid id, UpdateAnnouncementRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Deletes an announcement.
        /// </summary>
        Task DeleteAsync(Guid userId, Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the announcements that the user sees now.
        /// </summary>
        Task<List<AnnouncementNotificationResponseDto>> GetNotificationsAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Marks every announcement that the user sees now as read.
        /// </summary>
        Task ReadNotificationsAsync(Guid userId, CancellationToken ct = default);
    }
}
