namespace YurttaYika.Entity.Models
{
    public sealed class Announcement : BaseEntity
    {
        public Guid? DormitoryId { get; set; }
        public required Guid AuthorId { get; set; }
        public required string Title { get; set; }
        public required string Body { get; set; }
        public required DateTime StartsAt { get; set; }
        public required DateTime EndsAt { get; set; }
        public bool SendsEmail { get; set; }
        public int ReadCount { get; set; }
        public int AudienceCount { get; set; }
        public bool IsRead { get; set; }
        public Dormitory? Dormitory { get; set; }
    }
}
