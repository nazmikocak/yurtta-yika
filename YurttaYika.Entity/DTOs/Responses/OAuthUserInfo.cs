using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record OAuthUserInfo
    {
        public required ExternalProvider Provider { get; init; }
        public required string ProviderUserId { get; init; }
        public required string Email { get; init; }
        public required bool IsEmailVerified { get; init; }
        public string? FullName { get; init; }
    }
}
