namespace YurttaYika.Entity.Models
{
    public sealed class LaundryRoomHour : BaseEntity
    {
        public required Guid LaundryRoomId { get; set; }
        public required DayOfWeek DayOfWeek { get; set; }
        public required TimeOnly OpensAt { get; set; }
        public required TimeOnly ClosesAt { get; set; }
    }
}
