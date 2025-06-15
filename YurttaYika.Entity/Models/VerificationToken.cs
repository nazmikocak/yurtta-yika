using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class VerificationToken : BaseEntity
    {
        public required Guid UserId { get; set; }
        public required VerificationPurpose Purpose { get; set; }
        public required string TokenHash { get; set; }
        public required DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}
