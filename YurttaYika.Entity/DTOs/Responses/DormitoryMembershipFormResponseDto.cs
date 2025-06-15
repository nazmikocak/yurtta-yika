using YurttaYika.Entity.DTOs.Requests;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record DormitoryMembershipFormResponseDto : CreateDormitoryMembershipRequestDto
    {
        public required bool NeedsNationalId { get; init; }
        public string? RejectionReason { get; init; }
    }
}
