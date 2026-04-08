using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IItemService : IEntitiesService<Item, ItemSearchModel>
{
    Task<List<Item>> CreateMultipleAsync(IEnumerable<Item> items, Guid loggedUserId);
    Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId);
    Task AssignAsync(Guid itemId, Guid? userId, Guid loggedUserId);
    Task AcceptAsync(Guid itemId, Guid loggedUserId);
    Task DeclineAsync(Guid itemId, Guid loggedUserId);
    Task SetStatusAsync(Guid itemId, bool accepted, Guid loggedUserId);
    Task DeleteItemsAsync(IEnumerable<Guid> itemIds, User? currentUser = null, CancellationTokenSource? token = null);
    
}