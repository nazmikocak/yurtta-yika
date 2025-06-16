namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Which user has read which announcement.
    /// </summary>
    public interface IAnnouncementReadRepository
    {
        /// <summary>
        /// Marks every announcement that the user sees now as read.
        /// </summary>
        Task BulkCreateAsync(Guid userId, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
