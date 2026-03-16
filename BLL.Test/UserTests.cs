using BLL.Implementations;
using BLL.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Moq;
using FluentAssertions;
using DAL.Exceptions;
using DAL.Filters;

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
    public async Task Get_ShouldReturnUser()
    {
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync(_user);

        var result = await _userService.Get(_userId);

        result.Should().NotBeNull();
        result.Id.Should().Be(_user.Id);
        result.Name.Should().Be(_user.Name);
        result.Email.Should().Be(_user.Email);

        _userRepositoryMock.Verify(r => r.Get(_userId), Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnUsers()
    {
        var users = new List<User> { _user };
        _userRepositoryMock.Setup(r => r.GetAll(It.IsAny<CancellationTokenSource?>())).ReturnsAsync(users);

        var result = await _userService.GetAll();

        result.Should().ContainSingle(u => u.Id == _user.Id);
        _userRepositoryMock.Verify(r => r.GetAll(It.IsAny<CancellationTokenSource?>()), Times.Once);
    }

    [Fact]
    public async Task GetAllFiltered_ShouldReturnUsers()
    {
        var filter = new UserSearchModel
        {
            Name = _user.Name,
            Email = _user.Email,
            IsAdmin = _user.IsAdmin
        };
        var users = new List<User> { _user };
        _userRepositoryMock.Setup(r => r.GetBySearchModel(filter, It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(users);

        var result = await _userService.GetBySearchModel(filter);

        result.Should().ContainSingle(u => u.Email == _user.Email);
        _userRepositoryMock.Verify(r => r.GetBySearchModel(filter, It.IsAny<CancellationTokenSource?>()), Times.Once);
    }

    [Fact]
    public async Task CreateUserWithValidRequestModel_ShouldReturnUserResponseModel()
    {
        _user.Id = Guid.NewGuid();
        _user.Name = "Joe Smith";
        _user.Email = "example@gmail.com";
        _user.Initials = string.Empty;
        _user.Color = string.Empty;
        _user.Password = "Test123";
        _user.IsAdmin = true;
        _user.PasswordHash = [];
        _user.PasswordSalt = [];

        _userRepositoryMock.Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(),
            It.IsAny<CancellationTokenSource?>())).ReturnsAsync(false);

        _userRepositoryMock.Setup(r => r.Insert(It.IsAny<User>(), It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        await _userService.Insert(_user);

        _user.Initials.Should().Be("JS");
        _user.Color.Should().NotBeNullOrEmpty();

        _userRepositoryMock.Verify(r =>
            r.Insert(It.Is<User>(u => u.Name == "Joe Smith" && u.Initials == "JS" && !string.IsNullOrEmpty(u.Color)),
                It.IsAny<CancellationTokenSource?>()), Times.Once());
    }

    [Fact]
    public async Task CreateUser_WithExistingEmail_ShouldThrowException()
    {
        _user.Email = "duplicate@example.com";
        _user.Name = "Joe Smith";
        _user.Password = null!;
        _user.PasswordHash = [];
        _user.PasswordSalt = [];
        _user.Initials = null!;
        _user.Color = null!;


        _userRepositoryMock
            .Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(true);

        var act = async () => await _userService.Insert(_user);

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

        await _userService.Delete(_user);

        _userRepositoryMock.Verify(r => r.Delete(_user), Times.Once);
    }
}
