using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CreateAppointmentRequestDto
    {
        [Required(ErrorMessage = "Çamaşırhaneyi seçin.")]
        public Guid? LaundryRoomId { get; init; }

        [Required(ErrorMessage = "Tarihi seçin.")]
        public DateOnly? Date { get; init; }

        [Required(ErrorMessage = "Saati seçin.")]
        public TimeOnly? StartsAt { get; init; }

        public Guid? WashingMachineId { get; init; }

        public Guid? DryingMachineId { get; init; }
    }
}
