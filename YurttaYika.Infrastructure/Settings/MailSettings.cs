namespace YurttaYika.Infrastructure.Settings
{
    public sealed class MailSettings
    {
        public const string SectionName = "MailSettings";

        public string Host { get; init; } = string.Empty;

        public int Port { get; init; }

        public string SenderEmail { get; init; } = string.Empty;

        public string SenderName { get; init; } = string.Empty;

        public string AppPassword { get; init; } = string.Empty;
    }
}
