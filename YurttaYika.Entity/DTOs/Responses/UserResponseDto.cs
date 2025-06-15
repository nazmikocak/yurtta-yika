using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record UserResponseDto
    {
        public required Guid Id { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required UserRole Role { get; init; }
        public string? DormitoryName { get; init; }
        public required bool IsActive { get; init; }
        public required bool IsEmailVerified { get; init; }
        public required bool HasJoined { get; init; }
        public DateTime? LastLoginAt { get; init; }
        public required DateTime CreatedAt { get; init; }
    }
}
