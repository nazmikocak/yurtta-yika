namespace YurttaYika.Entity.Models
{
    public sealed class LaundryRoomHour : BaseEntity
    {
        public Guid LaundryRoomId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpensAt { get; set; }
        public TimeOnly ClosesAt { get; set; }
    }
}
