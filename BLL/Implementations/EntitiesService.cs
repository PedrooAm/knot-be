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

        public async Task Delete(T entity, CancellationTokenSource? token = null)
        {
            await Repository.Delete(entity, token);
        }

        public async Task DeleteById(Guid id, CancellationTokenSource? token = null)
        {
            await Repository.DeleteById(id, token);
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

        public virtual async Task Insert(T entity, CancellationTokenSource? token = null)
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

        public async Task Update(T entity, bool saveChanges = true, CancellationTokenSource? token = null)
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
    }
}
