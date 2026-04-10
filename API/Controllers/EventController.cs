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
    /// <summary>
    /// invite participants by EventId
    /// </summary>
    /// <param name="eventId"></param>
    /// <param name="participants"></param>
    /// <returns></returns>
    [HttpPost("{eventId}/participants")]
    public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> AddParticipants(
        Guid eventId,
        [FromBody] List<ParticipantRequestModel> participants)
    {
        var participantsList = Mapper.Map<List<EventParticipant>>(participants);
        var entities = await participantService.InviteParticipants(eventId, participantsList, CurrentUserService.CurrentUser!);

        var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(entities);
        return Created($"api/events/{eventId}/participants", response);
    }

    /// <summary>
    /// Get Events by User id
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    [HttpGet("participating/{userId:guid}")]
    public async Task<IActionResult> GetParticipantUserId(Guid userId)
    {
        var events = await eventService.GetByParticipantUserId(userId);
        var response = Mapper.Map<IEnumerable<EventResponseModel>>(events);
        return Ok(response);
    }
/// <summary>
/// Get Participants by event Id
/// </summary>
/// <param name="eventId"></param>
/// <returns></returns>
    [HttpGet("{eventId}/participants")]
    public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> GetParticipants(Guid eventId)
    {
        var participants = await participantService.GetParticipantsForEvent(eventId, CurrentUserService.CurrentUser!);
        var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(participants);
        return Ok(response);
    }
/// <summary>
/// Accept the invite(true for yes and false for no)
/// </summary>
/// <param name="eventId"></param>
/// <param name="userId"></param>
/// <param name="hasAccepted"></param>
/// <returns></returns>
    [HttpPatch("{eventId}/participants/{userId:guid}")]
    public async Task<IActionResult> SetInvitationStatus(Guid eventId, Guid userId,[FromBody] bool hasAccepted)
    {
        await participantService.SetInvitationStatus(eventId, userId, hasAccepted, CurrentUserService.CurrentUser!);

        return NoContent();
    }

/// <summary>
/// Delete participants by id
/// </summary>
/// <param name="eventId"></param>
/// <param name="userId"></param>
/// <returns></returns>
    [HttpDelete("{eventId}/participants/{userId:guid}")]
    public async Task<IActionResult> RemoveParticipants(Guid eventId, Guid userId)
    {
        await participantService.RemoveParticipant(eventId, userId, CurrentUserService.CurrentUser!);
        
        return NoContent();
    }
}