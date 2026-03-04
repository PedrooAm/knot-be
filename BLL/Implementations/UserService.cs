using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations;

public class UserService(IRepository<User> repository)
    : EntitiesService<User, UserSearchModel>(repository), IUserService
{
        private static readonly string[] Colors = 
        {
            "#FF6B6B", "#4ECDC4", "#45B7D1", "#FFA07A", "#98D8C8",
            "#F7DC6F", "#BB8FCE", "#85C1E2", "#F8B88B", "#A3E4D7",
            "#FFB6C1", "#87CEEB", "#DDA0DD", "#F0E68C", "#20B2AA"
        };
        protected override async Task<bool> Validate(User user)
        {
            if (await Repository.AnyWhere(b => b.Email == user.Email && b.Id != user.Id))
            {
                throw new EmailExistsException();
            }
            return true;
        }
        public override async Task Insert(User entity, CancellationTokenSource? token = null)
        {
            entity.Initials = GenerateInitials(entity.Name);
            
            entity.Color = AssignColor();
            
            await base.Insert(entity, token);
        }
        private string GenerateInitials(string name)
        {
            var parts = name.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            var initials = "";

            foreach (var part in parts)
            {
                if (!string.IsNullOrWhiteSpace(part))
                {
                    initials += part[0].ToString().ToUpper();
                    if (initials.Length >= 2)
                        break;
                }
            }
            return string.IsNullOrEmpty(initials) ? "U" : initials;
        }
        private string AssignColor()
        {
            return Colors[new Random().Next(Colors.Length)];
        }
        public async Task<User?> GetUserByEmail(string email)
        {
            return await Repository.GetSingleWhere(b => b.Email == email);
        }
        public new async Task Update(User entity, bool saveChanges = true, CancellationTokenSource? tokenSource = null)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            
            var existingUser = await Repository.Get(entity.Id);
            if (existingUser == null)
                throw new NotFoundException();
            
            if (!string.IsNullOrWhiteSpace(entity.Name) && entity.Name != existingUser.Name)
            {
                existingUser.Name = entity.Name.Trim();
                existingUser.Initials = GenerateInitials(existingUser.Name);
            }
            if (!string.IsNullOrWhiteSpace(entity.Color) && entity.Color != existingUser.Color)
            {
                existingUser.Color = entity.Color;
            }
            await base.Update(existingUser, saveChanges);
        }
        }
    
