namespace YurttaYika.Entity.Models
{
    public sealed class LaundryRoomClosure : BaseEntity
    {
        public required Guid LaundryRoomId { get; set; }
        public required DateOnly ClosedOn { get; set; }
        public required string Reason { get; set; }
    }
}
