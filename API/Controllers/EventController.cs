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
    public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> AddParticipants(
        Guid eventId,
        [FromBody] List<ParticipantRequestModel> participants)
    {
        var currentUser = CurrentUserService.CurrentUser;

        var participantsList = participants
            .Select(m => (m.UserId, m.IsManager))
            .ToList();
        var entities = await participantService.InviteParticipants(eventId, participantsList, currentUser!);

        var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(entities);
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
        var currentUser = CurrentUserService.CurrentUser;

        var participants = await participantService.GetParticipantsForEvent(eventId, currentUser!);
        var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(participants);
        return Ok(response);
    }

    [HttpPatch("{eventId}/participants/{userId:guid}")]
    public async Task<IActionResult> SetInvitationStatus(Guid eventId, Guid userId,[FromBody] bool hasAccepted)
    {
        var currentUser = CurrentUserService.CurrentUser;
        
        await participantService.SetInvitationStatus(eventId, userId, hasAccepted, currentUser!);

        return NoContent();
    }
}
