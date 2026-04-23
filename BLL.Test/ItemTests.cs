using System.Linq.Expressions;
using DAL.Exceptions;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Moq;
using Xunit;

using ItemService = BLL.Implementations.ItemService;

namespace BLL.Test;

public class ItemTests
{
    private readonly Mock<IItemRepository> _itemRepoMock;
    private readonly Mock<IEventRepository> _eventRepoMock;
    private readonly Mock<IRepository<EventParticipant>> _eventParticipantRepoMock;
    private readonly ItemService _itemService;

    public ItemTests()
    {
        _itemRepoMock = new Mock<IItemRepository>();
        _eventRepoMock = new Mock<IEventRepository>();
        _eventParticipantRepoMock = new Mock<IRepository<EventParticipant>>();

        _itemService = new ItemService(
            _itemRepoMock.Object,
            _eventRepoMock.Object,
            _eventParticipantRepoMock.Object);
    }
    [Fact]
    public async Task GetByEventIdAsync_ShouldReturnItems()
    {
        var eventId = Guid.NewGuid();
        var items = new List<Item>
        {
            CreateItem(eventId: eventId),
            CreateItem(eventId: eventId)
        };
        _itemRepoMock.Setup(x => x.GetByEventIdAsync(eventId))
            .ReturnsAsync(items);
        var result = await _itemService.GetByEventIdAsync(eventId);
        Assert.Equal(2, result.Count());
    }
    [Fact]
    public async Task CreateMultipleAsync_ShouldSetCreatorUserId_AndInsertItems()
    {
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem();
        var result = await _itemService.CreateMultipleAsync(new[] { item }, loggedUserId);
        Assert.Single(result);
        Assert.Equal(loggedUserId, result.First().CreatorUserId);
        _itemRepoMock.Verify(x =>
            x.InsertMultiple(It.IsAny<IEnumerable<Item>>(), true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task CreateMultipleAsync_WhenAssignedToLoggedUser_ShouldSetHasAcceptedTrue()
    {
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem(assignedUserId: loggedUserId);
        var result = await _itemService.CreateMultipleAsync(new[] { item }, loggedUserId);
        Assert.True(result.First().HasAccepted);
    }
    [Fact]
    public async Task Update_WhenItemExists_ShouldUpdateFields()
    {
        var itemId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid());
        var existingItem = CreateItem(id: itemId, name: "Old", amount: 1, isOptional: false);
        var updatedItem = CreateItem(id: itemId, name: "New", amount: 3, isOptional: true);
        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(existingItem);
        await _itemService.Update(updatedItem, currentUser);
        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.Name == "New" &&
                i.Amount == 3 &&
                i.IsOptional),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task Update_WhenAssigningUser_ShouldSetAssignedUser_AndHasAccepted()
    {
        var itemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var currentUser = CreateUser(userId);
        var existingItem = CreateItem(id: itemId);
        var updatedItem = CreateItem(id: itemId, assignedUserId: userId);
        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(existingItem);
        await _itemService.Update(updatedItem, currentUser);
        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.AssignedUserId == userId &&
                i.HasAccepted == true),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task SetStatusAsync_WhenAccepted_ShouldSetHasAcceptedTrue()
    {
        var itemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: userId, hasAccepted: false);
        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);
        await _itemService.SetStatusAsync(itemId, true, userId);
        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.HasAccepted == true &&
                i.AssignedUserId == userId),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task SetStatusAsync_WhenDeclined_ShouldClearAssignment()
    {
        var itemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: userId, hasAccepted: true);
        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);
        await _itemService.SetStatusAsync(itemId, false, userId);
        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.HasAccepted == false &&
                i.AssignedUserId == null),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task SetStatusAsync_WhenUserIsNotAssigned_ShouldThrowCustomException()
    {
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: otherUserId);
        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);
        await Assert.ThrowsAsync<CustomException>(() =>
            _itemService.SetStatusAsync(itemId, true, loggedUserId));
    }

    [Fact]
    public async Task Delete_WhenCurrentUserIsNull_ShouldThrowArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _itemService.Delete(Guid.NewGuid(), new[] { Guid.NewGuid() }, null!));
    }
    [Fact]
    public async Task Delete_WhenItemIdsAreEmpty_ShouldThrowArgumentException()
    {
        var currentUser = CreateUser(Guid.NewGuid());
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _itemService.Delete(Guid.NewGuid(), Array.Empty<Guid>(), currentUser));
    }
    [Fact]
    public async Task Delete_WhenEventDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        var eventId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid());
        _eventRepoMock.Setup(x => x.Get(eventId)).ReturnsAsync((Event?)null);
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _itemService.Delete(eventId, new[] { Guid.NewGuid() }, currentUser));
    }
    [Fact]
    public async Task Delete_WhenUserIsNotAuthorized_ShouldThrowCustomException()
    {
        var eventId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid());
        var existingEvent = CreateEvent(eventId, Guid.NewGuid());
        _eventRepoMock.Setup(x => x.Get(eventId)).ReturnsAsync(existingEvent);
        _eventParticipantRepoMock
            .Setup(x => x.AnyWhere(
                It.IsAny<Expression<Func<EventParticipant, bool>>>(),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(false);
        await Assert.ThrowsAsync<CustomException>(() =>
            _itemService.Delete(eventId, new[] { Guid.NewGuid() }, currentUser));
    }
    [Fact]
    public async Task Delete_WhenUserIsAdmin_ShouldCallRepository()
    {
        var eventId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid(), isAdmin: true);
        var existingEvent = CreateEvent(eventId, Guid.NewGuid());
        _eventRepoMock.Setup(x => x.Get(eventId)).ReturnsAsync(existingEvent);
        await _itemService.Delete(eventId, new[] { Guid.NewGuid() }, currentUser);
        _itemRepoMock.Verify(x =>
            x.DeleteMultipleLeafType(
                It.IsAny<Expression<Func<Item, bool>>>(),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task Delete_WhenUserIsEventCreator_ShouldCallRepository()
    {
        var eventId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var currentUser = CreateUser(currentUserId);
        var existingEvent = CreateEvent(eventId, currentUserId);
        _eventRepoMock.Setup(x => x.Get(eventId)).ReturnsAsync(existingEvent);
        await _itemService.Delete(eventId, new[] { Guid.NewGuid() }, currentUser);
        _itemRepoMock.Verify(x =>
            x.DeleteMultipleLeafType(
                It.IsAny<Expression<Func<Item, bool>>>(),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task Delete_WhenUserIsManager_ShouldCallRepository()
    {
        var eventId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid());
        var existingEvent = CreateEvent(eventId, Guid.NewGuid());
        _eventRepoMock.Setup(x => x.Get(eventId)).ReturnsAsync(existingEvent);
        _eventParticipantRepoMock
            .Setup(x => x.AnyWhere(
                It.IsAny<Expression<Func<EventParticipant, bool>>>(),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(true);
        await _itemService.Delete(eventId, new[] { Guid.NewGuid() }, currentUser);
        _itemRepoMock.Verify(x =>
            x.DeleteMultipleLeafType(
                It.IsAny<Expression<Func<Item, bool>>>(),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    private static Item CreateItem(
        Guid? id = null,
        string name = "Item",
        int amount = 1,
        bool isOptional = false,
        Guid? creatorUserId = null,
        Guid? assignedUserId = null,
        bool? hasAccepted = null,
        Guid? eventId = null)
    {
        return new Item
        {
            Id = id ?? Guid.NewGuid(),
            Name = name,
            Amount = amount,
            IsOptional = isOptional,
            CreatorUserId = creatorUserId ?? Guid.NewGuid(),
            AssignedUserId = assignedUserId,
            HasAccepted = hasAccepted,
            EventId = eventId ?? Guid.NewGuid(),
            Event = null!
        };
    }
    private static Event CreateEvent(Guid eventId, Guid creatorUserId)
    {
        return new Event
        {
            Id = eventId,
            Title = "Event",
            Description = "Description",
            Location = "Location",
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(1),
            CreatorUserId = creatorUserId,
            Items = new List<Item>(),
            Participants = new List<EventParticipant>()
        };
    }
    private static User CreateUser(Guid id, bool isAdmin = false)
    {
        return new User
        {
            Id = id,
            Name = "Test User",
            Email = "test@test.com",
            Password = "password",
            PasswordHash = Array.Empty<byte>(),
            PasswordSalt = Array.Empty<byte>(),
            Initials = "TU",
            Color = "blue",
            IsAdmin = isAdmin
        };
    }
}