using System.Security.Claims;
using API.Models.ResponseModels;
using BLL.Interfaces;

namespace API.Services
{
    public class CurrentUserService(IUserService userService) : ICurrentUserService
    {
        public UserResponseModel? CurrentUser { get; private set; }

        public async Task AuthenticateUser(ClaimsPrincipal? claimsPrincipal)
        {
            if (claimsPrincipal is { Identity.IsAuthenticated: true })
            {
                CurrentUser = await SetCurrentUser(claimsPrincipal);
            }
        }
        private async Task<UserResponseModel> SetCurrentUser(ClaimsPrincipal claimsPrincipal)
        {
            var emailClaim = claimsPrincipal.FindFirst(ClaimTypes.Email);

            if (emailClaim != null)
            {
                var userEmail = emailClaim.Value;

                var user = await userService.GetUserByEmail(userEmail) ??
                        throw new InvalidOperationException("Unable to load user.");

                var authUser = new UserResponseModel
                {
                    Email = user.Email,
                    Name = user.Name,
                    IsAdmin = user.IsAdmin,
                    Initials = user.Initials,
                    Color = user.Color,
                };

                return authUser;
            }

            throw new InvalidOperationException("Email claim not found.");
        }
    }
}
