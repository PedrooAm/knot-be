using API.Data.Consts.ENConsts;
using API.Dtos;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class UserController(IUserService userService, IMapper mapper, ICurrentUserService currentUserService)
    : GenericController<User, UserCreateDto, UserResponseDto, BaseSearchModel<User>>(userService, mapper,
        currentUserService)
{
    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserResponseDto>> GetUserByEmail(string email)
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

        // Importante: Mapear a entidade para DTO
        return Ok(Mapper.Map<UserResponseDto>(getEntity));
    }

    [HttpPut("{id}")]
    // O retorno deve ser Task<ActionResult<UserResponseDto>> para coincidir com a base
    public override async Task<ActionResult> Update(Guid id, [FromBody] UserCreateDto entity)
    {
        var currentUser = CurrentUserService.CurrentUser;
        
        if (currentUser?.Id != id)
        {
            return Forbid();
        }

        // Se receberes UserUpdateDto no parâmetro, mapeia para UserCreateDto aqui.
        // Mas para evitar erros de Swagger, o mais seguro é o parâmetro ser UserCreateDto.
        return await base.Update(id, entity);
    }

    [HttpDelete("{id}")]
    public override async Task<ActionResult> DeleteById(Guid id)
    {
        var currentUser = CurrentUserService.CurrentUser;
        
        if (currentUser == null || !currentUser.IsAdmin)
        {
            return Forbid();
        }

        return await base.DeleteById(id);
    }
    
    // Desabilita o endpoint de inserção
    [NonAction]
    public override Task<ActionResult<UserResponseDto>> Insert([FromBody] UserCreateDto entity)
    {
        return base.Insert(entity);
    }
}