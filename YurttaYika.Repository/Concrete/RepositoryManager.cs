using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager(
            IAppointmentRepository appointmentRepository,
            IAttendantRepository attendantRepository,
            ICityRepository cityRepository,
            IDistrictRepository districtRepository,
            IDormitoryRepository dormitoryRepository,
            IDormitoryMembershipRepository dormitoryMembershipRepository,
            IExternalLoginRepository externalLoginRepository,
            ILaundryRoomRepository laundryRoomRepository,
            ILaundryRoomClosureRepository laundryRoomClosureRepository,
            ILaundryRoomHourRepository laundryRoomHourRepository,
            ILayoutItemRepository layoutItemRepository,
            IMachineRepository machineRepository,
            IStudentRepository studentRepository,
            IUserRepository userRepository,
            IVerificationTokenRepository verificationTokenRepository)
        {
            Appointment = appointmentRepository;
            Attendant = attendantRepository;
            City = cityRepository;
            District = districtRepository;
            Dormitory = dormitoryRepository;
            DormitoryMembership = dormitoryMembershipRepository;
            ExternalLogin = externalLoginRepository;
            LaundryRoom = laundryRoomRepository;
            LaundryRoomClosure = laundryRoomClosureRepository;
            LaundryRoomHour = laundryRoomHourRepository;
            LayoutItem = layoutItemRepository;
            Machine = machineRepository;
            Student = studentRepository;
            User = userRepository;
            VerificationToken = verificationTokenRepository;
        }


        public IAppointmentRepository Appointment { get; }
        public IAttendantRepository Attendant { get; }
        public ICityRepository City { get; }
        public IDistrictRepository District { get; }
        public IDormitoryRepository Dormitory { get; }
        public IDormitoryMembershipRepository DormitoryMembership { get; }
        public IExternalLoginRepository ExternalLogin { get; }
        public ILaundryRoomRepository LaundryRoom { get; }
        public ILaundryRoomClosureRepository LaundryRoomClosure { get; }
        public ILaundryRoomHourRepository LaundryRoomHour { get; }
        public ILayoutItemRepository LayoutItem { get; }
        public IMachineRepository Machine { get; }
        public IStudentRepository Student { get; }
        public IUserRepository User { get; }
        public IVerificationTokenRepository VerificationToken { get; }
    }
}
