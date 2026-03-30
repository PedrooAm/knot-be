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
            CreateMap<EventRequestModel, Event>().ReverseMap();
            CreateMap<EventResponseModel, Event>().ReverseMap();
            
            CreateMap<ItemRequestModel, Item>().ReverseMap();
            
            CreateMap<Item, ItemResponseModel>()
                .ForMember(dest => dest.IsAccepted, opt => opt.MapFrom(src => src.HasAccepted))
                .ReverseMap();

            CreateMap<User, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore());

            CreateMap<UserRequestModel, User>().ReverseMap();
            CreateMap<UserResponseModel, User>().ReverseMap();
            CreateMap<AuthRequestModel, User>().ReverseMap();
        }
    }
}