namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record CityResponseDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }
}
