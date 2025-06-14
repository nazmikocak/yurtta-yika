namespace YurttaYika.Infrastructure.Caching;

/// <summary>
/// The names of all cached values.
/// </summary>
public static class CacheKeys
{
    public static string Cities() => "location:cities";


    public static string Districts(Guid cityId) => $"location:districts:{cityId}";


    public static string SignInFailures(string email) => $"auth:failures:{email}";


    public static string SentEmail(string purpose, string email) => $"auth:sent:{purpose}:{email}";
}
