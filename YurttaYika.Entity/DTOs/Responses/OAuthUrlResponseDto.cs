namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record OAuthUrlResponseDto
    {
        public required string Url { get; init; }
        public required string State { get; init; }
    }
}
