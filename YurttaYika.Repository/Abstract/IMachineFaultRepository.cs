using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Faults of the machines.
    /// </summary>
    public interface IMachineFaultRepository
    {
        /// <summary>
        /// Returns a fault with its machine and the person who reported it.
        /// </summary>
        Task<MachineFault?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns a page of the faults of a dormitory; the newest comes first unless another order is given.
        /// </summary>
        Task<List<MachineFault>?> GetAllByDormitoryIdAsync(Guid dormitoryId, MachineFaultStatus? status, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the faults of a dormitory that match the filter.
        /// </summary>
        Task<int> GetCountByDormitoryIdAsync(Guid dormitoryId, MachineFaultStatus? status, CancellationToken ct = default);

        /// <summary>
        /// Adds a fault; a machine can have only one that is not resolved.
        /// </summary>
        Task<MachineFault> CreateAsync(MachineFault fault, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Updates the status of a fault and who resolved it.
        /// </summary>
        Task<MachineFault> UpdateAsync(MachineFault fault, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
