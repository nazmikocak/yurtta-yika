namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record CardVerificationResponseDto
    {
        public required bool IsValid { get; init; }
        public string? FullName { get; init; }
        public string? DormitoryName { get; init; }
        public string? CardCode { get; init; }
    }
}
