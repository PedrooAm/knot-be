using API.Data.Consts.ENConsts;
using API.Models.RequestModels;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class UserController(IUserService userService, IMapper mapper, ICurrentUserService currentUserService)
    : GenericController<User, UserRequestModel, UserResponseModel, UserSearchModel>(userService, mapper,
        currentUserService)
{
    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserResponseModel>> GetUserByEmail(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new { error = GenericConsts.Errors.UnableGetEntity });
        }

        var getEntity = (await userService.GetBySearchModel(new UserSearchModel { Email = email }))
            .FirstOrDefault();

        if (getEntity == null)
        {
            return NotFound(new { error = DAL.Data.Consts.ENConsts.GenericConsts.Exceptions.EntityDoesNotExist });
        }

        return Ok(Mapper.Map<UserResponseModel>(getEntity));
    }
    
    

    [HttpPut("{id:guid}")]
    public override async Task<ActionResult> Update(Guid id, [FromBody] UserRequestModel entity)
    {
        var currentUser = CurrentUserService.CurrentUser;

        if (currentUser?.Id != id)
        {
            return Forbid();
        }

        return await base.Update(id, entity);
    }
    
     [HttpGet("count")]
     public async Task<ActionResult<int>>Count()
     {
         var totalUsers = await userService.GetCount();
         return Ok(totalUsers);
     }

    [HttpDelete("{id:guid}")]
    public override async Task<ActionResult> DeleteById(Guid id)
    {
        var currentUser = CurrentUserService.CurrentUser;

        if (currentUser is not { IsAdmin: true })
        {
            return Forbid();
        }

        return await base.DeleteById(id);
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public override Task<ActionResult<UserResponseModel>> Insert([FromBody] UserRequestModel entity)
    {
        return Task.FromResult<ActionResult<UserResponseModel>>(NotFound());
    }
}
