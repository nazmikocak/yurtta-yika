using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record ContactMessageFilterRequestDto : PaginationRequestDto
    {
        public ContactTopic? Topic { get; init; }
        public bool? IsRead { get; init; }
    }
}
