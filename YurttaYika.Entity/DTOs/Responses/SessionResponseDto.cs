using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record SessionResponseDto
    {
        public required Guid UserId { get; init; }
        public required UserRole Role { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Email { get; init; }
        public string? DormitoryName { get; init; }
    }
}
