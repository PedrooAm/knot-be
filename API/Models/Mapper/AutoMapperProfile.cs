﻿using API.Models.RequestModels;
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
            CreateMap<UserRequestModel,User>().ReverseMap();
            CreateMap<EventRequestModel, Event>().ReverseMap();
            CreateMap<EventResponseModel, Event>().ReverseMap();
            CreateMap<ItemRequestModel, Item>().ReverseMap();
            CreateMap<Item, ItemResponseModel>().ReverseMap(); 
            CreateMap<UserRequestModel, User>().ReverseMap();
            CreateMap<UserResponseModel, User>().ReverseMap();
            CreateMap<AuthRequestModel, User>().ReverseMap();
            CreateMap<ParticipantRequestModel,EventParticipant>().ReverseMap();
            CreateMap<ParticipantResponseModel,EventParticipant>().ReverseMap();
        }
    }
}
