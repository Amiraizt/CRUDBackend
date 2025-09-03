using DatabandTask.Common.Shared;

namespace DatabandTask.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        //Task<IEnumerable<T>> GetAllAsync(QueryParameters<T> parameters);
        Task<PagedResult<T>> GetAllAsync(QueryParameters<T> parameters);
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveChangesAsync();

    }
}
