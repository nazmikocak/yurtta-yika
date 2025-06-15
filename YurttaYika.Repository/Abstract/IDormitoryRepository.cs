using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads and writes dormitories.
    /// </summary>
    public interface IDormitoryRepository
    {
        /// <summary>
        /// Returns the active dormitories of a district by name.
        /// </summary>
        Task<List<Dormitory>?> GetAllByDistrictIdAsync(Guid districtId, CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of dormitories with their managers and counts.
        /// </summary>
        Task<(List<Dormitory> Items, int TotalCount)?> GetAllAsync(string? search, Guid? cityId, Guid? districtId, DormitoryStatus? status, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns a dormitory with its manager and counts.
        /// </summary>
        Task<Dormitory?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of dormitories by status.
        /// </summary>
        Task<DormitoryStatsResponseDto> GetStatsAsync(CancellationToken ct = default);

        /// <summary>
        /// Adds a dormitory.
        /// </summary>
        Task<Dormitory> CreateAsync(Dormitory dormitory, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates the details and the status of a dormitory.
        /// </summary>
        Task<Dormitory> UpdateAsync(Dormitory dormitory, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates after how many missed bookings a student is blocked and for how long.
        /// </summary>
        Task<Dormitory> UpdateRulesAsync(Dormitory dormitory, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Deletes a dormitory; fails with <c>chk_dormitories_has_members</c> while it has members.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
