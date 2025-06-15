namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ManagerDashboardResponseDto
    {
        public required string FirstName { get; init; }
        public string? DormitoryName { get; init; }
    }
}
