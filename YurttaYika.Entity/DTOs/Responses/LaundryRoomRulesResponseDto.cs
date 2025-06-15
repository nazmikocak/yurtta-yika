using YurttaYika.Entity.DTOs.Requests;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record LaundryRoomRulesResponseDto : UpdateLaundryRoomRulesRequestDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
    }
}
