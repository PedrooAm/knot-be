using System.Linq.Expressions;
using DAL.Filters;
using DAL.Models;
using Microsoft.EntityFrameworkCore.Query;

namespace DAL.Repositories.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAll(CancellationTokenSource? token = null);
        Task<T?> Get(Guid id);
        Task<T?> GetSingleWhere(Expression<Func<T, bool>> filter, CancellationTokenSource? token = null);
        Task<TSelector?> GetSingleWhere<TSelector>(Expression<Func<T, bool>> filter,
            Expression<Func<T, TSelector>> selector);
        Task<List<T>> GetWhere(Expression<Func<T, bool>> filter, CancellationTokenSource? token = null);
        Task<List<TSelector>> GetWhere<TSelector>(Expression<Func<T, bool>> filter,
            Expression<Func<T, TSelector>> selector, CancellationTokenSource? token = null);
        Task<bool> AnyWhere(Expression<Func<T, bool>> filter, CancellationTokenSource? token = null);
        Task<IEnumerable<T>> GetBySearchModel<TFilter>(TFilter filter, CancellationTokenSource? token = null) where TFilter : BaseSearchModel<T>;
        Task Insert(T entity, CancellationTokenSource? token = null);
        Task InsertMultiple(IEnumerable<T> entitiesToAdd, bool saveChanges = true, CancellationTokenSource? token = null);
        Task Update(T entity, bool saveChanges = true, CancellationTokenSource? token = null);
        Task Delete(T? entity, CancellationTokenSource? token = null);
        Task DeleteById(Guid id, CancellationTokenSource? token = null);
        /*Task<int> UpdateMultipleLeafType(Expression<Func<T, bool>> expression,
            Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyExpression,
            CancellationTokenSource? token = null);*/
        public Task<int> UpdateMultipleLeafType(
            Expression<Func<T, bool>> predicate, Action<UpdateSettersBuilder<T>> setPropertyAction,
            CancellationToken token = default);
        Task<int> DeleteMultipleLeafType(Expression<Func<T, bool>> expression,
            CancellationTokenSource? token = null);
        Task SaveChangesAsync(CancellationTokenSource? token = null);
        Task<int> CountAsync();
    }
}
