using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager(
            IAnnouncementRepository announcementRepository,
            IAnnouncementReadRepository announcementReadRepository,
            IAppointmentRepository appointmentRepository,
            ICityRepository cityRepository,
            IContactMessageRepository contactMessageRepository,
            IDistrictRepository districtRepository,
            IDormitoryRepository dormitoryRepository,
            IDormitoryMembershipRepository dormitoryMembershipRepository,
            IExternalLoginRepository externalLoginRepository,
            ILaundryRoomRepository laundryRoomRepository,
            ILaundryRoomClosureRepository laundryRoomClosureRepository,
            ILaundryRoomHourRepository laundryRoomHourRepository,
            ILayoutItemRepository layoutItemRepository,
            IMachineRepository machineRepository,
            IMachineFaultRepository machineFaultRepository,
            IUserRepository userRepository,
            IVerificationTokenRepository verificationTokenRepository)
        {
            Announcement = announcementRepository;
            AnnouncementRead = announcementReadRepository;
            Appointment = appointmentRepository;
            City = cityRepository;
            ContactMessage = contactMessageRepository;
            District = districtRepository;
            Dormitory = dormitoryRepository;
            DormitoryMembership = dormitoryMembershipRepository;
            ExternalLogin = externalLoginRepository;
            LaundryRoom = laundryRoomRepository;
            LaundryRoomClosure = laundryRoomClosureRepository;
            LaundryRoomHour = laundryRoomHourRepository;
            LayoutItem = layoutItemRepository;
            Machine = machineRepository;
            MachineFault = machineFaultRepository;
            User = userRepository;
            VerificationToken = verificationTokenRepository;
        }


        public IAnnouncementRepository Announcement { get; }
        public IAnnouncementReadRepository AnnouncementRead { get; }
        public IAppointmentRepository Appointment { get; }
        public ICityRepository City { get; }
        public IContactMessageRepository ContactMessage { get; }
        public IDistrictRepository District { get; }
        public IDormitoryRepository Dormitory { get; }
        public IDormitoryMembershipRepository DormitoryMembership { get; }
        public IExternalLoginRepository ExternalLogin { get; }
        public ILaundryRoomRepository LaundryRoom { get; }
        public ILaundryRoomClosureRepository LaundryRoomClosure { get; }
        public ILaundryRoomHourRepository LaundryRoomHour { get; }
        public ILayoutItemRepository LayoutItem { get; }
        public IMachineRepository Machine { get; }
        public IMachineFaultRepository MachineFault { get; }
        public IUserRepository User { get; }
        public IVerificationTokenRepository VerificationToken { get; }
    }
}
