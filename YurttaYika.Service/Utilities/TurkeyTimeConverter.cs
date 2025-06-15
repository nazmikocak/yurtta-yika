namespace YurttaYika.Service.Utilities
{
    /// <summary>
    /// The only place that converts between UTC and the local time of Turkey.
    /// </summary>
    public static class TurkeyTimeConverter
    {
        private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");


        public static DateTime FromUtc(DateTime utc)
            => TimeZoneInfo.ConvertTimeFromUtc(utc, Zone);


        public static DateTime? FromUtc(DateTime? utc)
            => utc is null ? null : FromUtc(utc.Value);


        public static DateTime ToUtc(DateTime local)
            => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Zone);
    }
}
