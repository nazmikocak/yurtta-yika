namespace YurttaYika.Entity.Models
{
    public sealed class LaundryRoomClosure : BaseEntity
    {
        public Guid LaundryRoomId { get; set; }
        public DateOnly ClosedOn { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
