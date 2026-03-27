
using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IParticipantService : IEntitiesService<EventParticipant, ParticipantSearchModel>
{
    Task<IReadOnlyList<EventParticipant>> InviteByEmail(Guid eventId,
        List<(string Email, bool IsManager)> participants, User currentUser);
    Task SetInvitationStatus(Guid eventId, Guid userId, bool hasAccepted, User currentUser);
}
