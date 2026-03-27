
using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IParticipantService : IEntitiesService<EventParticipant, ParticipantSearchModel>
{
    Task<IReadOnlyList<EventParticipant>> InviteParticipants(Guid eventId,
        IReadOnlyList<(Guid UserId, bool IsManager)> participants, User currentUser);
    Task<IReadOnlyList<EventParticipant>> GetParticipantsForEvent(Guid eventId, User currentUser);
    Task SetInvitationStatus(Guid eventId, Guid userId, bool hasAccepted, User currentUser);
}
