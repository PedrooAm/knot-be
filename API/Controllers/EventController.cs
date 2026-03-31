using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DAL.Filters;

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
        : GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>(eventService, mapper, currentUserService)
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
        public async Task<IActionResult> CreateItemForEvent
            (Guid eventId, 
                [FromBody] IEnumerable<ItemRequestModel> requests)
        {
            var items = mapper.Map<IEnumerable<Item>>(requests);

            foreach (var item in items) 
            {
                item.EventId = eventId;
                item.CreatorUserId = currentUserService.UserId;
            }
            var created = await itemService.CreateAsync(items, currentUserService.UserId);
            var response = mapper.Map<IEnumerable<ItemResponseModel>>(created);
            
            return Ok(response);
        }
        [HttpPatch("{eventId:guid}/items/{itemId:guid}/assign/{assignedUserId?}")]
        public async Task<IActionResult> AssignItem(Guid eventId, Guid itemId, Guid? assignedUserId = null)
        {
            await itemService.AssignAsync(
                itemId,
                assignedUserId,
                currentUserService.UserId); 
            return NoContent();
        }
        [HttpPatch("{eventId:guid}/items/{itemId:guid}/status")]
        public async Task<IActionResult> SetItemStatus(
            Guid eventId,
            Guid itemId,
            [FromQuery] bool accepted) 
        {
            await itemService.SetStatusAsync(
                itemId,
                accepted,
                currentUserService.UserId);

            return NoContent();
        }
        
        [HttpPatch("{eventId:guid}/items/{itemId:guid}")]
        public async Task<IActionResult> UpdateItem(
            Guid eventId,
            Guid itemId,
            [FromBody] ItemRequestModel request)
        {
            var item = mapper.Map<Item>(request);
            item.Id = itemId;
            item.EventId = eventId;

            await itemService.UpdateAsync(item, currentUserService.UserId);
            return NoContent();
        }
        
        [HttpDelete("{eventId:guid}/items")]
        public async Task<IActionResult> DeleteItems([FromBody] IEnumerable<Guid> itemIds)
        {
            await itemService.DeleteMultipleAsync(itemIds);
            return NoContent();
        }

        [HttpDelete("{eventId:guid}/items/{itemId:guid}")]
        public async Task<IActionResult> DeleteItem(Guid eventId, Guid itemId) 
        {
            await itemService.DeleteAsync(itemId, currentUserService.UserId);
            return NoContent();
        }
    }
}