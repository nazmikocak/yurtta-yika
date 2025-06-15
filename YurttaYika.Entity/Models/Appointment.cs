using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class Appointment : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid MachineId { get; set; }
        public DateOnly LocalDate { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public DateTime CancelUntil { get; set; }
        public DateTime CheckInOpensAt { get; set; }
        public DateTime CheckInClosesAt { get; set; }
        public AppointmentStatus Status { get; set; }
        public string TicketKey { get; set; } = string.Empty;
        public string TicketCode { get; set; } = string.Empty;
        public DateTime? CheckedInAt { get; set; }
        public Guid? CheckedInById { get; set; }
        public DateTime? CancelledAt { get; set; }
        public Guid? CancelledById { get; set; }
        public CancellationReason? CancellationReason { get; set; }
        public string MachineCode { get; set; } = string.Empty;
        public MachineType MachineType { get; set; }
        public byte MachineStackLevel { get; set; }
        public Guid LaundryRoomId { get; set; }
        public string LaundryRoomName { get; set; } = string.Empty;
        public Guid DormitoryId { get; set; }
        public string DormitoryName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? RoomNumber { get; set; }
    }
}
