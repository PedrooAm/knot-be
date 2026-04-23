using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IItemService : IEntitiesService<Item, ItemSearchModel>
{
    Task<List<Item>> CreateMultipleAsync(IEnumerable<Item> items, Guid loggedUserId);
    Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId);
    Task SetStatusAsync(Guid itemId, bool accepted, Guid loggedUserId);
    Task Delete(Guid eventId, Guid[] itemIds, string? token, User currentUser);
    
}