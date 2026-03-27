using BLL.Implementations;
using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;
using FluentAssertions;
using Moq;

namespace BLL.Test;

public sealed class ParticipantTests
{
    private readonly Mock<IParticipantRepository> _participantRepositoryMock = new();
    private readonly Mock<IEventRepository> _eventRepositoryMock = new();
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly ParticipantService _participantService;

    private readonly Guid _eventId = Guid.NewGuid();
    private readonly Event _event;
    private readonly User _creatorUser;
    private readonly User _otherUser;
    private readonly User _inviteeUser;

    public ParticipantTests()
    {
        _participantService = new ParticipantService(
            _participantRepositoryMock.Object,
            _eventRepositoryMock.Object,
            _userServiceMock.Object);

        _event = new Event
        {
            Id = _eventId,
            Title = "Party",
            Description = "Event",
            Location = "Lisbon",
            StartDate = new DateTime(2025, 05, 01, 10, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2025, 05, 01, 12, 0, 0, DateTimeKind.Utc),
            CreatorUserId = Guid.NewGuid()
        };

        _creatorUser = new User
        {
            Id = _event.CreatorUserId,
            IsAdmin = false,
            Name = "Creator",
            Email = "creator@email.com",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = "C",
            Color = "000000"
        };
        _otherUser = new User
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
        _inviteeUser = new User
        {
            Id = Guid.NewGuid(),
            IsAdmin = false,
            Name = "Invitee",
            Email = "invitee@email.com",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = "I",
            Color = "000000"
        };
    }

    [Fact]
    public async Task InviteByEmail_WhenEventDoesNotExist_ShouldThrowNotFoundException()
    {
        // ARRANGE
        _eventRepositoryMock.Setup(r => r.Get(_eventId)).ReturnsAsync((Event?)null);

        // ACT
        var act = async () => await _participantService.InviteByEmail(_eventId, [( _inviteeUser.Email, false )], _creatorUser);

        // ASSERT
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task InviteByEmail_WhenParticipantAlreadyInvited_ShouldThrowCustomException()
    {
        // ARRANGE
        _eventRepositoryMock.Setup(r => r.Get(_eventId)).ReturnsAsync(_event);

        _participantRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<ParticipantSearchModel>(f => f.EventId == _eventId && f.UserId == _creatorUser.Id && f.IsManager == true),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync([]);

        _userServiceMock
            .Setup(s => s.GetBySearchModel(It.Is<UserSearchModel>(f => f.Email == _inviteeUser.Email)))
            .ReturnsAsync([_inviteeUser]);

        _participantRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<ParticipantSearchModel>(f => f.EventId == _eventId && f.UserId == _inviteeUser.Id),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync([new EventParticipant { EventId = _eventId, UserId = _inviteeUser.Id }]);

        // ACT
        var act = async () => await _participantService.InviteByEmail(_eventId, [( _inviteeUser.Email, false )], _creatorUser);

        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("Participant already invited.");
    }

    [Fact]
    public async Task InviteByEmail_WhenAuthorized_ShouldCreateParticipant()
    {
        // ARRANGE
        _eventRepositoryMock.Setup(r => r.Get(_eventId)).ReturnsAsync(_event);

        _participantRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<ParticipantSearchModel>(f => f.EventId == _eventId && f.UserId == _creatorUser.Id && f.IsManager == true),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync([]);

        _userServiceMock
            .Setup(s => s.GetBySearchModel(It.Is<UserSearchModel>(f => f.Email == _inviteeUser.Email)))
            .ReturnsAsync([_inviteeUser]);

        _participantRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<ParticipantSearchModel>(f => f.EventId == _eventId && f.UserId == _inviteeUser.Id),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync([]);

        _participantRepositoryMock
            .Setup(r => r.Insert(It.IsAny<EventParticipant>(), It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        // ACT
        var result = await _participantService.InviteByEmail(_eventId, [( _inviteeUser.Email, false )], _creatorUser);

        // ASSERT
        var created = result.Single();
        created.EventId.Should().Be(_eventId);
        created.UserId.Should().Be(_inviteeUser.Id);
        created.HasAccepted.Should().BeNull();

        _participantRepositoryMock.Verify(r =>
            r.Insert(It.Is<EventParticipant>(p => p.EventId == _eventId && p.UserId == _inviteeUser.Id),
                It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task SetInvitationStatus_WhenNotCurrentUser_ShouldThrowCustomException()
    {
        // ARRANGE
        
        // ACT
        var act = async () => await _participantService.SetInvitationStatus(_eventId, _inviteeUser.Id, true, _otherUser);

        // ASSERT
        await act.Should().ThrowAsync<CustomException>()
            .WithMessage("You do not have permission to respond to this invitation.");
    }

    [Fact]
    public async Task SetInvitationStatus_WhenParticipantExists_ShouldUpdate()
    {
        // ARRANGE
        var participant = new EventParticipant { EventId = _eventId, UserId = _inviteeUser.Id };

        _participantRepositoryMock
            .Setup(r => r.GetBySearchModel(
                It.Is<ParticipantSearchModel>(f => f.EventId == _eventId && f.UserId == _inviteeUser.Id),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync([participant]);

        _participantRepositoryMock
            .Setup(r => r.Update(participant, true, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        // ACT
        await _participantService.SetInvitationStatus(_eventId, _inviteeUser.Id, true, _inviteeUser);

        // ASSERT
        participant.HasAccepted.Should().BeTrue();
        _participantRepositoryMock.Verify(
            r => r.Update(participant, true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

}
