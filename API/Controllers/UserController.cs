using API.Data.Consts.ENConsts;
using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class UserController(IUserService userService, IMapper mapper, ICurrentUserService currentUserService)
        : GenericController<User, UserRequestModel, UserResponseModel, BaseSearchModel<User>>(userService, mapper,
            currentUserService)
    {
        [HttpGet("email/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { error = GenericConsts.Errors.UnableGetEntity });
            }

            var getEntity = await userService.GetUserByEmail(email);

            if (getEntity == null)
            {
                return NotFound(new { error = DAL.Data.Consts.ENConsts.GenericConsts.Exceptions.EntityDoesNotExist });
            }

            return Ok(getEntity);
        }
    }
}