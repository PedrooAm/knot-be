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
    public class GenericController<TEntity, TRequestModel, TResponseModel, TFilter>(
        IEntitiesService<TEntity, TFilter> genericBusiness,
        IMapper mapper,
        ICurrentUserService currentUserService)
    : GenericControllerBase<TEntity, TRequestModel, TResponseModel, TFilter, IEntitiesService<TEntity, TFilter>>(genericBusiness, mapper, currentUserService)
    where TEntity : BaseEntity
    where TRequestModel : class
    where TResponseModel : class
    where TFilter : BaseSearchModel<TEntity>;

}