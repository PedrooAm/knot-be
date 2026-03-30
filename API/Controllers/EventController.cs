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
    public class EventController : GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>
    {
        private readonly IEventService _eventService;
        private readonly IItemService _itemService;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public EventController(
            IEventService eventService,
            IItemService itemService,
            IMapper mapper,
            ICurrentUserService currentUserService)
            : base(eventService, mapper, currentUserService)
        {
            _eventService = eventService;
            _itemService = itemService;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        [HttpGet("{eventId:guid}/items")]
        public async Task<IActionResult> GetItemsByEvent(Guid eventId)
        {
            var items = await _itemService.GetByEventIdAsync(eventId);

            var response = _mapper.Map<IEnumerable<ItemResponseModel>>(items);

            return Ok(response);
        }

        [HttpPost("{eventId:guid}/items")]
        public async Task<IActionResult> CreateItemForEvent(Guid eventId, [FromBody] ItemRequestModel request)
        {
            var userId = _currentUserService.UserId;

            var item = new Item
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                EventId = eventId,
                AssignedUserId = request.AssignedUserId,
                CreatorUserId = userId,
                CreatedAt = DateTime.UtcNow,
                HasAccepted = (request.AssignedUserId == userId)
            };

            var created = await _itemService.CreateAsync(item, userId);

            var response = _mapper.Map<ItemResponseModel>(created);

            return CreatedAtAction(nameof(GetItemsByEvent), new { eventId }, response);
        }

        [HttpPatch("{eventId:guid}/items/{itemId:guid}/assign/{assignedUserId?}")]
        public async Task<IActionResult> AssignItem(Guid eventId, Guid itemId, Guid? assignedUserId = null)
        {
            var userId = _currentUserService.UserId;
            var targetUserId = assignedUserId ?? userId;

            await _itemService.AssignAsync(itemId, targetUserId, userId);

            return NoContent();
        }

        [HttpPatch("{eventId:guid}/items/{itemId:guid}/accept")]
        public async Task<IActionResult> AcceptItem(Guid eventId, Guid itemId)
        {
            await _itemService.AcceptAsync(itemId, _currentUserService.UserId);
            return NoContent();
        }

        [HttpPatch("{eventId:guid}/items/{itemId:guid}/decline")]
        public async Task<IActionResult> DeclineItem(Guid eventId, Guid itemId)
        {
            await _itemService.DeclineAsync(itemId, _currentUserService.UserId);
            return NoContent();
        }

        
        [HttpDelete("{eventId:guid}/items/{itemId:guid}")]
        public async Task<IActionResult> DeleteItem(Guid eventId, Guid itemId)
        {
            await _itemService.DeleteAsync(itemId, _currentUserService.UserId);
            return NoContent();
        }

        [HttpGet("participating/{userId:guid}")]
        public async Task<IActionResult> GetByParticipantUserId(Guid userId)
        {
            var events = await _eventService.GetByParticipantUserId(userId);
            var response = _mapper.Map<IEnumerable<EventResponseModel>>(events);
            return Ok(response);
        }
    }
}