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
        [HttpGet("participating/{userId:guid}")]
        public async Task<IActionResult> GetByParticipantUserId(Guid userId)
        {
            var events = await eventService.GetByParticipantUserId(userId);
            var response = mapper.Map<IEnumerable<EventResponseModel>>(events);
            return Ok(response);
        }

        [HttpGet("{eventId:guid}/items")]
        public async Task<IActionResult> GetItemsByEvent(Guid eventId)
        {
            var items = await itemService.GetByEventIdAsync(eventId);
            var response = mapper.Map<IEnumerable<ItemResponseModel>>(items);

            return Ok(response);
        }

        [HttpPost("{eventId:guid}/items")]
        public async Task<IActionResult> AddItemsToEvent(
            Guid eventId,
            [FromBody] IEnumerable<ItemRequestModel> requests)
{
            var items = mapper.Map<IEnumerable<ItemService>>(requests).ToList();

            foreach (var item in items)
            {
                item.EventId = eventId;
            }

            var created = await itemService.CreateMultipleAsync(items, CurrentUserService.CurrentUser!.Id);
            var response = mapper.Map<IEnumerable<ItemResponseModel>>(created);

            return Ok(response);
        }

        [HttpPatch("{eventId:guid}/items/{itemId:guid}/assign/{assignedUserId?}")]
        public async Task<IActionResult> AssignItem(Guid eventId, Guid itemId, Guid? assignedUserId = null)
        {
            await itemService.AssignAsync(itemId, assignedUserId, CurrentUserService.CurrentUser!.Id);
            return NoContent();
        }

        [HttpPatch("{eventId:guid}/items/{itemId:guid}/status")]
        public async Task<IActionResult> SetItemStatus(Guid eventId, Guid itemId, [FromQuery] bool accepted)
        {
            await itemService.SetStatusAsync(itemId, accepted, CurrentUserService.CurrentUser!.Id);
            return NoContent();
        }

        [HttpPatch("{eventId:guid}/items/{itemId:guid}")]
        public async Task<IActionResult> UpdateItem(Guid eventId, Guid itemId, [FromBody] ItemRequestModel request)
        {
            var item = mapper.Map<ItemService>(request);
            item.Id = itemId;
            item.EventId = eventId;

            await itemService.Update(item, CurrentUserService.CurrentUser);
            return NoContent();
        }

        [HttpDelete("{eventId:guid}/items")]
        public async Task<IActionResult> DeleteItems(
            Guid eventId,
            [FromQuery] Guid[] itemIds)
        {
            var currentUser = CurrentUserService.CurrentUser
                              ?? throw new UnauthorizedAccessException();

            await itemService.DeleteItemsAsync(itemIds, currentUser);
            return NoContent();
        }
    }
}