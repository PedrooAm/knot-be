using DAL.Models;

namespace DAL.Repositories.Interfaces;

public interface IEventRepository : IRepository<Event>
{
    Task<IEnumerable<Event>> GetByParticipantUserId(Guid userId);
}
