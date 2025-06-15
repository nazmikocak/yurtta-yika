using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record SignInPageResponseDto : LogInRequestDto
    {
        public required IReadOnlyList<ExternalProvider> Providers { get; init; }
        public string ReturnUrl { get; init; } = "/panel";
    }
}
