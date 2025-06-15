using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class VerificationToken : BaseEntity
    {
        public Guid UserId { get; set; }
        public VerificationPurpose Purpose { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}
