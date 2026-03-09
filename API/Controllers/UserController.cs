using API.Data.Consts.ENConsts;
using API.Models;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class UserController(IUserService userService, IMapper mapper, ICurrentUserService currentUserService)
    : GenericController<User, ExistingUser, UserResponseModel, UserSearchModel>(userService, mapper,
        currentUserService)
{
    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserResponseModel>> GetUserByEmail(string email)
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

        return Ok(Mapper.Map<UserResponseModel>(getEntity));
    }

    [HttpPut("{id:guid}")]
    public override async Task<ActionResult> Update(Guid id, [FromBody] ExistingUser entity)
    {
        var currentUser = CurrentUserService.CurrentUser;

        if (currentUser == null)
        {
            return Forbid();
        }

        var userEntity = await userService.GetUserByEmail(currentUser.Email);

        if (userEntity?.Id != id)
        {
            return Forbid();
        }

        return await base.Update(id, entity);
    }

    [HttpDelete("{id:guid}")]
    public override async Task<ActionResult> DeleteById(Guid id)
    {
        var currentUser = CurrentUserService.CurrentUser;

        if (currentUser == null || !currentUser.IsAdmin)
        {
            return Forbid();
        }

        return await base.DeleteById(id);
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public override Task<ActionResult<UserResponseModel>> Insert([FromBody] ExistingUser entity)
    {
        return Task.FromResult<ActionResult<UserResponseModel>>(NotFound());
    }
}