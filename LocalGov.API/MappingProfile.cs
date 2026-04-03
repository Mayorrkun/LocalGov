using AutoMapper;
using LocalGov.Contracts.DTOs;
using LocalGov.Entities.Models;

namespace LocalGov.API
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {
            //company 
            CreateMap<Company, CompanyDto>()
                    .ForMember(dest => dest.NumberOfUsers, opt => opt.MapFrom(src => src.Users.Count))
                    .ForMember(dest => dest.Owner, opt => opt.MapFrom(src => src.Owner));

            CreateMap<CompanyForCreationDto, Company>();
            CreateMap<CompanyForUpdateDto, Company>();

            //User
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src =>
                src.Company != null ? src.Company.Name : null));
            CreateMap<UserForRegistrationDto, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(
                    src => src.Email))
                .ForMember(dest => dest.Email, opt =>
                opt.MapFrom(src => src.Email));

            CreateMap<UserForUpdateDto, User>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(
                    src => src.IsActive));

            //Role
            CreateMap<Role, RoleDto>()
                .ForMember(dest => dest.AssignedUsers, opt => opt.Ignore());

            CreateMap<RoleForCreationDto, Role>();
            CreateMap<RoleForUpdateDto, Role>();

            //Audit
            CreateMap<Audit, AuditDto>();
        }
    }
}
