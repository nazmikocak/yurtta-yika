namespace YurttaYika.Web.ViewModels;

public sealed class ErrorViewModel
{
    public required string Title { get; init; }
    public required string Message { get; init; }
    public required string Code { get; init; }
    public required string TraceId { get; init; }
    public string? Debug { get; init; }
}
