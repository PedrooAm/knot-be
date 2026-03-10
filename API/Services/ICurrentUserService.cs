using System.Security.Claims;
using API.Models.RequestModels;

namespace API.Services
{
    public interface ICurrentUserService
    {
        UserRequestModel? CurrentUser { get; }
        Task AuthenticateUser(ClaimsPrincipal claimsPrincipal);
    }
}
