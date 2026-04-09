using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ItemService : EntitiesService<Item, ItemSearchModel>, IItemService
{
    private readonly IItemRepository _itemRepository;

    public ItemService(IItemRepository itemRepository)
        : base(itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<List<DAL.Models.Item>> CreateMultipleAsync(IEnumerable<DAL.Models.Item> items, Guid loggedUserId)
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
    public override async Task Insert(DAL.Models.Item entity, User? currentUser = null, CancellationTokenSource? token = null)
    {
        if (currentUser == null)
            throw new ArgumentNullException(nameof(currentUser));
        entity.CreatorUserId = currentUser.Id;
        entity.HasAccepted = entity.AssignedUserId == currentUser.Id;
        await base.Insert(entity, currentUser, token);
    } 
    public override async Task Update(DAL.Models.Item entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null)
    {
var existingItem = await Get(entity.Id)
            ?? throw new KeyNotFoundException("Item not found");
        existingItem.Name = entity.Name;
        existingItem.Amount = entity.Amount;
        existingItem.IsOptional = entity.IsOptional;
        existingItem.AssignedUserId = entity.AssignedUserId;
        existingItem.HasAccepted = entity.AssignedUserId == currentUser?.Id;
        existingItem.EventId = entity.EventId; 
        await base.Update(existingItem, currentUser, saveChanges, token);
    }
    public async Task<IEnumerable<DAL.Models.Item>> GetByEventIdAsync(Guid eventId)
    {
        return await _itemRepository.GetByEventIdAsync(eventId);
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
        {
            item.AssignedUserId = null;
        }
        await base.Update(item);
    }
    public override async Task Delete(Guid eventId, Guid[]? itemIds, string? name, User currentUser)
    {
        if (currentUser == null)
            throw new ArgumentNullException(nameof(currentUser));

        var normalizedName = string.IsNullOrWhiteSpace(name) ? null : name.Trim();

        var items = await _itemRepository.GetWhere(x =>
            x.EventId == eventId &&
            (itemIds == null || itemIds.Length == 0 || itemIds.Contains(x.Id)) &&
            (normalizedName == null || x.Name == normalizedName)
        );

        var itemsList = items.ToList();

        if (!itemsList.Any())
            return;

        var idsToDelete = new List<Guid>();

        foreach (var item in itemsList)
        {
            var isCreator = item.CreatorUserId == currentUser.Id;
            var isAdmin = currentUser.IsAdmin;
            var isManager = false;

            if (!isCreator && !isAdmin && !isManager)
            {
                throw new UnauthorizedAccessException(
                    $"You do not have permission to delete the item: {item.Name}"
                );
            }

            idsToDelete.Add(item.Id);
        }

        await _itemRepository.DeleteMultipleLeafType(x => idsToDelete.Contains(x.Id));
    }
}
