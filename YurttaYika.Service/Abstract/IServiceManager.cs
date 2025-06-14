namespace YurttaYika.Service.Abstract;

/// <summary>
/// Gives the controllers and background services access to all services.
/// </summary>
public interface IServiceManager
{
    IAccountService Account { get; }
    IApplicationService Application { get; }
    IAuthService Auth { get; }
    ILocationService Location { get; }
}
