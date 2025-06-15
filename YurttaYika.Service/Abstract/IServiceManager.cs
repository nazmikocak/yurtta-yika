namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Gives the controllers and background services access to all services.
    /// </summary>
    public interface IServiceManager
    {
        IAccountService Account { get; }
        IApplicationService Application { get; }
        IAppointmentService Appointment { get; }
        IAttendantService Attendant { get; }
        IAuthService Auth { get; }
        IDormitoryService Dormitory { get; }
        ILaundryRoomService LaundryRoom { get; }
        ILocationService Location { get; }
        IMachineService Machine { get; }
        IStudentService Student { get; }
        IUserService User { get; }
    }
}
