using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class EventController(IEventService eventService, IMapper mapper, ICurrentUserService currentUserService)
    : GenericController<Event, EventRequestModel, EventResponseModel, EventSearchModel>(eventService, mapper,
        currentUserService)
{
    [HttpGet("created-by/{userId:guid}")]
    public async Task<IActionResult> GetCreatedBy(Guid userId)
    {
        var events = await eventService.GetByCreatorUserId(userId);
        var response = Mapper.Map<IEnumerable<EventResponseModel>>(events);
        return Ok(response);
    }

    [HttpGet("participating/{userId:guid}")]
    public async Task<IActionResult> GetParticipating(Guid userId)
    {
        var events = await eventService.GetByParticipantUserId(userId);
        var response = Mapper.Map<IEnumerable<EventResponseModel>>(events);
        return Ok(response);
    }

    protected override async Task InsertAction(Event entity)
    {
        var currentUser = CurrentUserService.CurrentUser;
        if (currentUser == null)
        {
            throw new InvalidOperationException("No authenticated user.");
        }

        entity.CreatorUserId = currentUser.Id;
        await base.InsertAction(entity);
    }

    [HttpPut("{id:guid}")]
    public override async Task<ActionResult> Update(Guid id, [FromBody] EventRequestModel entity)
    {
        var currentUser = CurrentUserService.CurrentUser;
        if (currentUser == null)
        {
            return Forbid();
        }

        var existing = await GenericBusiness.Get(id);
        if(existing == null) return NotFound();
        
        if(existing.CreatorUserId != currentUser.Id && !currentUser.IsAdmin)
        {
            return Forbid();
        }
        return await base.Update(id, entity);
    }

    [HttpDelete("{id:guid}")]
    public override async Task<ActionResult> DeleteById(Guid id)
    {
        var currentUser = CurrentUserService.CurrentUser;
        if (currentUser == null)
        {
            return Forbid();
        }

        var existing = await GenericBusiness.Get(id);
        if (existing == null) return NotFound();

        if (existing.CreatorUserId != currentUser.Id && !currentUser.IsAdmin)
        {
            return Forbid();
        }
        return await base.DeleteById(id);
    }
    
    
}
