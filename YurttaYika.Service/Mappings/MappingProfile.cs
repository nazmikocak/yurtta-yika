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
            CreateMap<City, CityResponseDto>();
            CreateMap<District, DistrictResponseDto>();
            CreateMap<Dormitory, DormitoryOptionResponseDto>();

            CreateMap<DormitoryMembership, MembershipResponseDto>()
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(membership => membership.Dormitory!.Name))
                .ForMember(dto => dto.AppliedAt, options => options.MapFrom(membership => TurkeyTimeConverter.FromUtc(membership.CreatedAt)));

            CreateMap<User, ManagerResponseDto>()
                .ForMember(dto => dto.FullName, options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));
            CreateMap<Dormitory, DormitoryResponseDto>()
                .ForMember(dto => dto.CityId, options => options.MapFrom(dormitory => dormitory.District!.CityId))
                .ForMember(dto => dto.CityName, options => options.MapFrom(dormitory => dormitory.District!.City!.Name))
                .ForMember(dto => dto.DistrictName, options => options.MapFrom(dormitory => dormitory.District!.Name))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(dormitory => TurkeyTimeConverter.FromUtc(dormitory.CreatedAt)));

            CreateMap<Student, StudentResponseDto>()
                .ForMember(dto => dto.FullName, options => options.MapFrom(student => $"{student.FirstName} {student.LastName}"))
                .ForMember(dto => dto.Status, options => options.MapFrom(student => student.Status == MembershipStatus.Pending
                    ? StudentStatus.Pending
                    : student.BlockedUntil == null ? StudentStatus.Approved : StudentStatus.Blocked))
                .ForMember(dto => dto.BlockedUntil, options => options.MapFrom(student => TurkeyTimeConverter.FromUtc(student.BlockedUntil)))
                .ForMember(dto => dto.AppliedAt, options => options.MapFrom(student => TurkeyTimeConverter.FromUtc(student.CreatedAt)))
                .ForMember(dto => dto.ReviewerName, options => options.MapFrom(student => student.ReviewerFirstName == null ? null : $"{student.ReviewerFirstName} {student.ReviewerLastName}"));

            CreateMap<Attendant, AttendantResponseDto>()
                .ForMember(dto => dto.FullName, options => options.MapFrom(attendant => $"{attendant.FirstName} {attendant.LastName}"))
                .ForMember(dto => dto.CardCode, options => options.MapFrom(attendant => $"{attendant.CardPrefix} {attendant.CardNumber:D4}"))
                .ForMember(dto => dto.LastLoginAt, options => options.MapFrom(attendant => TurkeyTimeConverter.FromUtc(attendant.LastLoginAt)))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(attendant => TurkeyTimeConverter.FromUtc(attendant.CreatedAt)));

            CreateMap<LaundryRoom, LaundryRoomResponseDto>();
            CreateMap<LaundryRoomClosure, LaundryRoomClosureResponseDto>();
            CreateMap<Machine, MachineResponseDto>();
            CreateMap<LayoutItem, LayoutItemResponseDto>();
            CreateMap<Appointment, AppointmentResponseDto>()
                .ForMember(dto => dto.StartsAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.StartsAt)))
                .ForMember(dto => dto.EndsAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.EndsAt)))
                .ForMember(dto => dto.CancelUntil, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CancelUntil)))
                .ForMember(dto => dto.CheckInOpensAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CheckInOpensAt)))
                .ForMember(dto => dto.CheckInClosesAt, options => options.MapFrom(appointment => TurkeyTimeConverter.FromUtc(appointment.CheckInClosesAt)))
                .ForMember(dto => dto.CanCancel, options => options.MapFrom(appointment => appointment.Status == AppointmentStatus.Booked && appointment.CancelUntil >= DateTime.UtcNow))
                .ForMember(dto => dto.MachineName, options => options.MapFrom(appointment => MachineNameFormatter.Format(appointment.MachineCode, appointment.MachineType)))
                .ForMember(dto => dto.TicketCode, options => options.MapFrom(appointment => TicketCodeGenerator.Format(appointment.TicketCode)));

            CreateMap<User, UserResponseDto>()
                .ForMember(dto => dto.FullName, options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"))
                .ForMember(dto => dto.DormitoryName, options => options.MapFrom(user => user.Membership!.Dormitory!.Name))
                .ForMember(dto => dto.LastLoginAt, options => options.MapFrom(user => TurkeyTimeConverter.FromUtc(user.LastLoginAt)))
                .ForMember(dto => dto.CreatedAt, options => options.MapFrom(user => TurkeyTimeConverter.FromUtc(user.CreatedAt)));
            CreateMap<User, SessionResponseDto>()
                .ForMember(dto => dto.UserId, options => options.MapFrom(user => user.Id));
            CreateMap<User, HomeResponseDto>()
                .ForMember(dto => dto.NextAppointment, options => options.Ignore());
            CreateMap<User, AccountResponseDto>()
                .ForMember(dto => dto.HasPassword, options => options.MapFrom(user => user.PasswordHash != null));
        }
    }
}
