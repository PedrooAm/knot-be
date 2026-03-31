using BLL.Implementations;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Moq;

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
    public async Task CreateAsync_WhenAssignedToSelf_ShouldSetHasAcceptedToTrue()
    {
        // Arrange
        var loggedUserId = Guid.NewGuid();
        var item = new Item 
        { 
            Name = "beer", 
            AssignedUserId = loggedUserId 
        };

        // Act
        var result = await _itemService.CreateAsync(new []{item}, loggedUserId);

        // Assert
        Assert.True(result.First().HasAccepted);
        _itemRepoMock.Verify(x => x.Insert(It.IsAny<Item>(), null), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenAssignedToOther_ShouldSetHasAcceptedToFalse()
    {
        // Arrange
        var loggedUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var item = new Item 
        { 
            Name = "bread", 
            AssignedUserId = otherUserId 
        };

        // Act
        var result = await _itemService.CreateAsync(new[] { item }, loggedUserId);
        // Assert
        Assert.False(result.First().HasAccepted);
    }

    [Fact]
    public async Task AcceptAsync_WhenUserIsNotAssigned_ShouldThrowException()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var loggedUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid(); 

        var itemInDb = new Item
        {
            Id = itemId,
            AssignedUserId = assignedUserId,
            Name = null
        };

        _itemRepoMock.Setup(x => x.Get(itemId)).ReturnsAsync(itemInDb);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
            _itemService.AcceptAsync(itemId, loggedUserId));
    }
}