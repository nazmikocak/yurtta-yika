using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads the laundry attendants of a dormitory.
    /// </summary>
    public interface IAttendantRepository
    {
        /// <summary>
        /// Returns a filtered page of attendants.
        /// </summary>
        Task<(List<Attendant> Items, int TotalCount)?> GetAllByDormitoryIdAsync(Guid dormitoryId, string? search, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns an attendant of the dormitory.
        /// </summary>
        Task<Attendant?> GetByIdAsync(Guid id, Guid dormitoryId, CancellationToken ct = default);

        /// <summary>
        /// Returns the attendant a card belongs to; <c>null</c> when the card is no longer valid.
        /// </summary>
        Task<Attendant?> GetByCardKeyAsync(string cardKey, CancellationToken ct = default);
    }
}
