using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    public interface IMachineRepository : IRepositoryBase<Machine>
    {
        Task<IEnumerable<Machine>> GetMachinesByLaundryAsync(int laundryId);

        Task UpdateStatusAsync(int machineId, MachineStatus status);
    }
}