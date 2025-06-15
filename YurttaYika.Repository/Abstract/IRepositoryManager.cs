namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Gives the services access to all repositories.
    /// </summary>
    public interface IRepositoryManager
    {
        IAppointmentRepository Appointment { get; }
        IAttendantRepository Attendant { get; }
        ICityRepository City { get; }
        IDistrictRepository District { get; }
        IDormitoryRepository Dormitory { get; }
        IDormitoryMembershipRepository DormitoryMembership { get; }
        IExternalLoginRepository ExternalLogin { get; }
        ILaundryRoomRepository LaundryRoom { get; }
        ILaundryRoomClosureRepository LaundryRoomClosure { get; }
        ILaundryRoomHourRepository LaundryRoomHour { get; }
        ILayoutItemRepository LayoutItem { get; }
        IMachineRepository Machine { get; }
        IStudentRepository Student { get; }
        IUserRepository User { get; }
        IVerificationTokenRepository VerificationToken { get; }
    }
}
