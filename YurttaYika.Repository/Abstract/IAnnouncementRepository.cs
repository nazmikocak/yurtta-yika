using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Announcements of the dormitories, and of the system when there is no dormitory.
    /// </summary>
    public interface IAnnouncementRepository
    {
        /// <summary>
        /// Returns an announcement.
        /// </summary>
        Task<Announcement?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns a page of the announcements of a dormitory, or of the system, with how many people have read them.
        /// </summary>
        Task<List<Announcement>?> GetAllByDormitoryIdAsync(Guid? dormitoryId, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the announcements of a dormitory, or of the system.
        /// </summary>
        Task<int> GetCountByDormitoryIdAsync(Guid? dormitoryId, CancellationToken ct = default);

        /// <summary>
        /// Returns the announcements that a user sees now and whether they are read; the ones the user wrote are not in it.
        /// </summary>
        Task<List<Announcement>?> GetAllByUserIdAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Adds an announcement.
        /// </summary>
        Task<Announcement> CreateAsync(Announcement announcement, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates the text and the dates of an announcement.
        /// </summary>
        Task<Announcement> UpdateAsync(Announcement announcement, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Deletes an announcement.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
