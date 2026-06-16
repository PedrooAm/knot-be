using System.Linq.Expressions;
using DAL.Exceptions;
using DAL.Filters;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using SqlException = Microsoft.Data.SqlClient.SqlException;

namespace DAL.Repositories.Implementations
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly DbContext DbContext;
        protected readonly ILogger<Repository<T>> Logger;
        private readonly DbSet<T> _entities;

        public Repository(DbContext dbContext, ILogger<Repository<T>> logger)
        {
            DbContext = dbContext;
            Logger = logger;

            _entities = DbContext.Set<T>();
        }

        public async Task Delete(T? entity, CancellationTokenSource? token = null)
        {
            if (entity == null)
            {
                throw new NotFoundException();
            }

            _entities.Remove(entity);

            await SaveChangesAsync(token);
        }

        public async Task DeleteById(Guid id, CancellationTokenSource? token = null)
        {
            var entity = await Get(id);

            await Delete(entity, token);
        }

        public virtual async Task<T?> Get(Guid id)
        {
            return await _entities.FindAsync(id);
        }

        public async Task<T?> GetSingleWhere(Expression<Func<T, bool>> filter, CancellationTokenSource? token = null)
        {
            var result = await _entities.SingleOrDefaultAsync(filter);

            return result;
        }

        public async Task<TSelector?> GetSingleWhere<TSelector>(Expression<Func<T, bool>> filter,
            Expression<Func<T, TSelector>> selector)
        {
            var result = await _entities.Where(filter).Select(selector).SingleOrDefaultAsync();

            return result;
        }

        public async Task<IEnumerable<T>> GetAll(CancellationTokenSource? token = null)
        {
            return await _entities.Where(x => !x.IsDeleted).ToListAsync();
        }

        public async Task<List<T>> GetWhere(Expression<Func<T, bool>> filter, CancellationTokenSource? token = null)
        {
            if (filter == null)
            {
                throw new ArgumentNullException(nameof(filter));
            }

            var s = _entities.Where(filter);

            return await ToListAsync(s, token);
        }

        public async Task<List<TSelector>> GetWhere<TSelector>(Expression<Func<T, bool>> filter,
            Expression<Func<T, TSelector>> selector, CancellationTokenSource? token = null)
        {
            if (filter == null)
            {
                throw new ArgumentNullException(nameof(filter));
            }

            var s = _entities.Where(filter).Select(selector);

            return await ToListAsync(s, token);
        }

        public async Task<bool> AnyWhere(Expression<Func<T, bool>> filter, CancellationTokenSource? token = null)
        {
            if (filter == null)
            {
                throw new ArgumentNullException(nameof(filter));
            }

            if (token != null)
            {
                return await _entities.AnyAsync(filter, token.Token);
            }
            else
            {
                return await _entities.AnyAsync(filter);
            }
        }

        public async Task<IEnumerable<T>> GetBySearchModel<TFilter>(TFilter filter, CancellationTokenSource? token = null) where TFilter : BaseSearchModel<T>
        {
            if (filter == null)
            {
                throw new ArgumentNullException(nameof(filter));
            }

            Expression<Func<T, bool>> expressions = filter.BuildExpression();

            var s = _entities.Where(expressions)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize);

            return await ToListAsync(s, token);
        }

        public async Task Insert(T entity, CancellationTokenSource? token = null)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity");
            }

            _entities.Add(entity);

            await SaveChangesAsync(token);
        }

        public async Task InsertMultiple(IEnumerable<T> entitiesToAdd, bool saveChanges = true, CancellationTokenSource? token = null)
        {
            if(entitiesToAdd == null)
            {
                throw new ArgumentNullException(nameof(entitiesToAdd));
            }

            _entities.AddRange(entitiesToAdd);

            if (saveChanges)
            {
                await SaveChangesAsync(token);
            }
        }

        public async Task Update(T entity, bool saveChanges = true, CancellationTokenSource? token = null)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity");
            }

            _entities.Update(entity);

            if(saveChanges)
            {
                await SaveChangesAsync(token);
            }
        }

        /*public async Task<int> UpdateMultipleLeafType(Expression<Func<T, bool>> expression,
            Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyExpression,
            CancellationTokenSource? token = null)
        {
            return await _entities.Where(expression).ExecuteUpdateAsync(setPropertyExpression);
        }*/

        public async Task<int> UpdateMultipleLeafType(
            Expression<Func<T, bool>> predicate, Action<UpdateSettersBuilder<T>> setPropertyAction, 
            CancellationToken token = default)
        {
            // ExecuteUpdateAsync now accepts the Action directly
            return await _entities
                .Where(predicate)
                .ExecuteUpdateAsync(setPropertyAction, token);
        }
        
        public async Task<int> DeleteMultipleLeafType(Expression<Func<T, bool>> expression,
            CancellationTokenSource? token = null)
        {
            return await _entities.Where(expression).ExecuteDeleteAsync();
        }

        private async Task<List<W>> ToListAsync<W>(IQueryable<W> query,
            CancellationTokenSource? token = null)
        {
            if (token != null)
            {
                try
                {
                    return await query.ToListAsync(token.Token);
                }
                catch (SqlException e) when (token.IsCancellationRequested)
                {
                    Logger.LogInformation(e.Message);

                    throw;
                }
            }
            else
            {
                return await query.ToListAsync();
            }
        }

        public async Task SaveChangesAsync(CancellationTokenSource? token = null)
        {
            if (token != null)
            {
                try
                {
                    await DbContext.SaveChangesAsync(token.Token);
                }
                catch (SqlException e) when (token.IsCancellationRequested)
                {
                    Logger.LogInformation(e.Message);

                    throw;
                }
            }
            else
            {
                await DbContext.SaveChangesAsync();
            }
        }

        public Task<int> CountAsync()
        {
            throw new NotImplementedException();
        }
    }
}
