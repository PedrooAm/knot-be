using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Controller responsible for managing events and their related items.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EventController(
        IEventService eventService,
        IParticipantService participantService,
        IItemService itemService,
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
        /// Invite participants by EventId.
        /// </summary>
        [HttpPost("{eventId}/participants")]
        public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> AddParticipants(
            Guid eventId,
            [FromBody] List<ParticipantRequestModel> participants)
        {
            var participantsList = Mapper.Map<List<EventParticipant>>(participants);
            var entities = await participantService.InviteParticipants(
                eventId,
                participantsList,
                CurrentUserService.CurrentUser!);

            var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(entities);
            return Created($"api/events/{eventId}/participants", response);
        }

        /// <summary>
        /// Get Participants by event Id.
        /// </summary>
        [HttpGet("{eventId}/participants")]
        public async Task<ActionResult<IEnumerable<ParticipantResponseModel>>> GetParticipants(Guid eventId)
        {
            var participants = await participantService.GetParticipantsForEvent(
                eventId,
                CurrentUserService.CurrentUser!);

            var response = Mapper.Map<IEnumerable<ParticipantResponseModel>>(participants);
            return Ok(response);
        }

        /// <summary>
        /// Accept the invite(true for yes and false for no).
        /// </summary>
        [HttpPatch("{eventId}/participants/{userId:guid}")]
        public async Task<IActionResult> SetInvitationStatus(
            Guid eventId,
            Guid userId,
            [FromBody] bool hasAccepted)
        {
            await participantService.SetInvitationStatus(
                eventId,
                userId,
                hasAccepted,
                CurrentUserService.CurrentUser!);

            return NoContent();
        }

        /// <summary>
        /// Delete participants by id.
        /// </summary>
        [HttpDelete("{eventId}/participants/{userId:guid}")]
        public async Task<IActionResult> RemoveParticipants(Guid eventId, Guid userId)
        {
            await participantService.RemoveParticipant(
                eventId,
                userId,
                CurrentUserService.CurrentUser!);

            return NoContent();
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

            var created = await itemService.CreateMultipleAsync(
                items,
                CurrentUserService.CurrentUser!.Id);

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
        /// Updates an existing item, including its assigned user if provided.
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
            [FromQuery] Guid[]? itemIds)
        {
            var currentUser = CurrentUserService.CurrentUser
                              ?? throw new UnauthorizedAccessException();

            if (itemIds == null || itemIds.Length == 0)
                return BadRequest("At least one itemId must be provided.");

            await itemService.Delete(eventId, itemIds, currentUser);

            return NoContent();
        }
    }
}