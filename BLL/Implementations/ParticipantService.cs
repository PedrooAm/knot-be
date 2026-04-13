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
        IReadOnlyList<EventParticipant> participants,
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
        
        var existingParticipants = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId })).ToList();
        
        var isCurrentUserEventManager = existingParticipants
            .Any(p => p.UserId == currentUser.Id && p.IsManager);

        if (ev.CreatorUserId != currentUser.Id && !isCurrentUserEventManager)
        {
            throw new CustomException("You do not have permission to invite participants.");
        }

        var existingUserIds = new HashSet<Guid>(existingParticipants.Select(p => p.UserId));
        var participantsToInsert = new List<EventParticipant>(participants.Count);   
        foreach (var participant in participants)
        {
            if (participant.UserId == Guid.Empty)
            {
                throw new CustomException("User is required.");
            }

            if (!existingUserIds.Add(participant.UserId))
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

            participantsToInsert.Add(entity);
        }

        if (participantsToInsert.Count > 0)
        {
            await Repository.InsertMultiple(participantsToInsert);
        }

        return participantsToInsert;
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
        var ev = await eventRepository.Get(eventId);
        if (ev == null)
        {
            throw new NotFoundException();
        }

        var canSeePending = currentUser.IsAdmin || ev.CreatorUserId == currentUser.Id;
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

    public async Task RemoveParticipant(Guid eventId, Guid userId, User currentUser)
    {
        var participant = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId, UserId = userId }))
            .SingleOrDefault();

        if (participant == null)
        {
            throw new NotFoundException();
        }

        var ev = await eventRepository.Get(eventId);
        if (ev == null)
        {
            throw new NotFoundException();
        }

        var existingParticipants = (await Repository.GetBySearchModel(
            new ParticipantSearchModel { EventId = eventId })).ToList();

        var isCurrentUserEventManager = existingParticipants
            .Any(p => p.UserId == currentUser.Id && p.IsManager);

        if (ev.CreatorUserId != currentUser.Id && !isCurrentUserEventManager && !currentUser.IsAdmin)
        {
            throw new CustomException("You do not have permission to remove this participant.");
        }

        await DeleteById(participant.Id, currentUser);
    }
}