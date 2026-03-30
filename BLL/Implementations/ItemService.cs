using BLL.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Item> CreateAsync(Item item, Guid loggedUserId)
    {
        item.Id = Guid.NewGuid();
        item.CreatorUserId = loggedUserId;
        item.CreatedAt = DateTime.UtcNow;
        // Regra: auto-aceite se atribuído a si próprio
        item.HasAccepted = (item.AssignedUserId == loggedUserId);

        await _repository.Insert(item);
        return item;
    }

    public async Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId) 
        => await _repository.GetByEventIdAsync(eventId);

    public async Task AssignAsync(Guid itemId, Guid userId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new Exception("Item not found");
        item.AssignedUserId = userId;
        item.HasAccepted = (userId == loggedUserId);
        await _repository.Update(item);
    }

    public async Task AcceptAsync(Guid itemId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new Exception("Item not found");
        if (item.AssignedUserId != loggedUserId)
            throw new UnauthorizedAccessException("You are not allowed to accept.");

        item.HasAccepted = true;
        await _repository.Update(item);
    }

    public async Task DeclineAsync(Guid itemId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new Exception("Item not found");
        if (item.AssignedUserId != loggedUserId)
            throw new UnauthorizedAccessException("You are not allowed to refuse.");

        item.HasAccepted = false;
        item.AssignedUserId = null;
        await _repository.Update(item);
    }

    public async Task DeleteAsync(Guid itemId, Guid loggedUserId)
    {
        var item = await _repository.Get(itemId) ?? throw new Exception("Item not found");
        if (item.CreatorUserId != loggedUserId)
            throw new UnauthorizedAccessException("You don't have permission to delete.");

        await _repository.DeleteById(itemId);
    }
}