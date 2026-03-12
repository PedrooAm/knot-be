using BLL.Implementations;
using BLL.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Moq;
using FluentAssertions;
using AutoMapper;
using API.Models.Mapper;
using Microsoft.Extensions.Logging;
using DAL.Exceptions;

namespace BLL.Test;
public sealed class UserTests
{
    private readonly Mock<IRepository<User>> _userRepositoryMock;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
        
    public UserTests()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _userService = new UserService(_userRepositoryMock.Object);
       
        ILoggerFactory logger = new LoggerFactory();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<AutoMapperProfile>(),logger);
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task UpdateUser_WithNewColorAndInitials_ShouldUpdateSuccessfully()
    {
        var userId = Guid.NewGuid();

        var existingUser = new User
        {
            Id = userId,
            Email = "user@example.com",
            Name = "Old Name",
            Password = "",
            PasswordHash = [],
            PasswordSalt = [],
            IsAdmin = false,
            Initials = "ON",
            Color = "#000000"

        };
        _userRepositoryMock.Setup(r => r.Get(userId)).ReturnsAsync(existingUser);
        _userRepositoryMock.Setup(r => r.Update(It.IsAny<User>(), true, It.IsAny<CancellationTokenSource?>())).Returns(Task.CompletedTask);
        
        var toUpdate = new User
        {
            Id = userId,
            Email = existingUser.Email,
            Name = "New Name",
            Password = existingUser.Password,
            PasswordHash = existingUser.PasswordHash,
            PasswordSalt = existingUser.PasswordSalt,
            IsAdmin = existingUser.IsAdmin,
            Initials = "NN",
            Color = "#FFFFFF"
        };
       
        await _userService.Update(toUpdate);
      
        existingUser.Name.Should().Be("New Name");
        existingUser.Color.Should().Be("#FFFFFF");
        existingUser.Initials.Should().Be("NN");
    }
    [Fact]
    public void CreateUserWithValidDto_ShouldReturnUserResponseModel()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Joe Smith",
            Email = "joesmith@gmail.com",
            Password = "Some-password",
            PasswordHash = [],
            PasswordSalt = [],
            IsAdmin = true,
            Initials = "JS",
            Color = "#FFFFFF"
        };

        var result = _mapper.Map<User>(user);

        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        result.Name.Should().Be(user.Name);
        result.Email.Should().Be(user.Email);
        result.Initials.Should().Be(user.Initials);
        result.Color.Should().Be(user.Color);
        result.IsAdmin.Should().Be(user.IsAdmin);
    }
    [Fact]
    public async Task UpdateUser_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        var userId = Guid.NewGuid();
        _userRepositoryMock.Setup(r => r.Get(userId)).ReturnsAsync((User)null!);
        
        var toUpdate = new User
        {
            Id = userId,
            Name = "Joe Smith",
            Email = "joesmith@gmail.com",
            Password = "Some-password",
            PasswordHash = [],
            PasswordSalt = [],
            IsAdmin = true,
            Initials = "JS",
            Color = "#FFFFFF"
        };
        
        var act = async () => await _userService.Update(toUpdate);
        
        await act.Should().ThrowAsync<DAL.Exceptions.NotFoundException>();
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
            .Setup(r => r.AnyWhere(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationTokenSource?>()))
            .ReturnsAsync(true);

        var act = async () => await _userService.Insert(newUser);
        
        await act.Should().ThrowAsync<EmailExistsException>();
    }
}
