using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class Appointment : BaseEntity
    {
        public required Guid UserId { get; set; }
        public required Guid MachineId { get; set; }
        public required DateOnly LocalDate { get; set; }
        public required DateTime StartsAt { get; set; }
        public required DateTime EndsAt { get; set; }
        public required DateTime CancelUntil { get; set; }
        public required DateTime CheckInOpensAt { get; set; }
        public required DateTime CheckInClosesAt { get; set; }
        public required AppointmentStatus Status { get; set; }
        public required string TicketKey { get; set; }
        public required string TicketCode { get; set; }
        public DateTime? CheckedInAt { get; set; }
        public Guid? CheckedInById { get; set; }
        public DateTime? CancelledAt { get; set; }
        public Guid? CancelledById { get; set; }
        public CancellationReason? CancellationReason { get; set; }
        public User? User { get; set; }
        public Machine? Machine { get; set; }
    }
}
