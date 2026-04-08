using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ItemService : EntitiesService<DAL.Models.ItemService, ItemSearchModel>, IItemService
{
    private readonly IItemRepository _itemRepository;

    public ItemService(IItemRepository itemRepository)
        : base(itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<List<DAL.Models.ItemService>> CreateMultipleAsync(IEnumerable<DAL.Models.ItemService> items, Guid loggedUserId)
    {
        var itemList = items.ToList();

        foreach (var item in itemList)
        {
            item.CreatorUserId = loggedUserId;
            item.HasAccepted = item.AssignedUserId == loggedUserId;
        }

        await _itemRepository.InsertMultiple(itemList);
        return itemList;
    }

    public override async Task Insert(DAL.Models.ItemService entity, User? currentUser = null, CancellationTokenSource? token = null)
    {
        if (currentUser == null)
            throw new ArgumentNullException(nameof(currentUser));

        entity.CreatorUserId = currentUser.Id;
        entity.HasAccepted = entity.AssignedUserId == currentUser.Id;

        await base.Insert(entity, currentUser, token);
    }

    public override async Task Update(DAL.Models.ItemService entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null)
    {
        var existingItem = await Get(entity.Id)
            ?? throw new KeyNotFoundException("Item not found");

        existingItem.Name = entity.Name;
        existingItem.Amount = entity.Amount;
        existingItem.IsOptional = entity.IsOptional;
        existingItem.AssignedUserId = entity.AssignedUserId;
        existingItem.EventId = entity.EventId;

        await base.Update(existingItem, currentUser, saveChanges, token);
    }
    public async Task<IEnumerable<DAL.Models.ItemService>> GetByEventIdAsync(Guid eventId)
    {
        return await _itemRepository.GetByEventIdAsync(eventId);
    }

    public async Task AssignAsync(Guid itemId, Guid? userId, Guid loggedUserId)
    {
        var item = await Get(itemId)
            ?? throw new KeyNotFoundException("Item not found");

        item.AssignedUserId = userId;
        item.HasAccepted = userId == loggedUserId;

        await base.Update(item);
    }

    public Task AcceptAsync(Guid itemId, Guid loggedUserId)
        => SetStatusAsync(itemId, true, loggedUserId);

    public Task DeclineAsync(Guid itemId, Guid loggedUserId)
        => SetStatusAsync(itemId, false, loggedUserId);

    public async Task SetStatusAsync(Guid itemId, bool accepted, Guid loggedUserId)
    {
        var item = await Get(itemId)
            ?? throw new KeyNotFoundException("Item not found");

        if (item.AssignedUserId != loggedUserId)
            throw new UnauthorizedAccessException("Not allowed");

        item.HasAccepted = accepted;
if (!accepted)
            item.AssignedUserId = null;

        await base.Update(item);
    }
    public override async Task Delete(IEnumerable<Guid> itemIds, User? currentUser = null, CancellationTokenSource? token = null)
    {
        if (currentUser == null)
            throw new ArgumentNullException(nameof(currentUser));

        var idsList = itemIds.ToList();
        if (!idsList.Any())
            return;
        var items = new List<DAL.Models.ItemService>();

        foreach (var id in idsList)
        {
            var item = await Get(id) 
                       ?? throw new KeyNotFoundException($"Item with ID {id} not found.");
        
            if (item.CreatorUserId != currentUser.Id)
                throw new UnauthorizedAccessException($"You do not have permission to delete the item.: {item.Name ?? id.ToString()}");

            items.Add(item);
        }
        await _itemRepository.DeleteMultipleLeafType(idsList);
    }
}