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

        private User? _currentUser;

        public User CurrentUser =>
            _currentUser ?? throw new UnauthorizedAccessException("User not authenticated");

        public Guid UserId =>
            CurrentUser.Id;

        public async Task AuthenticateUser(ClaimsPrincipal claimsPrincipal)
        {
            if (claimsPrincipal?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("User not authenticated");

            _currentUser = await LoadUser(claimsPrincipal);
        }

        private async Task<User> LoadUser(ClaimsPrincipal claimsPrincipal)
        {
            var email = claimsPrincipal.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
                throw new InvalidOperationException("Email claim not found.");

            var user = (await _userService.GetBySearchModel(new UserSearchModel
                       {
                           Email = email
                       })).FirstOrDefault()
                       ?? throw new InvalidOperationException("User not found.");

            return new User
            {
                Id = user.Id,
                Name = user.Name,
                Color = user.Color,
                IsAdmin = user.IsAdmin,
                Email = user.Email,
                Initials = user.Initials,

                Password = string.Empty,
                PasswordHash = [],
                PasswordSalt = [],
            };
        }
    }
}