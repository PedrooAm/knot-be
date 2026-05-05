using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IEventService : IEntitiesService<Event, EventSearchModel>
{
    Task<IEnumerable<Event>> GetByParticipantUserId(Guid userId);
    Task<Event> UpdateImageUrl(Guid eventId, string imageUrl, User? currentUser);
}
