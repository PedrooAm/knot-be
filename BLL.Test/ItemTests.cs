using BLL.Implementations; using DAL.Models; 
using DAL.Repositories.Interfaces;
using Moq;
using Xunit;
using ItemService = BLL.Implementations.ItemService;

namespace BLL.Test;

public class ItemTests
{
    private readonly Mock<IItemRepository> _itemRepoMock;
    private readonly ItemService _itemService;

    public ItemTests()
    {
        _itemRepoMock = new Mock<IItemRepository>();
        _itemService = new ItemService(_itemRepoMock.Object);
    }
    [Fact]
    public async Task GetByEventIdAsync_ShouldReturnItems()
    {
        // ARRANGE
        var eventId = Guid.NewGuid();
        var items = new List<DAL.Models.ItemService>
        {
            CreateItem(eventId: eventId),
            CreateItem(eventId: eventId)
        };

        _itemRepoMock.Setup(x => x.GetByEventIdAsync(eventId))
            .ReturnsAsync(items);

        // ACT
        var result = await _itemService.GetByEventIdAsync(eventId);

        // ASSERT
        Assert.Equal(2, result.Count());
    }
    [Fact]
    public async Task CreateMultipleAsync_ShouldSetCreatorUserId_AndInsertItems()
    {
        // ARRANGE
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem();

        // ACT
        var result = await _itemService.CreateMultipleAsync(new[] { item }, loggedUserId);

        // ASSERT
        Assert.Single(result);
        Assert.Equal(loggedUserId, result.First().CreatorUserId);

        _itemRepoMock.Verify(x =>
            x.InsertMultiple(It.IsAny<IEnumerable<DAL.Models.ItemService>>(), true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateMultipleAsync_WhenAssignedToLoggedUser_ShouldSetHasAcceptedTrue()
    {
        // ARRANGE
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem(assignedUserId: loggedUserId);

        // ACT
        var result = await _itemService.CreateMultipleAsync(new[] { item }, loggedUserId);

        // ASSERT
        Assert.True(result.First().HasAccepted);
    }
    [Fact]
    public async Task Update_WhenItemExists_ShouldUpdateFields()
    {
        // ARRANGE
        var itemId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid());

        var existingItem = CreateItem(id: itemId, name: "Old", amount: 1, isOptional: false);
        var updatedItem = CreateItem(id: itemId, name: "New", amount: 3, isOptional: true);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(existingItem);

        // ACT
        await _itemService.Update(updatedItem, currentUser);

        // ASSERT
        _itemRepoMock.Verify(x => x.Update(
            It.Is<DAL.Models.ItemService>(i =>
                i.Id == itemId &&
                i.Name == "New" &&
                i.Amount == 3 &&
                i.IsOptional),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task AssignAsync_ShouldSetAssignedUser_AndHasAccepted()
    {
        // ARRANGE
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem(id: itemId);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        // ACT
        await _itemService.AssignAsync(itemId, loggedUserId, loggedUserId);

        // ASSERT
        _itemRepoMock.Verify(x => x.Update(
            It.Is<DAL.Models.ItemService>(i =>
                i.Id == itemId &&
                i.AssignedUserId == loggedUserId &&
                i.HasAccepted == true),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task AcceptAsync_WhenUserIsAssigned_ShouldSetHasAcceptedTrue()
    {
        // ARRANGE
        var itemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: userId, hasAccepted: false);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        // ACT
        await _itemService.AcceptAsync(itemId, userId);

        // ASSERT
        _itemRepoMock.Verify(x => x.Update(
            It.Is<DAL.Models.ItemService>(i => i.Id == itemId && i.HasAccepted == true),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task DeclineAsync_WhenUserIsAssigned_ShouldClearAssignment()
    {
        // ARRANGE
        var itemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: userId, hasAccepted: true);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        // ACT
        await _itemService.DeclineAsync(itemId, userId);

        // ASSERT
        _itemRepoMock.Verify(x => x.Update(
            It.Is<DAL.Models.ItemService>(i =>
                i.Id == itemId &&
                i.HasAccepted == false &&
                i.AssignedUserId == null),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    [Fact]
    public async Task SetStatusAsync_WhenUserIsNotAssigned_ShouldThrowUnauthorized()
    {
        // ARRANGE
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: otherUserId);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        // ACT & ASSERT
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _itemService.SetStatusAsync(itemId, true, loggedUserId));
    }
    [Fact]
    public async Task DeleteItemsAsync_WhenCurrentUserIsNull_ShouldThrowArgumentNullException()
    {
        // ACT & ASSERT
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _itemService.DeleteItemsAsync(new[] { Guid.NewGuid() }, null));
    }
    [Fact]
    public async Task DeleteItemsAsync_WhenListIsEmpty_ShouldNotDeleteAnything()
    {
        // ARRANGE
        var currentUser = CreateUser(Guid.NewGuid());

        // ACT
        await _itemService.DeleteItemsAsync(Array.Empty<Guid>(), currentUser);

        // ASSERT
        _itemRepoMock.Verify(
            x => x.DeleteMultipleLeafType(It.IsAny<List<Guid>>(), It.IsAny<CancellationTokenSource?>()),
            Times.Never);
    }
    [Fact]
    public async Task DeleteItemsAsync_WhenItemDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        // ARRANGE
        var itemId = Guid.NewGuid();
        var currentUser = CreateUser(Guid.NewGuid());

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync((DAL.Models.ItemService?)null);

        // ACT & ASSERT
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _itemService.DeleteItemsAsync(new[] { itemId }, currentUser));
    }
    [Fact]
    public async Task DeleteItemsAsync_WhenUserDoesNotOwnAllItems_ShouldThrowUnauthorized()
    {
        // ARRANGE
        var currentUserId = Guid.NewGuid();
        var currentUser = CreateUser(currentUserId);

        var firstId = Guid.NewGuid();
        var secondId = Guid.NewGuid();

        _itemRepoMock.Setup(x => x.Get(firstId))
            .ReturnsAsync(CreateItem(id: firstId, creatorUserId: currentUserId));

        _itemRepoMock.Setup(x => x.Get(secondId))
            .ReturnsAsync(CreateItem(id: secondId, creatorUserId: Guid.NewGuid()));

        // ACT & ASSERT
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _itemService.DeleteItemsAsync(new[] { firstId, secondId }, currentUser));
    }
    [Fact]
    public async Task DeleteItemsAsync_WhenAllItemsBelongToUser_ShouldCallDeleteMultipleLeafType()
    {
        // ARRANGE
        var currentUserId = Guid.NewGuid();
        var currentUser = CreateUser(currentUserId);

        var firstId = Guid.NewGuid();
        var secondId = Guid.NewGuid();

        _itemRepoMock.Setup(x => x.Get(firstId))
            .ReturnsAsync(CreateItem(id: firstId, creatorUserId: currentUserId));

        _itemRepoMock.Setup(x => x.Get(secondId))
            .ReturnsAsync(CreateItem(id: secondId, creatorUserId: currentUserId));

        // ACT
        await _itemService.DeleteItemsAsync(new[] { firstId, secondId }, currentUser);

        // ASSERT
        _itemRepoMock.Verify(x =>
            x.DeleteMultipleLeafType(
                It.Is<List<Guid>>(ids =>
                    ids.Count == 2 &&
                    ids.Contains(firstId) &&
                    ids.Contains(secondId)),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
    private static DAL.Models.ItemService CreateItem(
        Guid? id = null,
        string name = "Item",
        int amount = 1,
        bool isOptional = false,
        Guid? creatorUserId = null,
        Guid? assignedUserId = null,
        bool? hasAccepted = null,
        Guid? eventId = null)
    {
        return new DAL.Models.ItemService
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
    private static User CreateUser(Guid id)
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
            Color = "blue"
        };
    }
}