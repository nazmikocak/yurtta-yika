namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record DormitoryStatsResponseDto
    {
        public required int TotalCount { get; init; }
        public required int ActiveCount { get; init; }
        public required int SetupCount { get; init; }
        public required int CityCount { get; init; }
    }
}
