using BLL.Implementations;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;
using FluentAssertions;
using Moq;

namespace BLL.Test;

public sealed class EventTests
{
    private readonly Mock<IEventRepository> _eventRepositoryMock;
    private readonly EventService _eventService;
    private readonly Guid _eventId;
    private readonly Event _event;
    private readonly User _currentUser;
    

    public EventTests()
    {
        _eventRepositoryMock = new Mock<IEventRepository>();
        _eventService = new EventService(_eventRepositoryMock.Object);
        _eventId = Guid.NewGuid();

        _event = new Event
        {
            Id = _eventId,
            Title = "Birthday Party",
            Description = "Premium Party",
            Location = "Faro",
            StartDate = new DateTime(2025, 03, 12, 10, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2025, 03, 12, 16, 0, 0, DateTimeKind.Utc),
            Capacity = 100,
            PricePerPerson = 50,
            IsPrivate = true,
            CanGuestsInvite = false,
            CreatorUserId = Guid.NewGuid(),
        };

        _currentUser = new User
        {
            Id = _event.CreatorUserId,
            IsAdmin = false,
            Name = "Test",
            Email = "test@email.com",
            Password = string.Empty,
            PasswordHash =[],
            PasswordSalt =[],
            Initials = "T",
            Color = "FFFFFF"
        };
        
    }

    [Fact]
    public async Task Get_ShouldReturnEvent()
    {
        // ARRANGE
        _eventRepositoryMock
            .Setup(r => r.Get(_eventId))
            .ReturnsAsync(_event);

        // ACT
        var result = await _eventService.Get(_eventId);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().Be(_event);

        _eventRepositoryMock.Verify(r => r.Get(_eventId), Times.Once);
    }

