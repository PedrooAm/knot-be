using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ParticipantService(
    IRepository<EventParticipant> repository,
    IEventRepository eventRepository)
    : EntitiesService<EventParticipant, ParticipantSearchModel>(repository), IParticipantService
{
    public async Task<IReadOnlyList<EventParticipant>> InviteParticipants(Guid eventId,
        IReadOnlyList<(Guid UserId, bool IsManager)> participants,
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

        var isCurrentUserManager = (await GetAll())
            .Any(p => p.EventId == eventId && p.UserId == currentUser.Id && p.IsManager);

        if (!currentUser.IsAdmin && ev.CreatorUserId != currentUser.Id && !isCurrentUserManager)
        {
            throw new CustomException("You do not have permission to invite participants.");
        }

        var existingParticipants = await GetBySearchModel(new ParticipantSearchModel { EventId = eventId });
        var existingUserIds = new HashSet<Guid>(existingParticipants.Select(p => p.UserId));
        var results = new List<EventParticipant>(participants.Count);
        var newUserIds = new HashSet<Guid>();
        foreach (var participant in participants)
        {
            if (participant.UserId == Guid.Empty)
            {
                throw new CustomException("User is required.");
            }

            if (existingUserIds.Contains(participant.UserId) || !newUserIds.Add(participant.UserId))
            {
                continue;
            }

            var entity = new EventParticipant
            {
                EventId = eventId,
                UserId = participant.UserId,
                HasAccepted = null,
                IsManager = participant.IsManager
            };

            results.Add(entity);
        }

        if (results.Count > 0)
        {
            await Repository.InsertMultiple(results);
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

    public async Task<IReadOnlyList<EventParticipant>> GetParticipantsForEvent(Guid eventId, User currentUser)
    {
        var canSeePending = currentUser.IsAdmin;
        if (!canSeePending)
        {
            var isManager = (await Repository.GetBySearchModel(
                new ParticipantSearchModel { EventId = eventId, UserId = currentUser.Id, IsManager = true }))
                .Any();
            canSeePending = isManager;
        }

        var filter = new ParticipantSearchModel { EventId = eventId };
        if (!canSeePending)
        {
            filter.HasAccepted = true;
        }

        var participants = await GetBySearchModel(filter);
        return participants.ToList();
    }
}
