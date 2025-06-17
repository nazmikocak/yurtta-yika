namespace YurttaYika.Infrastructure.Settings
{
    public sealed class MailSettings
    {
        public string Host { get; init; } = null!;

        public int Port { get; init; }

        public string SenderEmail { get; init; } = null!;

        public string SenderName { get; init; } = null!;

        public string AppPassword { get; init; } = null!;
    }
}
