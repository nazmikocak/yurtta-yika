using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Messages sent with the contact form.
    /// </summary>
    public interface IContactMessageRepository
    {
        /// <summary>
        /// Returns a filtered page of the messages; the newest comes first.
        /// </summary>
        Task<List<ContactMessage>?> GetAllAsync(string? search, ContactTopic? topic, bool? isRead, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the messages that match the filters.
        /// </summary>
        Task<int> GetCountAsync(string? search, ContactTopic? topic, bool? isRead, CancellationToken ct = default);

        /// <summary>
        /// Returns a message.
        /// </summary>
        Task<ContactMessage?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Adds a message.
        /// </summary>
        Task<ContactMessage> CreateAsync(ContactMessage message, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates when a message was read.
        /// </summary>
        Task<ContactMessage> UpdateAsync(ContactMessage message, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Deletes a message.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
