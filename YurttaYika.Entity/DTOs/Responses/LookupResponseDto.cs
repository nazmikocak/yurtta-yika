namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record LookupResponseDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }
}
