namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Gives the services access to all repositories.
    /// </summary>
    public interface IRepositoryManager
    {
        IAnnouncementRepository Announcement { get; }
        IAnnouncementReadRepository AnnouncementRead { get; }
        IAppointmentRepository Appointment { get; }
        ICityRepository City { get; }
        IContactMessageRepository ContactMessage { get; }
        IDistrictRepository District { get; }
        IDormitoryRepository Dormitory { get; }
        IDormitoryMembershipRepository DormitoryMembership { get; }
        IExternalLoginRepository ExternalLogin { get; }
        ILaundryRoomRepository LaundryRoom { get; }
        ILaundryRoomClosureRepository LaundryRoomClosure { get; }
        ILaundryRoomHourRepository LaundryRoomHour { get; }
        ILayoutItemRepository LayoutItem { get; }
        IMachineRepository Machine { get; }
        IMachineFaultRepository MachineFault { get; }
        IUserRepository User { get; }
        IVerificationTokenRepository VerificationToken { get; }
    }
}
