using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class ItemService : EntitiesService<Item, ItemSearchModel>, IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IRepository<EventParticipant> _eventParticipantRepository;

    public ItemService(
        IItemRepository itemRepository,
        IEventRepository eventRepository,
        IRepository<EventParticipant> eventParticipantRepository)
        : base(itemRepository)
    {
        _itemRepository = itemRepository;
        _eventRepository = eventRepository;
        _eventParticipantRepository = eventParticipantRepository;
    }

    public async Task<List<Item>> CreateMultipleAsync(IEnumerable<Item> items, Guid loggedUserId)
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

    public override async Task Insert(Item entity, User? currentUser = null, CancellationTokenSource? token = null)
    {
        if (currentUser == null)
            throw new ArgumentNullException(nameof(currentUser));

        entity.CreatorUserId = currentUser.Id;
        entity.HasAccepted = entity.AssignedUserId == currentUser.Id;

        await base.Insert(entity, currentUser, token);
    }

    public override async Task Update(Item entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null)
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

    public async Task<IEnumerable<Item>> GetByEventIdAsync(Guid eventId)
    {
        return await _itemRepository.GetByEventIdAsync(eventId);
    }

    public async Task SetStatusAsync(Guid itemId, bool accepted, Guid loggedUserId)
    {
        var item = await Get(itemId)
            ?? throw new KeyNotFoundException("Item not found");

        if (item.AssignedUserId != loggedUserId)
            throw new CustomException("Not allowed");

        item.HasAccepted = accepted;

        if (!accepted)
        {
            item.AssignedUserId = null;
        }

        await base.Update(item);
    }

    public async Task Delete(Guid eventId, Guid[] itemIds, string? token, User currentUser)
    {
        if (currentUser == null)
            throw new ArgumentNullException(nameof(currentUser));

        if (itemIds == null || itemIds.Length == 0)
            throw new ArgumentException("At least one itemId must be provided.", nameof(itemIds));

        var existingEvent = await _eventRepository.Get(eventId)
            ?? throw new KeyNotFoundException("Event not found");

        var isManager = await _eventParticipantRepository.AnyWhere(x =>
            x.EventId == eventId &&
            x.UserId == currentUser.Id &&
            x.IsManager);

        if (!currentUser.IsAdmin &&
            existingEvent.CreatorUserId != currentUser.Id &&
            !isManager)
        {
            throw new CustomException("You do not have permission to delete items.");
        }

        await _itemRepository.DeleteMultipleLeafType(x =>
            itemIds.Contains(x.Id) && x.EventId == eventId);
    }
}