using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Exceptions;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;

namespace YurttaYika.Service.Concrete
{
    public class MachineService : IMachineService
    {
        private readonly IRepositoryManager _repositoryManager;


        public MachineService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }


        public async Task<IEnumerable<Machine>> GetMachinesByLaundryAsync(int laundryId)
        {
            var laundry = await _repositoryManager.Laundry.GetByIdAsync(laundryId)
                ?? throw new NotFoundException($"Laundry with ID '{laundryId}' not found.", ErrorCodes.NotFound);

            var machines = await _repositoryManager.Machine.GetMachinesByLaundryAsync(laundry.LaundryId)
                ?? throw new NotFoundException($"No Machine found.", ErrorCodes.NotFound);

            return machines;
        }


        public async Task<Machine> GetMachineByIdAsync(int machineId)
        {
            var machine = await _repositoryManager.Machine.GetByIdAsync(machineId)
                ?? throw new NotFoundException($"Machine with ID '{machineId}' not found.", ErrorCodes.NotFound);

            return machine;
        }


        public async Task CreateMachineAsync(Machine machine)
        {
            var laundry = await _repositoryManager.Laundry.GetByIdAsync(machine.LaundryId)
                ?? throw new NotFoundException($"Laundry with ID '{machine.LaundryId}' not found.", ErrorCodes.NotFound);

            await _repositoryManager.Machine.CreateAsync(machine);
        }


        public async Task UpdateMachineAsync(int machineId, Machine machineForUpdate)
        {
            var machine = await _repositoryManager.Machine.GetByIdAsync(machineId)
                ?? throw new NotFoundException($"Machine with ID '{machineId}' not found.", ErrorCodes.NotFound);

            machine.LaundryId = machineForUpdate.LaundryId;
            machine.MachineNumber = machineForUpdate.MachineNumber;
            machine.MachineType = machineForUpdate.MachineType;
            machine.Status = machineForUpdate.Status;

            await _repositoryManager.Machine.UpdateAsync(machine);
        }


        public async Task UpdateMachineStatusAsync(int machineId, MachineStatus status)
        {
            var machine = await _repositoryManager.Machine.GetByIdAsync(machineId)
                ?? throw new NotFoundException($"Machine with ID '{machineId}' not found.", ErrorCodes.NotFound);

            await _repositoryManager.Machine.UpdateStatusAsync(machine.MachineId, status);
        }


        public async Task DeleteMachineAsync(int machineId)
        {
            var machine = await _repositoryManager.Machine.GetByIdAsync(machineId)
                ?? throw new NotFoundException($"Machine with ID '{machineId}' not found.", ErrorCodes.NotFound);
                
            await _repositoryManager.Machine.DeleteAsync(machine.MachineId);
        }
    }
}
