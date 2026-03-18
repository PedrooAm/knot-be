﻿using BLL.Implementations;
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
        // ARRANGE
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync(_user);

        // ACT
        var result = await _userService.Get(_userId);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(_user.Id);
        result.Name.Should().Be(_user.Name);
        result.Email.Should().Be(_user.Email);

        _userRepositoryMock.Verify(r => r.Get(_userId), Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnUsers()
    {
        // ARRANGE
        var users = new List<User> { _user };
        _userRepositoryMock.Setup(r => r.GetAll(It.IsAny<CancellationTokenSource?>())).ReturnsAsync(users);

        // ACT
        var result = await _userService.GetAll();

        // ASSERT
        result.Should().ContainSingle(u => u.Id == _user.Id);
        _userRepositoryMock.Verify(r => r.GetAll(It.IsAny<CancellationTokenSource?>()), Times.Once);
    }

    [Theory]
    [InlineData("Joe Smith", "joesmith@gmail.com", true, "joesmith@gmail.com")]
    [InlineData("Jane Doe", "jane.doe@example.com", false, "jane.doe@example.com")]
    public async Task GetAllFiltered_ShouldReturnUsers(string name, string email, bool isAdmin, string expectedEmail)
    {
        // ARRANGE
        var filter = new UserSearchModel
        {
            Name = name,
            Email = email,
            IsAdmin = isAdmin
        };
        var otherUser = new User
        {
            Id = Guid.NewGuid(),
            Name = "Jane Doe",
            Email = "jane.doe@example.com",
            Password = "Other-password",
            PasswordHash = [],
            PasswordSalt = [],
            IsAdmin = false,
            Initials = "JD",
            Color = "#FFFFFF"
        };
        var users = new List<User> { _user, otherUser };
        _userRepositoryMock.Setup(r => r.GetBySearchModel(It.IsAny<UserSearchModel>(), It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync((UserSearchModel f, CancellationTokenSource? _) =>
                users.Where(u =>
                        (string.IsNullOrWhiteSpace(f.Name) || u.Name.Contains(f.Name, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrWhiteSpace(f.Email) || u.Email.Contains(f.Email, StringComparison.OrdinalIgnoreCase)) &&
                        (!f.IsAdmin.HasValue || u.IsAdmin == f.IsAdmin.Value))
                    .ToList());

        // ACT
        var result = await _userService.GetBySearchModel(filter);

        // ASSERT
        result.Should().ContainSingle(u => u.Email == expectedEmail);
        _userRepositoryMock.Verify(r => r.GetBySearchModel(filter, It.IsAny<CancellationTokenSource?>()), Times.Once);
    }

    [Fact]
    public async Task CreateUserWithValidRequestModel_ShouldReturnUserResponseModel()
    {
        // ARRANGE
        _user.Initials = string.Empty;
        _user.Color = string.Empty;
        
        _userRepositoryMock.Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(),
            It.IsAny<CancellationTokenSource?>())).ReturnsAsync(false);

        _userRepositoryMock.Setup(r => r.Insert(_user, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        // ACT
        await _userService.Insert(_user);

        // ASSERT
        _user.Initials.Should().Be("JS");
        _user.Color.Should().NotBeNullOrEmpty();

        _userRepositoryMock.Verify(r =>
            r.Insert(_user, It.IsAny<CancellationTokenSource?>()), Times.Once());
    }

    [Fact]
    public async Task CreateUser_WithExistingEmail_ShouldThrowException()
    {
        // ARRANGE
        _userRepositoryMock
            .Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(),
                It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(true);

        // ACT
        var act = async () => await _userService.Insert(_user);

        // ASSERT
        await act.Should().ThrowAsync<EmailExistsException>();
    }

    [Fact]
    public async Task UpdateUser_WithNewColorAndInitials_ShouldUpdateSuccessfully()
    {
        // ARRANGE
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

        // ACT
        await _userService.Update(toUpdate);

        // ASSERT
        existingUser.Name.Should().Be("New Name");
        existingUser.Color.Should().Be("#FFFFFF");
        existingUser.Initials.Should().Be("NN");

        _userRepositoryMock.Verify(r => r.Update(existingUser, true, It.IsAny<CancellationTokenSource?>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateUser_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        // ARRANGE
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync((User)null!);

        // ACT
        var act = async () => await _userService.Update(_user);

        // ASSERT
        await act.Should().ThrowAsync<DAL.Exceptions.NotFoundException>();
    }

    [Fact]
    public async Task DeleteUser_WhenUserExists_ShouldDeleteSuccessfully()
    {
        // ARRANGE
        _userRepositoryMock.Setup(r => r.Get(_userId)).ReturnsAsync(_user);

        _userRepositoryMock.Setup(r => r.Delete(_user, It.IsAny<CancellationTokenSource?>()))
            .Returns(Task.CompletedTask);

        // ACT
        await _userService.Delete(_user);

        // ASSERT
        _userRepositoryMock.Verify(r => r.Delete(_user), Times.Once);
    }
}
