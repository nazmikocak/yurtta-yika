namespace YurttaYika.Infrastructure.Providers;

/// <summary>
/// The user as the external provider knows them.
/// </summary>
public sealed record OAuthUserInfo
{
    public required string Provider { get; init; }

    /// <summary>
    /// The permanent identifier at the provider; accounts are matched by this value, never by e-mail.
    /// </summary>
    public required string ProviderUserId { get; init; }

    public string? Email { get; init; }

    /// <summary>
    /// Whether the provider guarantees that the address belongs to the user.
    /// </summary>
    /// <remarks>When it is <c>false</c>, the address must not be linked to an existing account or count as verified.</remarks>
    public required bool IsEmailVerified { get; init; }

    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? FullName { get; init; }
}
