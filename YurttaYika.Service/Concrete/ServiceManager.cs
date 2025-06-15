using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete;

public sealed class ServiceManager : IServiceManager
{
    public ServiceManager(
        IAccountService accountService,
        IApplicationService applicationService,
        IAttendantService attendantService,
        IAuthService authService,
        IDormitoryService dormitoryService,
        ILaundryRoomService laundryRoomService,
        ILocationService locationService,
        IMachineService machineService,
        IStudentService studentService,
        IUserService userService)
    {
        Account = accountService;
        Application = applicationService;
        Attendant = attendantService;
        Auth = authService;
        Dormitory = dormitoryService;
        LaundryRoom = laundryRoomService;
        Location = locationService;
        Machine = machineService;
        Student = studentService;
        User = userService;
    }


    public IAccountService Account { get; }
    public IApplicationService Application { get; }
    public IAttendantService Attendant { get; }
    public IAuthService Auth { get; }
    public IDormitoryService Dormitory { get; }
    public ILaundryRoomService LaundryRoom { get; }
    public ILocationService Location { get; }
    public IMachineService Machine { get; }
    public IStudentService Student { get; }
    public IUserService User { get; }
}
