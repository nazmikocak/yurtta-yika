namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record DormitoryOptionResponseDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }
}
