using DAL.Models;

namespace BLL.Interfaces;

public interface IItemService
{
    Task<Item> CreateAsync(Item item, Guid loggedUserId);
    
    Task<List<Item>> CreateAsync(IEnumerable<Item> items, Guid loggedUserId);
    
    Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId);
    
    Task AssignAsync(Guid itemId, Guid? userId, Guid loggedUserId);
    
    Task AcceptAsync(Guid itemId, Guid loggedUserId);
    
    Task DeclineAsync(Guid itemId, Guid loggedUserId);
    
    Task DeleteAsync(Guid itemId);
    
    Task DeleteAsync(Guid itemId, Guid loggedUserId);
    
    Task DeleteMultipleAsync(IEnumerable<Guid> itemIds);
    Task SetStatusAsync(Guid itemId, bool accepted, Guid userId);
    Task UpdateAsync(Item item, Guid userId);
}