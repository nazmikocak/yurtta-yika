using AutoMapper;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class DashboardService : IDashboardService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<DashboardService> _logger;


        public DashboardService(IRepositoryManager repository, IMapper mapper, ILogger<DashboardService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<SuperAdminDashboardResponseDto> GetSuperAdminAsync(CancellationToken ct = default)
        {
            var dormitories = await _repository.Dormitory.GetAllAsync(null, null, null, null, "Name", "Asc", 1, int.MaxValue, ct) ?? [];
            var unreadMessageCount = await _repository.ContactMessage.GetCountAsync(null, null, false, ct);

            _logger.SuperAdminDashboardRead();
            return new SuperAdminDashboardResponseDto
            {
                DormitoryCount = dormitories.Count,
                StudentCount = dormitories.Sum(dormitory => dormitory.StudentCount),
                MachineCount = dormitories.Sum(dormitory => dormitory.MachineCount),
                MonthlyAppointmentCount = dormitories.Sum(dormitory => dormitory.MonthlyAppointmentCount),
                UnmanagedDormitoryCount = dormitories.Count(dormitory => dormitory.Manager is null),
                PendingInvitationCount = dormitories.Count(dormitory => dormitory.Manager is { HasJoined: false }),
                FaultyMachineCount = dormitories.Sum(dormitory => dormitory.FaultyMachineCount),
                UnreadMessageCount = unreadMessageCount,
                TopDormitories = _mapper.Map<List<TopDormitoryResponseDto>>(dormitories
                    .Where(dormitory => dormitory.MonthlyAppointmentCount > 0)
                    .OrderByDescending(dormitory => dormitory.MonthlyAppointmentCount)
                    .Take(5))
            };
        }


        /// <inheritdoc />
        public async Task<ManagerDashboardResponseDto> GetManagerAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(now));
            var lastWeek = today.AddDays(-7);
            var weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));

            var appointments = await _repository.Appointment.GetAllByDormitoryIdAsync(
                dormitory.Id, null, null, today, today, null, "StartsAt", "Asc", 1, int.MaxValue, ct) ?? [];
            appointments.RemoveAll(appointment => appointment.Status is AppointmentStatus.Cancelled);
            var lastWeekCount = await _repository.Appointment.GetCountByDormitoryIdAsync(dormitory.Id, null, null, lastWeek, lastWeek, null, ct);
            var lastWeekCancelledCount = await _repository.Appointment.GetCountByDormitoryIdAsync(dormitory.Id, null, null, lastWeek, lastWeek, AppointmentStatus.Cancelled, ct);

            // Both weeks are counted up to the same day, so an unfinished week is not compared with a whole one.
            var noShowCount = await _repository.Appointment.GetCountByDormitoryIdAsync(dormitory.Id, null, null, weekStart, today, AppointmentStatus.NoShow, ct);
            var lastWeekNoShowCount = await _repository.Appointment.GetCountByDormitoryIdAsync(dormitory.Id, null, null, weekStart.AddDays(-7), lastWeek, AppointmentStatus.NoShow, ct);

            var machines = await _repository.Machine.GetAllByDormitoryIdAsync(dormitory.Id, ct) ?? [];
            var busyMachineIds = appointments
                .Where(appointment => appointment.Status is AppointmentStatus.Booked or AppointmentStatus.CheckedIn && appointment.StartsAt <= now && appointment.EndsAt > now)
                .Select(appointment => appointment.MachineId)
                .ToHashSet();
            var availableMachines = machines.FindAll(machine => machine.Status is MachineStatus.Available);
            var busyMachineCount = availableMachines.Count(machine => busyMachineIds.Contains(machine.Id));

            var pendingStudentCount = await _repository.DormitoryMembership.GetStudentCountAsync(dormitory.Id, null, StudentStatus.Pending, null, null, ct);
            var pendingStudents = await _repository.DormitoryMembership.GetAllStudentsAsync(
                dormitory.Id, null, StudentStatus.Pending, null, null, new DateOnly(today.Year, today.Month, 1), "CreatedAt", "Asc", 1, 5, ct) ?? [];

            _logger.ManagerDashboardRead(userId);
            return new ManagerDashboardResponseDto
            {
                DormitoryName = dormitory.Name,
                TodayAppointmentCount = appointments.Count,
                LastWeekAppointmentCount = lastWeekCount - lastWeekCancelledCount,
                PendingStudentCount = pendingStudentCount,
                MachineCount = machines.Count,
                FaultyMachineCount = machines.Count(machine => machine.Status is MachineStatus.Faulty),
                MaintenanceMachineCount = machines.Count(machine => machine.Status is MachineStatus.Maintenance),
                BusyMachineCount = busyMachineCount,
                IdleMachineCount = availableMachines.Count - busyMachineCount,
                NoShowCount = noShowCount,
                LastWeekNoShowCount = lastWeekNoShowCount,
                HourlyAppointments =
                [
                    .. appointments
                        .GroupBy(appointment => TurkeyTimeConverter.FromUtc(appointment.StartsAt).Hour)
                        .OrderBy(group => group.Key)
                        .Select(group => new HourlyAppointmentResponseDto
                        {
                            Hour = group.Key,
                            WashingCount = group.Count(appointment => appointment.Machine!.Type is MachineType.Washing),
                            DryingCount = group.Count(appointment => appointment.Machine!.Type is MachineType.Drying)
                        })
                ],
                NextAppointments = _mapper.Map<List<AppointmentResponseDto>>(appointments
                        .Where(appointment => appointment.Status is AppointmentStatus.Booked && appointment.CheckInClosesAt >= now)
                        .Take(5)),
                PendingStudents = _mapper.Map<List<StudentMembershipResponseDto>>(pendingStudents)
            };
        }


        /// <inheritdoc />
        public async Task<AttendantDashboardResponseDto> GetAttendantAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(now));

            var appointments = await _repository.Appointment.GetAllByDormitoryIdAsync(
                dormitory.Id, null, null, today, today, null, "StartsAt", "Asc", 1, int.MaxValue, ct) ?? [];
            appointments.RemoveAll(appointment => appointment.Status is AppointmentStatus.Cancelled);
            var machines = await _repository.Machine.GetAllByDormitoryIdAsync(dormitory.Id, ct) ?? [];

            _logger.AttendantDashboardRead(userId);
            return new AttendantDashboardResponseDto
            {
                FirstName = user.FirstName,
                DormitoryName = dormitory.Name,
                TodayAppointmentCount = appointments.Count,
                CheckedInCount = appointments.Count(appointment => appointment.CheckedInAt is not null),
                FaultyMachineCount = machines.Count(machine => machine.Status is MachineStatus.Faulty),
                NextAppointments = _mapper.Map<List<AppointmentResponseDto>>(appointments
                        .Where(appointment => appointment.Status is AppointmentStatus.Booked && appointment.CheckInClosesAt >= now)
                        .Take(5))
            };
        }


        /// <inheritdoc />
        public async Task<StudentDashboardResponseDto> GetStudentAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);

            var response = new StudentDashboardResponseDto
            {
                FirstName = user.FirstName,
                Membership = _mapper.Map<DormitoryMembershipResponseDto?>(user.Membership)
            };
            if (user.Membership is not { Status: MembershipStatus.Approved })
            {
                _logger.StudentDashboardRead(userId);
                return response;
            }

            var now = DateTime.UtcNow;
            var localNow = TurkeyTimeConverter.FromUtc(now);
            var today = DateOnly.FromDateTime(localNow);
            var time = TimeOnly.FromDateTime(localNow);
            var dormitoryId = user.Membership.DormitoryId;

            var upcoming = await _repository.Appointment.GetAllByUserIdAsync(userId, true, null, 1, 1, ct);
            var announcements = await _repository.Announcement.GetAllByUserIdAsync(userId, ct);
            var rooms = await _repository.LaundryRoom.GetAllByDormitoryIdAsync(dormitoryId, today, ct) ?? [];
            var machines = await _repository.Machine.GetAllByDormitoryIdAsync(dormitoryId, ct) ?? [];
            var appointments = await _repository.Appointment.GetAllByDormitoryIdAsync(
                dormitoryId, null, null, today, today, null, "StartsAt", "Asc", 1, int.MaxValue, ct) ?? [];

            var openRoomIds = rooms.Where(room => room.IsActive && room.TodayOpensAt <= time && room.TodayClosesAt > time).Select(room => room.Id).ToHashSet();
            var busyMachineIds = appointments
                .Where(appointment => appointment.Status is AppointmentStatus.Booked or AppointmentStatus.CheckedIn && appointment.StartsAt <= now && appointment.EndsAt > now)
                .Select(appointment => appointment.MachineId)
                .ToHashSet();
            var idleMachines = machines.FindAll(machine => machine.Status is MachineStatus.Available && openRoomIds.Contains(machine.LaundryRoomId) && !busyMachineIds.Contains(machine.Id));

            _logger.StudentDashboardRead(userId);
            return response with
            {
                NextAppointment = _mapper.Map<AppointmentResponseDto?>(upcoming?.FirstOrDefault()),
                LastAnnouncement = _mapper.Map<AnnouncementNotificationResponseDto?>(announcements?.FirstOrDefault()),
                WashingMachineCount = machines.Count(machine => machine.Type is MachineType.Washing),
                IdleWashingMachineCount = idleMachines.Count(machine => machine.Type is MachineType.Washing),
                DryingMachineCount = machines.Count(machine => machine.Type is MachineType.Drying),
                IdleDryingMachineCount = idleMachines.Count(machine => machine.Type is MachineType.Drying)
            };
        }
    }
}
