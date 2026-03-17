using DAL.Models;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DAL.Repositories.Implementations
{
    public class EventRepository(DbContext dbContext, ILogger<Repository<Event>> logger)
        : Repository<Event>(dbContext, logger), IEventRepository
    {
        public async Task<IEnumerable<Event>> GetByCreatorUserId(Guid userId)
        {
            return await DbContext.Set<Event>()
                .Where(e => !e.IsDeleted && e.CreatorUserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Event>> GetByParticipantUserId(Guid userId)
        {
            return await DbContext.Set<Event>()
                .Where(e => !e.IsDeleted && e.Participants.Any(p => p.UserId == userId))
                .ToListAsync();
        }
    }
}
