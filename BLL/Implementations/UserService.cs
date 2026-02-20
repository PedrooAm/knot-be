using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations
{
    public class UserService(IRepository<User> repository)
        : EntitiesService<User, BaseSearchModel<User>>(repository), IUserService
    {
        protected override async Task<bool> Validate(User user)
        {
            if (await Repository.AnyWhere(b => b.Email == user.Email && b.Id != user.Id))
            {
                throw new EmailExistsException();
            }

            return true;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await Repository.GetSingleWhere(b => b.Email == email);
        }
    }
}