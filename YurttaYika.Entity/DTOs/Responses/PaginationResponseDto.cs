namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record PaginationResponseDto<T>
    {
        public required IReadOnlyList<T> Items { get; init; }
        public required ApiPaginationDto Pagination { get; init; }
    }
}
