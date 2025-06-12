using YurttaYika.Entity.DTOs;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Service.Abstract
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(int laundryId, DateTime date, MachineType machineType);

        Task CreateAppointmentAsync(int studentId, int machineId, DateTime startTime);

        Task CancelAppointmentAsync(int appointmentId, int studentId);

        Task<Appointment> GetAppointmentByIdAsync(int appointmentId);

        Task<IEnumerable<Appointment>> GetAppointmentsByStudentAsync(int studentId);

    }
}