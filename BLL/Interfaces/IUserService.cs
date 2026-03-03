using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces
{
    public interface IUserService : IEntitiesService<User, BaseSearchModel<User>>
    {
        Task<User?> GetUserByEmail(string Email);
        
    }
}