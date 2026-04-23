using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Controller responsible for managing events and their related items.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventController(
    IEventService eventService,
    IItemService itemService,
    IParticipantService participantService,
    IMapper mapper,
    ICurrentUserService currentUserService)
    : GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>(
        eventService, mapper, currentUserService)
{
    /// <summary>
    /// Retrieves all events where the specified user is a participant.
    /// </summary>
    [HttpGet("participating/{userId:guid}")]
    public async Task<IActionResult> GetByParticipantUserId(Guid userId)
    {
        var events = await eventService.GetByParticipantUserId(userId);
        var response = mapper.Map<IEnumerable<EventResponseModel>>(events);
        return Ok(response);
    }

    /// <summary>
    /// Retrieves all items associated with a specific event.
    /// </summary>
    [HttpGet("{eventId:guid}/items")]
    public async Task<IActionResult> GetItemsByEvent(Guid eventId)
    {
        var items = await itemService.GetByEventIdAsync(eventId);
        var response = mapper.Map<IEnumerable<ItemResponseModel>>(items);
        return Ok(response);
    }

    /// <summary>
    /// Adds multiple items to a specific event.
    /// </summary>
    [HttpPost("{eventId:guid}/items")]
    public async Task<IActionResult> AddItemsToEvent(
        Guid eventId,
        [FromBody] IEnumerable<ItemRequestModel> requests)
    {
        var items = mapper.Map<IEnumerable<Item>>(requests).ToList();

        foreach (var item in items)
        {
            item.EventId = eventId;
        }

        var created = await itemService.CreateMultipleAsync(items, CurrentUserService.CurrentUser!.Id);
        var response = mapper.Map<IEnumerable<ItemResponseModel>>(created);

        return Ok(response);
    }

    /// <summary>
    /// Sets the acceptance status of a specific item.
    /// </summary>
    [HttpPatch("{eventId:guid}/items/{itemId:guid}/status")]
    public async Task<IActionResult> SetItemStatus(Guid eventId, Guid itemId, [FromQuery] bool accepted)
    {
        await itemService.SetStatusAsync(itemId, accepted, CurrentUserService.CurrentUser!.Id);
        return NoContent();
    }

    /// <summary>
    /// Updates an existing item.
    /// </summary>
    [HttpPatch("{eventId:guid}/items/{itemId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid eventId, Guid itemId, [FromBody] ItemRequestModel request)
    {
        var item = mapper.Map<Item>(request);
        item.Id = itemId;
        item.EventId = eventId;

        await itemService.Update(item, CurrentUserService.CurrentUser);
        return NoContent();
    }

    /// <summary>
    /// Deletes multiple items from a specific event.
    /// </summary>
    [HttpDelete("{eventId:guid}/items")]
    public async Task<IActionResult> DeleteItems(
        Guid eventId,
        [FromQuery] Guid[]? itemIds,
        [FromQuery] string? name)
    {
        var currentUser = CurrentUserService.CurrentUser
                          ?? throw new UnauthorizedAccessException();

        await itemService.Delete(eventId, itemIds, name, currentUser);

        return NoContent();
    }

    /// <summary>
    /// Invite participants by EventId
    /// </summary>
    [HttpPost("{eventId:guid}/participants")]
    public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> AddParticipants(
        Guid eventId,
        [FromBody] List<ParticipantRequestModel> participants)
    {
        var participantsList = mapper.Map<List<EventParticipant>>(participants);

        var entities = await participantService.InviteParticipants(
            eventId,
            participantsList,
            CurrentUserService.CurrentUser!
        );

        var response = mapper.Map<IEnumerable<ParticipantResponseModel>>(entities);

        return Created($"api/events/{eventId}/participants", response);
    }

    /// <summary>
    /// Get Participants by event Id
    /// </summary>
    [HttpGet("{eventId:guid}/participants")]
    public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> GetParticipants(Guid eventId)
    {
        var participants = await participantService.GetParticipantsForEvent(
            eventId,
            CurrentUserService.CurrentUser!
        );

        var response = mapper.Map<IEnumerable<ParticipantResponseModel>>(participants);
        return Ok(response);
    }

    /// <summary>
    /// Accept/Reject invitation
    /// </summary>
    [HttpPatch("{eventId:guid}/participants/{userId:guid}")]
    public async Task<IActionResult> SetInvitationStatus(
        Guid eventId,
        Guid userId,
        [FromBody] bool hasAccepted)
    {
        await participantService.SetInvitationStatus(
            eventId,
            userId,
            hasAccepted,
            CurrentUserService.CurrentUser!
        );

        return NoContent();
    }

    /// <summary>
    /// Delete participant
    /// </summary>
    [HttpDelete("{eventId:guid}/participants/{userId:guid}")]
    public async Task<IActionResult> RemoveParticipants(Guid eventId, Guid userId)
    {
        await participantService.RemoveParticipant(
            eventId,
            userId,
            CurrentUserService.CurrentUser!
        );

        return NoContent();
    }
}