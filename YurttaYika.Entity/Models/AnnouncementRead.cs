namespace YurttaYika.Entity.Models
{
    public sealed class AnnouncementRead : BaseEntity
    {
        public required Guid AnnouncementId { get; set; }
        public required Guid UserId { get; set; }
    }
}
