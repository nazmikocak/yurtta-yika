namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AttendantMembershipResponseDto
    {
        public required Guid Id { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required string CardCode { get; init; }
        public required bool IsActive { get; init; }
        public required bool HasJoined { get; init; }
        public DateTime? LastLoginAt { get; init; }
        public required DateTime CreatedAt { get; init; }
    }
}
