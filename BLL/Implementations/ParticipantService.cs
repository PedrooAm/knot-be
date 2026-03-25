using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ParticipantService(
    IParticipantRepository repository,
    IEventRepository eventRepository,
    IUserService userService)
    : EntitiesService<EventParticipant, ParticipantSearchModel>(repository), IParticipantService
{
    public async Task<EventParticipant> InviteByEmail(Guid eventId, string email, User currentUser)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new CustomException("Email is required.");
        }

        var ev = await eventRepository.Get(eventId);
        if (ev == null)
        {
            throw new NotFoundException();
        }

        var isManager = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId, UserId = currentUser.Id, IsManager = true }))
            .Any();

        if (!currentUser.IsAdmin && ev.CreatorUserId != currentUser.Id && !isManager)
        {
            throw new CustomException("You do not have permission to invite participants.");
        }

        var user = (await userService.GetBySearchModel(new UserSearchModel { Email = email }))
            .FirstOrDefault();
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        var existing = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId, UserId = user.Id }))
            .Any();
        if (existing)
        {
            throw new CustomException("Participant already invited.");
        }

        var entity = new EventParticipant
        {
            EventId = eventId,
            UserId = user.Id,
            HasAccepted = null,
            IsManager = false
        };

        await Insert(entity, currentUser);
        return entity;
    }

    public async Task SetInvitationStatus(Guid eventId, Guid userId, bool hasAccepted, User currentUser)
    {
        if (currentUser.Id != userId)
        {
            throw new CustomException("You do not have permission to respond to this invitation.");
        }

        var participant = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId, UserId = userId }))
            .SingleOrDefault();

        if (participant == null)
        {
            throw new NotFoundException();
        }

        participant.HasAccepted = hasAccepted;
        await Update(participant, currentUser);
    }
}
