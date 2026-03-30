using System.Security.Claims;
using API.Models.RequestModels;
using DAL.Models;

namespace API.Services
{
    public interface ICurrentUserService
    {
        User CurrentUser { get; }
        Guid UserId { get; }     
        Task AuthenticateUser(ClaimsPrincipal claimsPrincipal);
    }
}