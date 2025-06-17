using AutoMapper;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Mappings
{
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<City, LookupResponseDto>();
            CreateMap<District, LookupResponseDto>();
            CreateMap<Dormitory, LookupResponseDto>();

            CreateMap<DormitoryMembership, DormitoryMembershipResponseDto>()
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(membership => membership.Dormitory!.Name))
                .ForMember(dto => dto.AppliedAt, options => options.MapFrom(membership => TurkeyTimeConverter.FromUtc(membership.CreatedAt)));

            CreateMap<User, ManagerResponseDto>()
                .ForMember(dto => dto.FullName, options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));
            CreateMap<Dormitory, DormitoryResponseDto>()
                .ForMember(dto => dto.CityId, options => options.MapFrom(dormitory => dormitory.District!.CityId))
                .ForMember(dto => dto.CityName, options => options.MapFrom(dormitory => dormitory.District!.City!.Name))
                .ForMember(dto => dto.DistrictName, options => options.MapFrom(dormitory => dormitory.District!.Name))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(dormitory => TurkeyTimeConverter.FromUtc(dormitory.CreatedAt)));

            CreateMap<Dormitory, TopDormitoryResponseDto>()
                .ForMember(dto => dto.CityName, options => options.MapFrom(dormitory => dormitory.District!.City!.Name));

            CreateMap<DormitoryMembership, StudentMembershipResponseDto>()
                .ForMember(dto => dto.Id, options => options.MapFrom(membership => membership.UserId))
                .ForMember(dto => dto.FullName, options => options.MapFrom(membership => $"{membership.User!.FirstName} {membership.User.LastName}"))
                .ForMember(dto => dto.Email, options => options.MapFrom(membership => membership.User!.Email))
                .ForMember(dto => dto.IsEmailVerified, options => options.MapFrom(membership => membership.User!.IsEmailVerified))
                .ForMember(dto => dto.NationalIdLastTwo, options => options.MapFrom(membership => membership.User!.NationalIdLastTwo))
                .ForMember(dto => dto.Status, options => options.MapFrom(membership => membership.Status == MembershipStatus.Pending
                    ? StudentStatus.Pending
                    : membership.BlockedUntil == null ? StudentStatus.Approved : StudentStatus.Blocked))
                .ForMember(dto => dto.BlockedUntil, options => options.MapFrom(membership => TurkeyTimeConverter.FromUtc(membership.BlockedUntil)))
                .ForMember(dto => dto.AppliedAt, options => options.MapFrom(membership => TurkeyTimeConverter.FromUtc(membership.CreatedAt)))
                .ForMember(dto => dto.ReviewerName, options => options.MapFrom(membership => membership.ReviewedBy == null ? null : $"{membership.ReviewedBy.FirstName} {membership.ReviewedBy.LastName}"));

            CreateMap<DormitoryMembership, AttendantMembershipResponseDto>()
                .ForMember(dto => dto.Id, options => options.MapFrom(membership => membership.UserId))
                .ForMember(dto => dto.FirstName, options => options.MapFrom(membership => membership.User!.FirstName))
                .ForMember(dto => dto.LastName, options => options.MapFrom(membership => membership.User!.LastName))
                .ForMember(dto => dto.FullName, options => options.MapFrom(membership => $"{membership.User!.FirstName} {membership.User.LastName}"))
                .ForMember(dto => dto.Email, options => options.MapFrom(membership => membership.User!.Email))
                .ForMember(dto => dto.CardCode, options => options.MapFrom(membership => $"{membership.Dormitory!.CardPrefix} {membership.CardNumber:D4}"))
                .ForMember(dto => dto.IsActive, options => options.MapFrom(membership => membership.User!.IsActive))
                .ForMember(dto => dto.HasJoined, options => options.MapFrom(membership => membership.User!.HasJoined))
                .ForMember(dto => dto.LastLoginAt, options => options.MapFrom(membership => TurkeyTimeConverter.FromUtc(membership.User!.LastLoginAt)))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(membership => TurkeyTimeConverter.FromUtc(membership.User!.CreatedAt)));

            CreateMap<LaundryRoom, LaundryRoomResponseDto>();
            CreateMap<LaundryRoomClosure, LaundryRoomClosureResponseDto>();
            CreateMap<Machine, MachineResponseDto>()
                .ForMember(dto => dto.Name, options => options.MapFrom(machine => MachineNameFormatter.Format(machine.Code, machine.Type)))
                .ForMember(dto => dto.LaundryRoomName, options => options.MapFrom(machine => machine.LaundryRoom!.Name));
            CreateMap<MachineFault, MachineFaultResponseDto>()
                .ForMember(dto => dto.MachineName, options => options.MapFrom(fault => MachineNameFormatter.Format(fault.Machine!.Code, fault.Machine.Type)))
                .ForMember(dto => dto.MachineType, options => options.MapFrom(fault => fault.Machine!.Type))
                .ForMember(dto => dto.LaundryRoomName, options => options.MapFrom(fault => fault.Machine!.LaundryRoom!.Name))
                .ForMember(dto => dto.ReporterName, options => options.MapFrom(fault => $"{fault.ReportedBy!.FirstName} {fault.ReportedBy.LastName}"))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(fault => TurkeyTimeConverter.FromUtc(fault.CreatedAt)))
                .ForMember(dto => dto.ResolvedAt, options => options.MapFrom(fault => TurkeyTimeConverter.FromUtc(fault.ResolvedAt)));
            CreateMap<LayoutItem, LayoutItemResponseDto>();
            CreateMap<Appointment, AppointmentResponseDto>()
                .ForMember(dto => dto.StartsAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.StartsAt)))
                .ForMember(dto => dto.EndsAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.EndsAt)))
                .ForMember(dto => dto.CancelUntil, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CancelUntil)))
                .ForMember(dto => dto.CheckInOpensAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CheckInOpensAt)))
                .ForMember(dto => dto.CheckInClosesAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CheckInClosesAt)))
                .ForMember(dto => dto.CanCancel, options => options.MapFrom(appointment => appointment.Status == AppointmentStatus.Booked && appointment.CancelUntil >= DateTime.UtcNow))
                .ForMember(dto => dto.MachineCode, options => options.MapFrom(appointment => appointment.Machine!.Code))
                .ForMember(dto => dto.MachineType, options => options.MapFrom(appointment => appointment.Machine!.Type))
                .ForMember(dto => dto.MachineName, options => options.MapFrom(appointment => MachineNameFormatter.Format(appointment.Machine!.Code, appointment.Machine.Type)))
                .ForMember(dto => dto.LaundryRoomName, options => options.MapFrom(appointment => appointment.Machine!.LaundryRoom!.Name))
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(appointment => appointment.Machine!.LaundryRoom!.Dormitory!.Name))
                .ForMember(dto => dto.FirstName, options => options.MapFrom(appointment => appointment.User!.FirstName))
                .ForMember(dto => dto.LastName, options => options.MapFrom(appointment => appointment.User!.LastName))
                .ForMember(dto => dto.Email, options => options.MapFrom(appointment => appointment.User!.Email))
                .ForMember(dto => dto.RoomNumber, options => options.MapFrom(appointment => appointment.User!.Membership!.RoomNumber))
                .ForMember(dto => dto.CheckedInAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CheckedInAt)))
                .ForMember(dto => dto.TicketCode, options => options.MapFrom(appointment => TicketCodeGenerator.Format(appointment.TicketCode)));

            CreateMap<Announcement, AnnouncementResponseDto>()
                .ForMember(dto => dto.StartsAt, options => options.MapFrom(announcement => TurkeyTimeConverter.FromUtc(announcement.StartsAt)))
                .ForMember(dto => dto.EndsAt, options => options.MapFrom(announcement => TurkeyTimeConverter.FromUtc(announcement.EndsAt)))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(announcement => TurkeyTimeConverter.FromUtc(announcement.CreatedAt)))
                .ForMember(dto => dto.Status, options => options.MapFrom(announcement => announcement.StartsAt > DateTime.UtcNow
                    ? AnnouncementStatus.Planned
                    : announcement.EndsAt > DateTime.UtcNow ? AnnouncementStatus.Published : AnnouncementStatus.Ended));
            CreateMap<Announcement, AnnouncementNotificationResponseDto>()
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(announcement => announcement.Dormitory == null ? null : announcement.Dormitory.Name))
                .ForMember(dto => dto.StartsAt, options => options.MapFrom(announcement => TurkeyTimeConverter.FromUtc(announcement.StartsAt)));
            CreateMap<ContactMessage, ContactMessageResponseDto>()
                .ForMember(dto => dto.IsRead, options => options.MapFrom(message => message.ReadAt != null))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(message => TurkeyTimeConverter.FromUtc(message.CreatedAt)));

            CreateMap<User, UserResponseDto>()
                .ForMember(dto => dto.FullName, options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"))
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(user => user.Membership!.Dormitory!.Name))
                .ForMember(dto => dto.LastLoginAt, options => options.MapFrom(user => TurkeyTimeConverter.FromUtc(user.LastLoginAt)))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(user => TurkeyTimeConverter.FromUtc(user.CreatedAt)));
            CreateMap<User, SessionResponseDto>()
                .ForMember(dto => dto.UserId, options => options.MapFrom(user => user.Id))
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(user => user.Membership!.Dormitory!.Name));
            CreateMap<User, UserAccountResponseDto>()
                .ForMember(dto => dto.HasPassword, options => options.MapFrom(user => user.PasswordHash != null));
        }
    }
}
