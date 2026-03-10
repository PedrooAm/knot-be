using System.Security.Claims;
using API.Models.RequestModels;
using BLL.Interfaces;

namespace API.Services
{
    public class CurrentUserService(IUserService userService) : ICurrentUserService
    {
        public UserRequestModel? CurrentUser { get; private set; }

        public async Task AuthenticateUser(ClaimsPrincipal? claimsPrincipal)
        {
            if (claimsPrincipal is { Identity.IsAuthenticated: true })
            {
                CurrentUser = await SetCurrentUser(claimsPrincipal);
            }
        }

        private async Task<UserRequestModel> SetCurrentUser(ClaimsPrincipal claimsPrincipal)
        {
            var emailClaim = claimsPrincipal.FindFirst(ClaimTypes.Email);

            if (emailClaim != null)
            {
                var userEmail = emailClaim.Value;

                var user = await userService.GetUserByEmail(userEmail) ??
                           throw new InvalidOperationException("Unable to load user.");

                var authUser = new UserRequestModel
                {
                    Id = user.Id,
                    Name = user.Name,
                    Color = user.Color,
                    IsAdmin = user.IsAdmin,
                };

                return authUser;
            }

            throw new InvalidOperationException("Email claim not found.");
        }
    }
}
