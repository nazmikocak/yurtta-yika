using YurttaYika.Entity.DTOs.Requests;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ChangePasswordPageResponseDto : ChangePasswordRequestDto
    {
        public required bool HasPassword { get; init; }
    }
}
