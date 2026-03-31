using BLL.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ItemService : IItemService
{
    private readonly IItemRepository _repository;
    private IItemService _itemServiceImplementation;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    

    public async Task<List<Item>> CreateAsync(IEnumerable<Item> items, Guid loggedUserId)
    {
        var itemList = items.ToList();

        foreach (var item in itemList)
        {
            item.CreatorUserId = loggedUserId;
            item.HasAccepted = (item.AssignedUserId == loggedUserId);
        }

        await _repository.InsertMultiple(itemList);
        return itemList;
    }

    public async Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId)
    {
        return await _repository.GetByEventIdAsync(eventId);
    }

    public async Task AssignAsync(Guid itemId, Guid? userId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new KeyNotFoundException("Item not found");

        item.AssignedUserId = userId;
        item.HasAccepted =userId == loggedUserId;

        await _repository.Update(item);
    }

    public Task AcceptAsync(Guid itemId, Guid loggedUserId)
    {
        throw new NotImplementedException();
    }

    public Task DeclineAsync(Guid itemId, Guid loggedUserId)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Guid itemId)
    {
        throw new NotImplementedException();
    }

    public async Task SetStatusAsync(Guid itemId, bool accepted, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId)
                   ?? throw new KeyNotFoundException("Item not found");

        if (item.AssignedUserId != loggedUserId)
            throw new UnauthorizedAccessException("Not allowed");

        if (accepted)
        {
            item.HasAccepted = true;
        }
        else
        {
            item.HasAccepted = false;
            item.AssignedUserId = null;
        }

        await _repository.Update(item);
    }

    public Task UpdateAsync(Item item, Guid userId)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(Guid itemId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new KeyNotFoundException("Item not found");

        if (item.CreatorUserId != loggedUserId)
        {
            throw new UnauthorizedAccessException("You don't have permission to delete.");
        }

        await _repository.DeleteById(itemId);
    }

    public async Task DeleteMultipleAsync(IEnumerable<Guid> itemIds)
    {
        await _repository.DeleteMultipleLeafType(itemIds.ToList());
    }

    
}