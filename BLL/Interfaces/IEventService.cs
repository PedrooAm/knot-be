using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IEventService : IEntitiesService<Event, EventSearchModel>
{
    Task<IEnumerable<Event>> GetByCreatorUserId(Guid userId);
    Task<IEnumerable<Event>> GetByParticipantUserId(Guid userId);
}
