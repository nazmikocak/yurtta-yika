namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ManagerResponseDto
    {
        public required Guid Id { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required bool HasJoined { get; init; }
    }
}
