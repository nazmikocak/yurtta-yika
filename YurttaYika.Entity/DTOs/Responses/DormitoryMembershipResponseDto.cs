using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record DormitoryMembershipResponseDto
    {
        public required MembershipStatus Status { get; init; }
        public required string DormitoryName { get; init; }
        public string? RoomNumber { get; init; }
        public string? RequestedRoomNumber { get; init; }
        public string? RejectionReason { get; init; }
        public required DateTime AppliedAt { get; init; }
    }
}
