using API.Data.Consts.ENConsts;
using API.Models.ResponseModels;
using API.Services;
using AutoMapper;
using BLL.Interfaces;
using DAL.Filters;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GenericControllerBase<TEntity, TRequestModel, TResponseModel, TFilter, TService>(TService genericBusiness, IMapper mapper, ICurrentUserService currentUserService) : ControllerBase
        where TEntity : BaseEntity
        where TRequestModel : class
        where TResponseModel : class
        where TFilter : BaseSearchModel<TEntity>
        where TService : IEntitiesService<TEntity, TFilter>
    {
        public IEntitiesService<TEntity, TFilter> GenericBusiness { get; set; } = genericBusiness;
        public IMapper Mapper { get; set; } = mapper;
        public ICurrentUserService CurrentUserService { get; } = currentUserService;

        //GET ENTITY BY ID
        /// <summary>
        /// Gets a specific entity by id.
        /// </summary>
        /// <response code="200">Success.</response>
        /// <response code="404">Entity not found!</response>
        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TResponseModel>> Get(Guid id)
        {
            var getEntity = await GenericBusiness.Get(id);

            if (getEntity == null)
            {
                return NotFound(new { error = DAL.Data.Consts.ENConsts.GenericConsts.Exceptions.EntityDoesNotExist });
            }
            
            var response = Mapper.Map<TResponseModel>(getEntity);

            return Ok(response);
        }

        //GET ALL ENTITIES
        /// <summary>
        /// Gets all entities.
        /// </summary>
        /// <response code="200">Success.</response>
        /// <response code="404">No results found.</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entities = await GenericBusiness.GetAll();
            var response = Mapper.Map<IEnumerable<TResponseModel>>(entities);
            return Ok(response);
        }

        //GET ALL ENTITIES
        /// <summary>
        /// Gets entities filtered.
        /// </summary>
        /// <response code="200">Success.</response>
        /// <response code="404">No results found.</response>
        [HttpGet("filtered")]
        public async Task<IActionResult> GetAllFiltered([FromQuery] TFilter filter)
        {
            var entities = await GenericBusiness.GetBySearchModel(filter);
            var response = Mapper.Map<IEnumerable<TResponseModel>>(entities);
            return Ok(response);
        }

        //CREATE ENTITY
        /// <summary>
        /// Creates a entity.
        /// </summary>
        /// <response code="201">Entity created successfully.</response>
        /// <response code="400">Unable to create the entity due to validation error.</response>
        [HttpPost]
        public virtual async Task<ActionResult<TResponseModel>> Insert([FromBody] TRequestModel entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new BadResponseModel
                {
                    Errors = ModelState.Values.SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                });
            }

            var u = Mapper.Map<TEntity>(entity);

            await InsertAction(u);

            var response = Mapper.Map<TResponseModel>(u);

            return Created(GenericConsts.ApiResponses.EntityCreated, response);
        }

        //UPDATE ENTITY BY ID
        /// <summary>
        /// Updates a specific entity by id.
        /// </summary>
        /// <response code="201">Entity updated successfully.</response>
        /// <response code="400">Unable to update the entity due to validation error.</response>
        [HttpPut("{id}")]
        public virtual async Task<ActionResult> Update(Guid id, [FromBody] TRequestModel entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new BadResponseModel
                {
                    Errors = ModelState.Values.SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                });
            }

            var u = Mapper.Map<TEntity>(entity);
            
            u.Id = id;

            await GenericBusiness.Update(u, CurrentUserService.CurrentUser);

            return NoContent();
        }

        //DELETE BY ID
        /// <summary>
        /// Delete a specific entity by id.
        /// </summary>
        /// <response code="201">Entity deleted successfully.</response>
        /// <response code="400">Unable to delete the entity due to validation error.</response>
        [HttpDelete("{id}")]
        public virtual async Task<ActionResult> DeleteById(Guid id)
        {
            await GenericBusiness.DeleteById(id, CurrentUserService.CurrentUser);

            return NoContent();
        }

        protected virtual async Task InsertAction(TEntity entity)
        {
            await GenericBusiness.Insert(entity, CurrentUserService.CurrentUser);
        }
    }
}
