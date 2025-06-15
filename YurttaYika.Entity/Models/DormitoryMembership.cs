using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class DormitoryMembership : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid DormitoryId { get; set; }
        public MembershipStatus Status { get; set; }
        public string? RoomNumber { get; set; }
        public string? RequestedRoomNumber { get; set; }
        public string? RejectionReason { get; set; }
        public int? CardNumber { get; set; }
        public string? CardKey { get; set; }
        public Dormitory? Dormitory { get; set; }
    }
}
