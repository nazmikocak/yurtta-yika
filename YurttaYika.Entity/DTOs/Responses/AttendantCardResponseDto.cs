namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AttendantCardResponseDto
    {
        public required string FullName { get; init; }
        public required string DormitoryName { get; init; }
        public required string CardCode { get; init; }
        public required string QrCode { get; init; }
    }
}
