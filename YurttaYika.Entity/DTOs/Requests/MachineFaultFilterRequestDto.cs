using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record MachineFaultFilterRequestDto : PaginationRequestDto
    {
        public MachineFaultStatus? Status { get; init; }
    }
}
