using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ParticipantService(
    IRepository<EventParticipant> repository,
    IEventRepository eventRepository,
    IUserService userService)
    : EntitiesService<EventParticipant, ParticipantSearchModel>(repository), IParticipantService
{
    public async Task<IReadOnlyList<EventParticipant>> InviteByEmail(
        Guid eventId,
        List<(string Email, bool IsManager)> participants,
        User currentUser)
    {
        if (participants == null || participants.Count == 0)
        {
            throw new CustomException("Participants are required.");
        }

        var ev = await eventRepository.Get(eventId);
        if (ev == null)
        {
            throw new NotFoundException();
        }

        var isCurrentUserManager = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId, UserId = currentUser.Id, IsManager = true }))
            .Any();

        if (!currentUser.IsAdmin && ev.CreatorUserId != currentUser.Id && !isCurrentUserManager)
        {
            throw new CustomException("You do not have permission to invite participants.");
        }

        var results = new List<EventParticipant>(participants.Count);
        foreach (var participant in participants)
        {
            if (string.IsNullOrWhiteSpace(participant.Email))
            {
                throw new CustomException("Email is required.");
            }

            var user = (await userService.GetBySearchModel(new UserSearchModel { Email = participant.Email }))
                .FirstOrDefault();
            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            var existingParticipant = (await Repository.GetBySearchModel(
                new ParticipantSearchModel { EventId = eventId, UserId = user.Id }))
                .Any();
            if (existingParticipant)
            {
                throw new CustomException("Participant already invited.");
            }

            var entity = new EventParticipant
            {
                EventId = eventId,
                UserId = user.Id,
                HasAccepted = null,
                IsManager = participant.IsManager
            };

            await Insert(entity, currentUser);
            results.Add(entity);
        }

        return results;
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
