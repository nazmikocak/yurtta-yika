using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class ContactMessage : BaseEntity
    {
        public required ContactTopic Topic { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public string? DormitoryName { get; set; }
        public string? Location { get; set; }
        public required string Message { get; set; }
        public DateTime? ReadAt { get; set; }
    }
}
