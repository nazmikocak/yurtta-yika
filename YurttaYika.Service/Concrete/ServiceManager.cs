using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete;

public sealed class ServiceManager : IServiceManager
{
    public ServiceManager(
        IAccountService accountService,
        IApplicationService applicationService,
        IAuthService authService,
        ILocationService locationService)
    {
        Account = accountService;
        Application = applicationService;
        Auth = authService;
        Location = locationService;
    }


    public IAccountService Account { get; }
    public IApplicationService Application { get; }
    public IAuthService Auth { get; }
    public ILocationService Location { get; }
}
