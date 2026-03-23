using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class EventService(IEventRepository repository)
    : EntitiesService<Event, EventSearchModel>(repository), IEventService
{
    private readonly IEventRepository _eventRepository = repository;
    
    
    public Task<IEnumerable<Event>> GetByParticipantUserId(Guid userId)
    {
        return _eventRepository.GetByParticipantUserId(userId);
    }

    public override async Task Insert(Event entity, User? currentUser = null, CancellationTokenSource? token = null)
    {
        
        entity.CreatorUserId = currentUser.Id;

        await base.Insert(entity, currentUser, token);
    }

    public override async Task DeleteById(Guid id, User? currentUser = null, CancellationTokenSource? token = null)
    {
        
        var existingEvent = await _eventRepository.Get(id);
        if (existingEvent == null)
        {
            throw new NotFoundException();
        }

        if (existingEvent.CreatorUserId != currentUser.Id && !currentUser.IsAdmin)
        {
            throw new CustomException("You do not have permission to delete this event.");
        }

        await base.Delete(existingEvent, currentUser, token);
    }

    public override async Task Update(Event entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null)
    {
        
        var existingEvent = await _eventRepository.Get(entity.Id);
        if (existingEvent == null)
        {
            throw new NotFoundException();
        }

        if (existingEvent.CreatorUserId != currentUser.Id && !currentUser.IsAdmin)
        {
            throw new CustomException("You do not have permission to update this event.");
        }

        existingEvent.Title = entity.Title;
        existingEvent.Description = entity.Description;
        existingEvent.Location = entity.Location;
        existingEvent.StartDate = entity.StartDate;
        existingEvent.EndDate = entity.EndDate;
        existingEvent.Capacity = entity.Capacity;
        existingEvent.PricePerPerson = entity.PricePerPerson;
        existingEvent.IsPrivate = entity.IsPrivate;
        existingEvent.CanGuestsInvite = entity.CanGuestsInvite;

        await base.Update(existingEvent, currentUser, saveChanges, token);
    }

    protected override Task<bool> Validate(Event entity)
    {
        if (entity == null)
        {
            throw new CustomException("Event is required.");
        }

        if (string.IsNullOrWhiteSpace(entity.Title))
        {
            throw new CustomException("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(entity.Description))
        {
            throw new CustomException("Description is required.");
        }

        if (string.IsNullOrWhiteSpace(entity.Location))
        {
            throw new CustomException("Location is required.");
        }

        if (entity.StartDate >= entity.EndDate)
        {
            throw new CustomException("StartDate must be before EndDate.");
        }

        if (entity.Capacity is <= 0)
        {
            throw new CustomException("Capacity must be greater than zero when provided.");
        }

        return entity.PricePerPerson is < 0 ? throw new CustomException("PricePerPerson must be zero or greater.") : Task.FromResult(true);
    }
}
