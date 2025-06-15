using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record UserAccountResponseDto : UpdateUserAccountRequestDto
    {
        public required string Email { get; init; }
        public required UserRole Role { get; init; }
        public string? NationalIdLastTwo { get; init; }
        public required bool HasPassword { get; init; }
        public DormitoryMembershipResponseDto? Membership { get; init; }
    }
}
