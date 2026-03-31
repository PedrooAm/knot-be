using BLL.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ItemService :IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Item> CreateAsync(Item item, Guid loggedUserId)
    {
        
        item.CreatorUserId = loggedUserId;
        item.HasAccepted = (item.AssignedUserId == loggedUserId);

        await _repository.Insert(item);
        return item;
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

    public async Task AcceptAsync(Guid itemId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new KeyNotFoundException("Item not found");

        if (item.AssignedUserId != loggedUserId)
        {
            throw new UnauthorizedAccessException("You are not allowed to accept.");
        }

        item.HasAccepted = true;

        await _repository.Update(item);
    }

    public async Task DeclineAsync(Guid itemId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new KeyNotFoundException("Item not found");

        if (item.AssignedUserId != loggedUserId)
        {
            throw new UnauthorizedAccessException("You are not allowed to refuse.");
        }

        item.HasAccepted = false;
        item.AssignedUserId = null;

        await _repository.Update(item);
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
    public async Task UpdateAsync(Item item, Guid loggedUserId)
    {
        var existing = await _repository.Get(item.Id)
                       ?? throw new KeyNotFoundException("Item not found");

        if (existing.CreatorUserId != loggedUserId)
            throw new UnauthorizedAccessException("No permission");

        existing.Name = item.Name;
        existing.AssignedUserId = item.AssignedUserId;

        await _repository.Update(existing);
    }
    public async Task DeleteAsync(Guid itemId)
    {
        await _repository.DeleteById(itemId);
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