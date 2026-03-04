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
           
            CreateMap<UserResponseModel, User>().ReverseMap();
            CreateMap<AuthRequestModel, User>().ReverseMap();
            CreateMap<UserUpdateRequestModel, UserUpdateDto>().ReverseMap();
            CreateMap<User, UserResponseDto>().ReverseMap();
            CreateMap<User, UserCreateDto>().ReverseMap();
            CreateMap<UserUpdateRequestModel, UserUpdateDto>().ReverseMap();
        }
    }
}

