using DAL.Models;

namespace DAL.Repositories.Interfaces
{
    public interface IItemRepository : IRepository<Item>
    { 
        Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId); 
    }
}