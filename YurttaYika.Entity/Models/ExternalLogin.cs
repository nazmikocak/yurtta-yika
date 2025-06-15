using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class ExternalLogin : BaseEntity
    {
        public required Guid UserId { get; set; }
        public required ExternalProvider Provider { get; set; }
        public required string ProviderUserId { get; set; }
    }
}
