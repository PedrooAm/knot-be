
using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IParticipantService : IEntitiesService<EventParticipant, ParticipantSearchModel>
{
    Task<EventParticipant> InviteByEmail(Guid eventId, string email, User currentUser);
    Task SetInvitationStatus(Guid eventId, Guid userId, bool hasAccepted, User currentUser);
}
