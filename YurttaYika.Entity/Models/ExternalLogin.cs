using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class ExternalLogin : BaseEntity
    {
        public Guid UserId { get; set; }
        public ExternalProvider Provider { get; set; }
        public string ProviderUserId { get; set; } = string.Empty;
    }
}
