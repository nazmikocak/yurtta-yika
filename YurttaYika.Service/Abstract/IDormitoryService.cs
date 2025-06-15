using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// The dormitories and their managers; only the super admin uses it.
    /// </summary>
    public interface IDormitoryService
    {
        /// <summary>
        /// Returns the number of dormitories by status.
        /// </summary>
        Task<DormitoryStatsResponseDto> GetStatsAsync(CancellationToken ct = default);

        /// <summary>
        /// Returns a filtered page of dormitories.
        /// </summary>
        Task<PaginationResponseDto<DormitoryResponseDto>> GetAllAsync(DormitoryFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns a dormitory with its manager and counts.
        /// </summary>
        Task<DormitoryResponseDto> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Adds a dormitory and, when the details are given, invites its manager.
        /// </summary>
        Task<DormitoryResponseDto> CreateAsync(CreateDormitoryRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Updates the details and the status of a dormitory.
        /// </summary>
        Task<DormitoryResponseDto> UpdateAsync(Guid id, UpdateDormitoryRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Deletes a dormitory without students and attendants, together with the account of its manager.
        /// </summary>
        Task DeleteAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Invites a manager; the account of the present manager is deleted.
        /// </summary>
        Task<DormitoryResponseDto> InviteManagerAsync(Guid id, InviteManagerRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sends a new link to a manager who has not joined yet.
        /// </summary>
        Task ResendInvitationAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the dormitories of a district that accept students.
        /// </summary>
        Task<List<LookupResponseDto>> GetLookupsAsync(Guid districtId, CancellationToken ct = default);
    }
}
