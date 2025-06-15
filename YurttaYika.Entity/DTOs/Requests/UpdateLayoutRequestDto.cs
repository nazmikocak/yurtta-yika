namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateLayoutRequestDto
    {
        public List<LayoutMachineRequestDto> Machines { get; init; } = [];
        public List<LayoutItemRequestDto> Items { get; init; } = [];
        public List<Guid> RemovedMachineIds { get; init; } = [];
    }
}