    [Fact]
    public async Task GetByCreatorUserId_ShouldReturnEvents()
    {
        // ARRANGE
        var events = new List<Event> { _event };
        var filter = new EventSearchModel
        {
            CreatorUserId = _event.CreatorUserId
        };

        _eventRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<EventSearchModel>(f => f.CreatorUserId == _event.CreatorUserId),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(events);

        // ACT
        var result = await _eventService.GetBySearchModel(filter);

        // ASSERT
        result.Should().ContainSingle(e => e.CreatorUserId == _event.CreatorUserId);

        _eventRepositoryMock.Verify(
            r => r.GetBySearchModel(
                It.Is<EventSearchModel>(f => f.CreatorUserId == _event.CreatorUserId),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByParticipantUserId_ShouldReturnEvents()
    {
        // ARRANGE
        var userId = Guid.NewGuid();
        var events = new List<Event> { _event };

        _eventRepositoryMock
            .Setup(r => r.GetByParticipantUserId(userId))
            .ReturnsAsync(events);

        // ACT
        var result = await _eventService.GetByParticipantUserId(userId);

        // ASSERT
        result.Should().HaveCount(1);

        _eventRepositoryMock.Verify(
            r => r.GetByParticipantUserId(userId),
            Times.Once);
    }

    [Theory]
    [InlineData("Casamento", "Faro", "Premium Party")]
    [InlineData("Conference", "Lisbon", "Annual meetup")]
    public async Task GetFiltered_ShouldReturnEvents(string title, string location, string description)
    {
        // ARRANGE
        var filter = new EventSearchModel
        {
            Title = title,
            Description = description,
            Location = location
        };

        _event.Title = title;
        _event.Description = description;
        _event.Location = location;

        var secondEvent = new Event
        {
            Id = Guid.NewGuid(),
            Title = "Other",
            Description = "Another event",
            Location = "Porto",
            CreatorUserId = _event.CreatorUserId
        };

        var allEvents = new List<Event> { _event, secondEvent };
        var expectedResults = allEvents
            .Where(e => e.Title == title && e.Description == description && e.Location == location)
            .ToList();

        _eventRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<EventSearchModel>(f =>
                    f.Title == title && f.Description == description && f.Location == location),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(expectedResults);

        // ACT
        var result = await _eventService.GetBySearchModel(filter);

        // ASSERT
        result.Should().BeEquivalentTo(expectedResults);

        _eventRepositoryMock.Verify(
            r => r.GetBySearchModel(
                It.Is<EventSearchModel>(f =>
                    f.Title == title && f.Description == description && f.Location == location),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task Insert_WithInvalidDates_ShouldThrowCustomException()
    {
        // ARRANGE
        _event.StartDate = new DateTime(2025, 12, 20, 10, 0, 0, DateTimeKind.Utc);
        _event.EndDate = new DateTime(2025, 12, 09, 10, 0, 0, DateTimeKind.Utc);

        // ACT
        var act = async () => await _eventService.Insert(_event, _currentUser);

        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("StartDate must be before EndDate.");
    }

    [Fact]
    public async Task Insert_WithEmptyTitle_ShouldThrowCustomException()
    {
        // ARRANGE
        _event.Title = string.Empty;

        // ACT
        var act = async () => await _eventService.Insert(_event, _currentUser);

        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("Title is required.");
    }

    [Fact]
    public async Task Update_WhenEventExists_ShouldUpdateSuccessfully()
    {
        // ARRANGE
        var existingEvent = _event;

        _eventRepositoryMock.Setup(r => r.Get(_eventId)).ReturnsAsync(existingEvent);

        _eventRepositoryMock.Setup(r => r.Update(existingEvent, true, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        var toUpdate = new Event
        {
            Id = _eventId,
            Title = "Update",
            Description = "New description",
            Location = "Faroooo",
            StartDate = existingEvent.StartDate,
            EndDate = existingEvent.EndDate,
            Capacity = 120,
            PricePerPerson = 75,
            IsPrivate = false,
            CanGuestsInvite = true,
            CreatorUserId = existingEvent.CreatorUserId,
        };

        // ACT
        await _eventService.Update(toUpdate, _currentUser);

        // ASSERT
        existingEvent.Title.Should().Be("Update");
        existingEvent.Description.Should().Be("New description");
        existingEvent.Location.Should().Be("Faroooo");
        existingEvent.Capacity.Should().Be(120);
        existingEvent.PricePerPerson.Should().Be(75);
        existingEvent.IsPrivate.Should().BeFalse();
        existingEvent.CanGuestsInvite.Should().BeTrue();

        _eventRepositoryMock.Verify(
            r => r.Update(existingEvent, true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_WhenEventDoesNotExist_ShouldThrowNotFoundException()
    {
        // ARRANGE
        _eventRepositoryMock
            .Setup(r => r.Get(It.IsAny<Guid>()))
            .ReturnsAsync((Event?)null);

        var toUpdate = new Event
        {
            Id = Guid.Empty,
            Title = "Update",
            Description = "New description",
            Location = "Faroooo",
            Capacity = 120
        };

        // ACT
        var act = async () => await _eventService.Update(toUpdate, _currentUser);

        // ASSERT
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Update_WithInvalidDates_ShouldThrowCustomException()
    {
        // ARRANGE
        _eventRepositoryMock.Setup(r => r.Get(_eventId)).ReturnsAsync(_event);

        var toUpdate = new Event
        {
            Id = _eventId,
            Title = _event.Title,
            Description = _event.Description,
            Location = _event.Location,
            StartDate = new DateTime(2025, 12, 20, 10, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2025, 12, 09, 10, 0, 0, DateTimeKind.Utc),
            Capacity = _event.Capacity,
            PricePerPerson = _event.PricePerPerson,
            IsPrivate = _event.IsPrivate,
            CanGuestsInvite = _event.CanGuestsInvite,
        };

        // ACT
        var act = async () => await _eventService.Update(toUpdate, _currentUser);

        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("StartDate must be before EndDate.");
    }

    [Fact]
    public async Task Update_WhenUserIsNotTheCreatorNorAdmin_ShouldReturnError()
    {
        // ARRANGE
        _eventRepositoryMock
            .Setup(r => r.Get(_eventId))
            .ReturnsAsync(_event);

        var otherUser = new User
        {
            Id = Guid.NewGuid(),
            IsAdmin = false,
            Name = "Other",
            Email = "other@email.com",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = "O",
            Color = "000000"
        };

        var toUpdate = new Event
        {
            Id = _eventId,
            Title = "Update",
            Description = "New description",
            Location = "Faroooo",
            StartDate = _event.StartDate,
            EndDate = _event.EndDate,
            Capacity = _event.Capacity,
            PricePerPerson = _event.PricePerPerson,
            IsPrivate = _event.IsPrivate,
            CanGuestsInvite = _event.CanGuestsInvite,
        };

        // ACT
        var act = async () => await _eventService.Update(toUpdate, otherUser);

        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("You do not have permission to update this event.");
    }

    [Fact]
    public async Task Update_WhenUserIsAdminButNotTheCreator_ShouldUpdate()
    {
        // ARRANGE
        _eventRepositoryMock
            .Setup(r => r.Get(_eventId))
            .ReturnsAsync(_event);

        _eventRepositoryMock
            .Setup(r => r.Update(_event, true, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            IsAdmin = true,
            Name = "Admin",
            Email = "admin@email.com",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = "A",
            Color = "000000"
        };

        var toUpdate = new Event
        {
            Id = _eventId,
            Title = "Update",
            Description = "New description",
            Location = "Faroooo",
            StartDate = _event.StartDate,
            EndDate = _event.EndDate,
            Capacity = _event.Capacity,
            PricePerPerson = _event.PricePerPerson,
            IsPrivate = _event.IsPrivate,
            CanGuestsInvite = _event.CanGuestsInvite,
        };

        // ACT
        await _eventService.Update(toUpdate, adminUser);

        // ASSERT
        _eventRepositoryMock.Verify(
            r => r.Update(_event, true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task Delete_WhenEventExists_ShouldDelete()
    {
        // ARRANGE
        _eventRepositoryMock
            .Setup(r => r.Delete(_event, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        // ACT
        await _eventService.Delete(_event);

        // ASSERT
        _eventRepositoryMock.Verify(
            r => r.Delete(_event, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task Delete_WhenUserIsNotTheCreatorNorAdmin_ShouldReturnError()
    {
        // ARRANGE
        var otherUser = new User
        {
            Id = Guid.NewGuid(),
            IsAdmin = false,
            Name = "Other",
            Email = "other@email.com",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = "O",
            Color = "000000"
        };

        _eventRepositoryMock
            .Setup(r => r.Get(_event.Id))
            .ReturnsAsync(_event);
 
        // ACT
        var act = async () => await _eventService.DeleteById(_event.Id, otherUser);
 
        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("You do not have permission to delete this event.");
    }

    [Fact]
    public async Task Delete_WhenUserIsAdminButNotTheCreator_ShouldDelete()
    {
        // ARRANGE
        _eventRepositoryMock
            .Setup(r => r.Get(_eventId))
            .ReturnsAsync(_event);

        _eventRepositoryMock
            .Setup(r => r.Delete(_event, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            IsAdmin = true,
            Name = "Admin",
            Email = "admin@email.com",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = "A",
            Color = "000000"
        };

        // ACT
        await _eventService.DeleteById(_eventId, adminUser);

        // ASSERT
        _eventRepositoryMock.Verify(
            r => r.Delete(_event, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }
}
