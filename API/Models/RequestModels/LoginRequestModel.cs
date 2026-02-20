using System.ComponentModel.DataAnnotations;
using API.Data.Consts.ENConsts;

namespace API.Models.RequestModels
{
    public class LoginRequestModel
    {
        /// <example>email@outlook.com</example>
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = GenericConsts.RequestModels.ValidEmail)]
        public required string Email { get; init; }

        /// <example>FbjYxLWIlgcQn8sX6KijffST</example>
        public required string Password { get; init; }
    }
}
