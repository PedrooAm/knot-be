using DAL.Filters;
using DAL.Models;

namespace BLL.Interfaces
{
    public interface IEntitiesService<T, TFilter> where T : BaseEntity where TFilter : BaseSearchModel<T>
    {
        Task<IEnumerable<T>> GetAll(CancellationTokenSource? token = null);
        Task<T?> Get(Guid id);
        Task Insert(T entity, User? currentUser = null, CancellationTokenSource? token = null);
        Task Update(T entity, User? currentUser = null, bool saveChanges = true, CancellationTokenSource? token = null);
        Task Delete(T entity, User? currentUser = null, CancellationTokenSource? token = null);
        Task DeleteById(Guid id, User? currentUser = null, CancellationTokenSource? token = null);
        Task<IEnumerable<T>> GetBySearchModel(TFilter filter, CancellationTokenSource? token = null);
    }
}
