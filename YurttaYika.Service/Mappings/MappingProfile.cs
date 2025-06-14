using AutoMapper;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Models;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Mappings;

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

        CreateMap<User, SessionResponseDto>()
            .ForMember(dto => dto.UserId, options => options.MapFrom(user => user.Id));
        CreateMap<User, HomeResponseDto>();
        CreateMap<User, AccountResponseDto>()
            .ForMember(dto => dto.HasPassword, options => options.MapFrom(user => user.PasswordHash != null));
    }
}
