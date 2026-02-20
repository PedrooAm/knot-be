using System.Security.Claims;
using API.Models.ResponseModels;

namespace API.Services
{
    public interface ICurrentUserService
    {
        UserResponseModel? CurrentUser { get; }
        Task AuthenticateUser(ClaimsPrincipal claimsPrincipal);
    }
}
