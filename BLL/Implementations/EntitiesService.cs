using BLL.Data.Consts.ENConsts;
using BLL.Interfaces;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;

namespace BLL.Implementations
{
    public class EntitiesService<T, TFilter>(IRepository<T> repository) : IEntitiesService<T, TFilter>
        where T : BaseEntity
        where TFilter : BaseSearchModel<T>
    {
        protected readonly IRepository<T> Repository = repository;

        public async Task Delete(T entity, User? currentUser = null, CancellationTokenSource? token = null)
        {
            await Repository.Delete(entity, token);
        }

        public virtual async Task DeleteById(Guid id, User? currentUser = null, CancellationTokenSource? token = null)
        {
            var entity = await Get(id);

            await Delete(entity, currentUser, token);
        }
        public virtual Task Delete(Guid eventId, IEnumerable<Guid> itemIds, User? currentUser = null,
            CancellationTokenSource? token = null)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<T?> Get(Guid id)
        {
            return await Repository.Get(id);
        }

        public virtual async Task<IEnumerable<T>> GetAll(CancellationTokenSource? token = null)
        {
            return await Repository.GetAll(token);
        }

        public virtual async Task<IEnumerable<T>> GetBySearchModel(TFilter filter, CancellationTokenSource? token = null)
        {
            return await Repository.GetBySearchModel(filter, token);
        }

        public virtual async Task Insert(T entity, User? currentUser = null, CancellationTokenSource? token = null)
        {
            if (await Validate(entity))
            {                
                try
                {
                    await Repository.Insert(entity, token);

                    await FinishInsert(entity);
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
                {
                    throw new SqlException(ex, GenericConsts.Entity);
                }
            }
        }

        public virtual async Task Update(T entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null)
        {
            if (await Validate(entity))
            {
                try
                {
                    await Repository.Update(entity, saveChanges, token);
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
                {
                    throw new SqlException(ex, GenericConsts.Entity);
                }
            }
        }

        protected virtual async Task<bool> Validate(T entity)
        {
            return true;
        }

        protected virtual async Task FinishInsert(T entity)
        {
        }

        public virtual Task Delete(Guid eventId, Guid[]? itemIds, string? name, User currentUser)
        {
            throw new NotImplementedException();
        }
    }
}
