using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete
{
    public sealed class ServiceManager : IServiceManager
    {
        public ServiceManager(
            IAnnouncementService announcementService,
            IAppointmentService appointmentService,
            IAuthService authService,
            ICityService cityService,
            IContactMessageService contactMessageService,
            IDashboardService dashboardService,
            IDistrictService districtService,
            IDormitoryService dormitoryService,
            IDormitoryMembershipService dormitoryMembershipService,
            ILaundryRoomService laundryRoomService,
            ILaundryRoomClosureService laundryRoomClosureService,
            IMachineService machineService,
            IMachineFaultService machineFaultService,
            IUserService userService)
        {
            Announcement = announcementService;
            Appointment = appointmentService;
            Auth = authService;
            City = cityService;
            ContactMessage = contactMessageService;
            Dashboard = dashboardService;
            District = districtService;
            Dormitory = dormitoryService;
            DormitoryMembership = dormitoryMembershipService;
            LaundryRoom = laundryRoomService;
            LaundryRoomClosure = laundryRoomClosureService;
            Machine = machineService;
            MachineFault = machineFaultService;
            User = userService;
        }


        public IAnnouncementService Announcement { get; }
        public IAppointmentService Appointment { get; }
        public IAuthService Auth { get; }
        public ICityService City { get; }
        public IContactMessageService ContactMessage { get; }
        public IDashboardService Dashboard { get; }
        public IDistrictService District { get; }
        public IDormitoryService Dormitory { get; }
        public IDormitoryMembershipService DormitoryMembership { get; }
        public ILaundryRoomService LaundryRoom { get; }
        public ILaundryRoomClosureService LaundryRoomClosure { get; }
        public IMachineService Machine { get; }
        public IMachineFaultService MachineFault { get; }
        public IUserService User { get; }
    }
}
