using API.Dtos;
using API.Models.RequestModels;
using API.Models.ResponseModels;
using AutoMapper;
using DAL.Models;

namespace API.Models.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ...existing code...
            CreateMap<UserResponseModel, User>().ReverseMap();
            CreateMap<AuthRequestModel, User>().ReverseMap();
            CreateMap<UserUpdateRequestModel, UserUpdateDto>().ReverseMap();
            
            // DTO mappings
            CreateMap<UserCreateDto, User>()
                .ForMember(dest => dest.Initials, opt => opt.Ignore())
                .ForMember(dest => dest.Color, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
                .ForMember(dest => dest.IsAdmin, opt => opt.MapFrom(src => false));
            
            CreateMap<UserUpdateDto, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
                .ForMember(dest => dest.Initials, opt => opt.Ignore())
                .ForMember(dest => dest.IsAdmin, opt => opt.Ignore());
            
            CreateMap<User, UserResponseDto>();
            
            CreateMap<User, UserCreateDto>().ReverseMap();
            
            CreateMap<UserUpdateRequestModel, UserUpdateDto>();
        }
    }
}

