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
        IParticipantService participantService,
        IMapper mapper,
        ICurrentUserService currentUserService,
        IWebHostEnvironment webHostEnvironment)
        : GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>(
            eventService, mapper, currentUserService)
    {
        private const long MaxImageSizeInBytes = 5 * 1024 * 1024;
        private static readonly Dictionary<string, string> AllowedImageContentTypes = new()
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
        };

        /// <summary>
        /// Uploads or replaces the image for a specific event.
        /// </summary>
        [HttpPost("{eventId:guid}/image")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<EventResponseModel>> UploadImage(Guid eventId, IFormFile image)
        {
            if (image.Length == 0)
            {
                return BadRequest(new { error = "Image is required." });
            }

            if (image.Length > MaxImageSizeInBytes)
            {
                return BadRequest(new { error = "Image must be 5MB or smaller." });
            }

            if (!AllowedImageContentTypes.TryGetValue(image.ContentType, out var extension))
            {
                return BadRequest(new { error = "Only JPEG, PNG images are allowed." });
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var uploadDirectory = Path.Combine(webHostEnvironment.WebRootPath ?? "wwwroot", "uploads", "events");

            Directory.CreateDirectory(uploadDirectory);

            var filePath = Path.Combine(uploadDirectory, fileName);

            await using (var stream = System.IO.File.Create(filePath))
            {
                await image.CopyToAsync(stream);
            }

            var imageUrl = $"/uploads/events/{fileName}";
            var updatedEvent = await eventService.UpdateImageUrl(eventId, imageUrl, CurrentUserService.CurrentUser);
            var response = Mapper.Map<EventResponseModel>(updatedEvent);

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
}
