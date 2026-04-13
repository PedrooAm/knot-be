using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IParticipantService : IEntitiesService<EventParticipant, ParticipantSearchModel>
{
    Task<IReadOnlyList<EventParticipant>> InviteParticipants(Guid eventId,
        IReadOnlyList<EventParticipant> participants, User currentUser);
    Task<IReadOnlyList<EventParticipant>> GetParticipantsForEvent(Guid eventId, User currentUser);
    Task SetInvitationStatus(Guid eventId, Guid userId, bool hasAccepted, User currentUser);
    Task RemoveParticipant(Guid eventId, Guid userId, User currentUser);
}