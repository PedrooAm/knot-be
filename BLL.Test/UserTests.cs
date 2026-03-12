using BLL.Implementations;
using BLL.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Moq;
using FluentAssertions;
using DAL.Exceptions;

namespace BLL.Test;

public sealed class UserTests
{
    private readonly Mock<IRepository<User>> _userRepositoryMock;
    private readonly IUserService _userService;
    private readonly Guid _userId;
    private readonly User _user;

    public UserTests()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _userService = new UserService(_userRepositoryMock.Object);
        _userId = Guid.NewGuid();
        _user = new User
        {
            Id = _userId,
            Name = "Joe Smith",
            Email = "joesmith@gmail.com",
            Password = "Some-password",
            PasswordHash = [],
            PasswordSalt = [],
            IsAdmin = true,
            Initials = "JS",
            Color = "#000000"
        };
    }

    [Fact]
    public async Task GetUserById_ShouldReturnUser()
    {
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync(_user);

        var result = await _userService.GetUserById(_userId);

        result.Should().NotBeNull();
        result.Id.Should().Be(_user.Id);
        result.Name.Should().Be(_user.Name);
        result.Email.Should().Be(_user.Email);
        
        _userRepositoryMock.Verify(r => r.Get(_userId), Times.Once);
    }

    [Fact]
    public async Task CreateUserWithValidRequestModel_ShouldReturnUserResponseModel()
    {
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Name = "Joe Smith",
            Email = "example@gmail.com",
            Initials = string.Empty,
            Color = string.Empty,
            Password = "Test123",
            IsAdmin = true,
            PasswordHash = [],
            PasswordSalt = []
        };

        _userRepositoryMock.Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(),
            It.IsAny<CancellationTokenSource?>())).ReturnsAsync(false);

        _userRepositoryMock.Setup(r => r.Insert(It.IsAny<User>(), It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        await _userService.Insert(newUser);

        newUser.Initials.Should().Be("JS");
        newUser.Color.Should().NotBeNullOrEmpty();

        _userRepositoryMock.Verify(r =>
            r.Insert(It.Is<User>(u => u.Name == "Joe Smith" && u.Initials == "JS" && !string.IsNullOrEmpty(u.Color)),
                It.IsAny<CancellationTokenSource?>()), Times.Once());
    }

    [Fact]
    public async Task CreateUser_WithExistingEmail_ShouldThrowException()
    {
        var newUser = new User
        {
            Email = "duplicate@example.com",
            Name = "Joe Smith",
            Password = null!,
            PasswordHash = [],
            PasswordSalt = [],
            Initials = null!,
            Color = null!
        };

        _userRepositoryMock
            .Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(true);

        var act = async () => await _userService.Insert(newUser);

        await act.Should().ThrowAsync<EmailExistsException>();
    }

    [Fact]
    public async Task UpdateUser_WithNewColorAndInitials_ShouldUpdateSuccessfully()
    {
        var existingUser = _user;

        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync(existingUser);
        _userRepositoryMock.Setup(r => r.Update(existingUser, true, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        var toUpdate = new User
        {
            Id = _user.Id,
            Name = "New Name",
            Email = _user.Email,
            Initials = "NN",
            Color = "#FFFFFF",
            Password = string.Empty,
            PasswordHash = [],
            PasswordSalt = []
        };

        await _userService.Update(toUpdate);

        existingUser.Name.Should().Be("New Name");
        existingUser.Color.Should().Be("#FFFFFF");
        existingUser.Initials.Should().Be("NN");

        _userRepositoryMock.Verify(r => r.Update(existingUser, true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateUser_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync((User)null!);

        var act = async () => await _userService.Update(_user);

        await act.Should().ThrowAsync<DAL.Exceptions.NotFoundException>();
    }

    [Fact]
    public async Task DeleteUser_WhenUserExists_ShouldDeleteSuccessfully()
    {
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync(_user);

        _userRepositoryMock.Setup(r => r.Delete(_user, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);
        ;

        await _userService.Delete(_user);

        _userRepositoryMock.Verify(r => r.Delete(It.Is<User>(u => u.Id == _user.Id)), Times.Once);
    }
}