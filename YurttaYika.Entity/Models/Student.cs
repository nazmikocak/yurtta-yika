using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class Student : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; }
        public bool IsActive { get; set; }
        public string? NationalIdLastTwo { get; set; }
        public MembershipStatus Status { get; set; }
        public string? RoomNumber { get; set; }
        public string? RequestedRoomNumber { get; set; }
        public DateTime? BlockedUntil { get; set; }
        public string? ReviewerFirstName { get; set; }
        public string? ReviewerLastName { get; set; }
        public int MonthlyAppointmentCount { get; set; }
        public int TotalAppointmentCount { get; set; }
        public int CompletedAppointmentCount { get; set; }
        public int NoShowCount { get; set; }
    }
}
