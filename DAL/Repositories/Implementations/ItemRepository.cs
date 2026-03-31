using DAL.Models;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DAL.Repositories.Implementations;

public class ItemRepository : Repository<Item>, IItemRepository
{
    public ItemRepository(DbContext dbContext, ILogger<ItemRepository> logger) 
        : base(dbContext, logger)
    {
    } 
    public override async Task<Item?> Get(Guid id)
    { 
        return await DbContext.Set<Item>()
            .Include(i => i.AssignedUser)
            .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted);
    }

    public async Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId)
    {
        return await DbContext.Set<Item>()
            .Where(i => i.EventId == eventId && !i.IsDeleted)
            .Include(i => i.AssignedUser)
            .ToListAsync();
    }
}