using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class User : BaseEntity
    {
        public required UserRole Role { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? NationalIdHash { get; set; }
        public string? NationalIdLastTwo { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsActive { get; set; }
        public bool ReceivesAnnouncementEmails { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool HasJoined { get; set; }
        public DormitoryMembership? Membership { get; set; }
    }
}
