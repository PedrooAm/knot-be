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

    public Task<IEnumerable<Event>> GetByCreatorUserId(Guid userId)
    {
        return _eventRepository.GetByCreatorUserId(userId);
    }

    public Task<IEnumerable<Event>> GetByParticipantUserId(Guid userId)
    {
        return _eventRepository.GetByParticipantUserId(userId);
    }

    public override async Task Update(Event entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null)
    {
        if (entity == null)
        {
            throw new CustomException("Event is required.");
        }

        if (currentUser == null)
        {
            throw new CustomException("No authenticated user.");
        }

        var @event = await _eventRepository.Get(entity.Id);
        if (@event == null)
        {
            throw new NotFoundException();
        }

        if (@event.CreatorUserId != currentUser.Id && !currentUser.IsAdmin)
        {
            throw new CustomException("You do not have permission to update this event.");
        }

        @event.Title = entity.Title;
        @event.Description = entity.Description;
        @event.Location = entity.Location;
        @event.StartDate = entity.StartDate;
        @event.EndDate = entity.EndDate;
        @event.Capacity = entity.Capacity;
        @event.PricePerPerson = entity.PricePerPerson;
        @event.IsPrivate = entity.IsPrivate;
        @event.CanGuestsInvite = entity.CanGuestsInvite;

        await base.Update(@event, currentUser, saveChanges, token);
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
