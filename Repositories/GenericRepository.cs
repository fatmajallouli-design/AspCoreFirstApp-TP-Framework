using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly DbContext _context;   
        protected readonly DbSet<T> _dbSet;      

        public GenericRepository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();   
        }

        public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<T?> GetByIdAsync(object id) => await _dbSet.FindAsync(id);

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await _dbSet.Where(predicate).ToListAsync();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Remove(T entity) => _dbSet.Remove(entity);

        public IQueryable<T> Query() => _dbSet.AsQueryable();

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}