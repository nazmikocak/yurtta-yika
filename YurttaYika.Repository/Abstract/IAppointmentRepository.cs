using YurttaYika.Entity.DTOs;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Abstract
{
    public interface IAppointmentRepository : IRepositoryBase<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAppointmentsByStudentAsync(int studentId);

        Task UpdateStatusAsync(int appointmentId, AppointmentStatus status);

        Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(int laundryId, DateTime date, MachineType machineType);
    }
}