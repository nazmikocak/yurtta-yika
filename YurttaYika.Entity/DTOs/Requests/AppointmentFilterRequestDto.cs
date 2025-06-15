namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record AppointmentFilterRequestDto : PaginationRequestDto
    {
        public bool IsUpcoming { get; init; } = true;
    }
}
