namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Gives the controllers and background services access to all services.
    /// </summary>
    public interface IServiceManager
    {
        IAnnouncementService Announcement { get; }
        IAppointmentService Appointment { get; }
        IAuthService Auth { get; }
        ICityService City { get; }
        IContactMessageService ContactMessage { get; }
        IDashboardService Dashboard { get; }
        IDistrictService District { get; }
        IDormitoryService Dormitory { get; }
        IDormitoryMembershipService DormitoryMembership { get; }
        ILaundryRoomService LaundryRoom { get; }
        ILaundryRoomClosureService LaundryRoomClosure { get; }
        IMachineService Machine { get; }
        IMachineFaultService MachineFault { get; }
        IUserService User { get; }
    }
}
