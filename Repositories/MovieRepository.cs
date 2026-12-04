using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Repositories
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        
        public MovieRepository(ApplicationDbContext context) : base(context) { }

        
        public async Task<List<Movie>> GetByGenreAsync(Guid genreId) =>
            await _dbSet
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();

        
        public async Task<List<Movie>> GetAvailableAsync() =>
            await _dbSet
                .Include(m => m.Genre)
                .Where(m => m.IsAvailable)
                .ToListAsync();
    }
}