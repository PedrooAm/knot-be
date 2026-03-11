using System.Security.Claims;
using BLL.Interfaces;
using DAL.Models;

namespace API.Services
{
    public class CurrentUserService(IUserService userService) : ICurrentUserService
    {
        public User? CurrentUser { get; private set; }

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

            var user = await userService.GetUserByEmail(userEmail) ??
                       throw new InvalidOperationException("Unable to load user.");

            var authUser = new User
            {
                Id = user.Id,
                Name = user.Name,
                Color = user.Color,
                IsAdmin = user.IsAdmin,
                Email = user.Email,
                Password = user.Password,
                PasswordHash = user.PasswordHash,
                PasswordSalt = user.PasswordSalt,
                Initials = user.Initials,
            };

            return authUser;

        }
    }
}
