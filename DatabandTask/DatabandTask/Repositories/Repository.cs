using DatabandTask.Common.Shared;
using DatabandTask.Data;
using DatabandTask.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Formats.Asn1;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DatabandTask.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<PagedResult<T>> GetAllAsync(QueryParameters<T> parameters)
        {
            IQueryable<T> query = _dbSet;

            if (parameters.Filter != null)
            {
                query = query.Where(parameters.Filter);
            }
            if (parameters.Includes != null)
            {
                foreach (var include in parameters.Includes)
                {
                    query = query.Include(include);
                }
            }

            var totalCount = await query.CountAsync();


            var items = await query
                  .Skip((parameters.Page - 1) * parameters.PageSize)
                  .Take(parameters.PageSize)
                  .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
