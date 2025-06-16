using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Messages that visitors send with the contact form and a super admin reads.
    /// </summary>
    public interface IContactMessageService
    {
        /// <summary>
        /// Returns a filtered page of the messages.
        /// </summary>
        Task<PaginationResponseDto<ContactMessageResponseDto>> GetAllAsync(ContactMessageFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a message.
        /// </summary>
        Task<ContactMessageResponseDto> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Saves a message of a visitor.
        /// </summary>
        /// <remarks>
        /// The dormitory is needed, and kept, only when the visitor asks for a new one.
        /// </remarks>
        Task CreateAsync(CreateContactMessageRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Marks a message as read or unread.
        /// </summary>
        Task<ContactMessageResponseDto> UpdateAsync(Guid id, UpdateContactMessageRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Deletes a message.
        /// </summary>
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
