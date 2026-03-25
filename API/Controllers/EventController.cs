using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;

public class EventController(
    IEventService eventService,
    IParticipantService participantService,
    IMapper mapper,
    ICurrentUserService currentUserService): GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>
    (eventService, mapper,currentUserService)
{
    [HttpPost("{eventId}/participants")]
    public async Task<ActionResult<ParticipantResponseModel>> AddParticipant(Guid eventId,[FromBody] ParticipantRequestModel model)
    {
        var currentUser = CurrentUserService.CurrentUser;
        if (currentUser == null)
        {
            return Unauthorized();
        }

        var entity = await participantService.InviteByEmail(eventId, model.Email, currentUser);

        var response = Mapper.Map<ParticipantResponseModel>(entity);
        return Created($"api/events/{eventId}/participants", response);
    }

    [HttpGet("participating/{userId:guid}")]
    public async Task<IActionResult> GetParticipantUserId(Guid userId)
    {
        var events = await eventService.GetByParticipantUserId(userId);
        var response = Mapper.Map<IEnumerable<EventResponseModel>>(events);
        return Ok(response);
    }

    [HttpGet("{eventId}/participants")]
    public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> GetParticipants(Guid eventId)
    {
        var filter = new ParticipantSearchModel { EventId = eventId };
        var participants = await participantService.GetBySearchModel(filter);
        var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(participants);
        return Ok(response);
    }

    [HttpPatch("{eventId}/participants/{userId:guid}")]
    public async Task<IActionResult> SetInvitationStatus(Guid eventId, Guid userId,[FromBody] bool hasAccepted)
    {
        var currentUser = CurrentUserService.CurrentUser;
        if (currentUser == null)
        {
            return Unauthorized();
        }

        await participantService.SetInvitationStatus(eventId, userId, hasAccepted, currentUser);

        return NoContent();
    }
}
