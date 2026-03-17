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

    public new async Task Update(Event entity, bool saveChanges = true, CancellationTokenSource? token = null)
    {
        if (entity == null)
        {
            throw new CustomException("Event is required.");
        }

        var existing = await _eventRepository.Get(entity.Id);
        if (existing == null)
        {
            throw new NotFoundException();
        }

        existing.Title = entity.Title;
        existing.Description = entity.Description;
        existing.Location = entity.Location;
        existing.StartDate = entity.StartDate;
        existing.EndDate = entity.EndDate;
        existing.Capacity = entity.Capacity;
        existing.PricePerPerson = entity.PricePerPerson;
        existing.IsPrivate = entity.IsPrivate;
        existing.CanGuestsInvite = entity.CanGuestsInvite;

        await base.Update(existing, saveChanges, token);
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
