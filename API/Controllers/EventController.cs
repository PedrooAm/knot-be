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
            [FromQuery] Guid[]? itemIds,
            [FromQuery] string? name)
        {
            var currentUser = CurrentUserService.CurrentUser
                              ?? throw new UnauthorizedAccessException();

            await itemService.Delete(
                eventId: eventId,
                itemIds: itemIds,
                name: name,
                currentUser: currentUser
            );

            return NoContent();
        }
    }
}
        
