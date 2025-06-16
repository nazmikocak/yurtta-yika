namespace YurttaYika.Infrastructure.Settings
{
    public sealed class AppSettings
    {
        public const string SectionName = "AppSettings";

        public string BaseUrl { get; init; } = string.Empty;
    }
}
