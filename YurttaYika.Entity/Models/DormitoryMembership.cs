using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class DormitoryMembership : BaseEntity
    {
        public required Guid UserId { get; set; }
        public required Guid DormitoryId { get; set; }
        public MembershipStatus Status { get; set; }
        public string? RoomNumber { get; set; }
        public string? RequestedRoomNumber { get; set; }
        public string? RejectionReason { get; set; }
        public int? CardNumber { get; set; }
        public string? CardKey { get; set; }
        public Guid? ReviewedById { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime? BlockedUntil { get; set; }
        public int MonthlyAppointmentCount { get; set; }
        public int TotalAppointmentCount { get; set; }
        public int CompletedAppointmentCount { get; set; }
        public int NoShowCount { get; set; }
        public User? User { get; set; }
        public User? ReviewedBy { get; set; }
        public Dormitory? Dormitory { get; set; }
    }
}
