using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;


namespace API.Controllers;

public class EventController(IEventService eventService, IMapper mapper, ICurrentUserService currentUserService)
    : GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>(eventService, mapper,
        currentUserService)
{
    
}
