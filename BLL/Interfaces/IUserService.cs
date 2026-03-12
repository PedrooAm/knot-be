using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces;

public interface IUserService : IEntitiesService<User, UserSearchModel>
{
    Task<User?> GetUserByEmail(string email);
    Task<User?> GetUserById(Guid userId);
}