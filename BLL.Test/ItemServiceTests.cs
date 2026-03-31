using BLL.Implementations;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Moq;
using Xunit;

namespace BLL.Test;

public class ItemServiceTests
{
    private readonly Mock<IItemRepository> _itemRepoMock;
    private readonly ItemService _itemService;

    public ItemServiceTests()
    {
        _itemRepoMock = new Mock<IItemRepository>();
        _itemService = new ItemService(_itemRepoMock.Object);
    }

    [Fact]
    public async Task CreateMultipleAsync_WhenAssignedToSelf_ShouldSetHasAcceptedToTrue()
    {
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem(assignedUserId: loggedUserId);

        var result = await _itemService.CreateMultipleAsync(new[] { item }, loggedUserId);

        Assert.True(result.First().HasAccepted);
        Assert.Equal(loggedUserId, result.First().CreatorUserId);
        _itemRepoMock.Verify(x => x.InsertMultiple(It.IsAny<IEnumerable<Item>>()), Times.Once);
    }

    [Fact]
    public async Task CreateMultipleAsync_WhenAssignedToOther_ShouldSetHasAcceptedToFalse()
    {
        var loggedUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var item = CreateItem(assignedUserId: otherUserId);

        var result = await _itemService.CreateMultipleAsync(new[] { item }, loggedUserId);

        Assert.False(result.First().HasAccepted);
        Assert.Equal(loggedUserId, result.First().CreatorUserId);
    }

    [Fact]
    public async Task Get_WhenItemExists_ShouldReturnItem()
    {
        var itemId = Guid.NewGuid();
        var expectedItem = CreateItem(id: itemId, name: "Wine");

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(expectedItem);

        var result = await _itemService.Get(itemId);

        Assert.NotNull(result);
        Assert.Equal(itemId, result?.Id);
    }

    [Fact]
    public async Task Update_WhenItemExists_ShouldInvokeRepositoryUpdate()
    {
        var userId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var currentUser = CreateUser(userId);

        var existingItem = CreateItem(id: itemId, name: "Old");
        var updatedItem = CreateItem(id: itemId, name: "Updated Item", amount: 3, isOptional: true);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(existingItem);

        await _itemService.Update(updatedItem, currentUser);

        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.Name == "Updated Item" &&
                i.Amount == 3 &&
                i.IsOptional),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteById_WhenUserIsCreator_ShouldCallDelete()
    {
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var currentUser = CreateUser(loggedUserId);
        var item = CreateItem(id: itemId, creatorUserId: loggedUserId);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        await _itemService.DeleteById(itemId, currentUser);

        _itemRepoMock.Verify(x => x.Delete(item, It.IsAny<CancellationTokenSource?>()), Times.Once);
    }

    [Fact]
    public async Task DeleteById_WhenUserIsNotCreator_ShouldThrowUnauthorized()
    {
        var itemId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var currentUser = CreateUser(otherUserId);
        var item = CreateItem(id: itemId, creatorUserId: creatorId);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _itemService.DeleteById(itemId, currentUser));
    }

    [Fact]
    public async Task AcceptAsync_WhenUserIsNotAssigned_ShouldThrowUnauthorized()
    {
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: assignedUserId);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _itemService.AcceptAsync(itemId, loggedUserId));
    }

    [Fact]
    public async Task AcceptAsync_WhenUserIsAssigned_ShouldSetAcceptedToTrue()
    {
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: loggedUserId, hasAccepted: false);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        await _itemService.AcceptAsync(itemId, loggedUserId);

        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.HasAccepted == true),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task DeclineAsync_WhenUserIsAssigned_ShouldClearAssignment()
    {
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var item = CreateItem(id: itemId, assignedUserId: loggedUserId, hasAccepted: true);

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(item);

        await _itemService.DeclineAsync(itemId, loggedUserId);

        _itemRepoMock.Verify(x => x.Update(
            It.Is<Item>(i =>
                i.Id == itemId &&
                i.HasAccepted == false &&
                i.AssignedUserId == null),
            true,
            It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    private static Item CreateItem(
        Guid? id = null,
        string name = "Beer",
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