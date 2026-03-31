using System.Security.Claims;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;

namespace API.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IUserService _userService;

        public CurrentUserService(IUserService userService)
        {
            _userService = userService;
        }
        public User? CurrentUser { get; private set; }
        public Guid UserId => CurrentUser?.Id ?? Guid.Empty; 

        public async Task AuthenticateUser(ClaimsPrincipal? claimsPrincipal)
        {
            if (claimsPrincipal is { Identity.IsAuthenticated: true })
            {
                CurrentUser = await SetCurrentUser(claimsPrincipal);
            }
        }
        private async Task<User> SetCurrentUser(ClaimsPrincipal claimsPrincipal)
        {
            var emailClaim = claimsPrincipal.FindFirst(ClaimTypes.Email);

            if (emailClaim == null) throw new InvalidOperationException("Email claim not found.");
            var userEmail = emailClaim.Value;

            var user = (await _userService.GetBySearchModel(new UserSearchModel { Email = userEmail }))
                .FirstOrDefault() ?? throw new InvalidOperationException("Unable to load user.");

            return new User
            {
                Id = user.Id,
                Name = user.Name,
                Color = user.Color,
                IsAdmin = user.IsAdmin,
                Email = user.Email,
                Initials = user.Initials,
                Password = string.Empty,
                PasswordHash = Array.Empty<byte>(),
                PasswordSalt = Array.Empty<byte>(),
            };
        }
    }
}