using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Genre> _genres;

        public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
        {
            _movies = movies;
            _genres = genres;
        }

        public async Task<List<Movie>> GetByGenreNameAsync(string genreName) =>
            await _movies.Query()
                .Include(m => m.Genre)
                .Where(m => m.Genre!.Name == genreName)
                .ToListAsync();

        public async Task<List<Movie>> GetAllSortedAsync() =>
            await _movies.Query()
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToListAsync();

        public Task<List<Movie>> GetByGenreIdAsync(Guid genreId) =>
            _movies.GetByGenreAsync(genreId);

        public async Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize) =>
            await BuildAvailableByGenreQuery(genreId, sortOrder, page, pageSize)
                .ToListAsync();


        //requete 4
        private IQueryable<Movie> BuildAvailableByGenreQuery(Guid genreId, string? sortOrder, int page, int pageSize)
        {
            if (page < 1) page = 1;

            IQueryable<Movie> query = _movies.Query()
                .Include(m => m.Genre)
                .Where(m => m.IsAvailable && m.GenreId == genreId);

            query = sortOrder == "name_desc"
                ? query.OrderByDescending(m => m.Name)
                : query.OrderBy(m => m.Name);

            return query
                .Skip((page - 1) * pageSize)   
                .Take(pageSize);               
        }

        public void AfficherSqlRequete4(Guid genreId)
        {
            var requetePaginee = BuildAvailableByGenreQuery(
                genreId, sortOrder: null, page: 2, pageSize: 5);

            Console.WriteLine("=== Requête avec pagination SQL ===");
            Console.WriteLine(requetePaginee.ToQueryString());

            var requeteAvantToList = _movies.Query()
                .Include(m => m.Genre);

            Console.WriteLine("=== Requête avant ToList() trop tôt ===");
            Console.WriteLine(requeteAvantToList.ToQueryString());

            var filmsCharges = requeteAvantToList.ToList();

            var pageEnMemoire = filmsCharges
                .Where(m => m.IsAvailable && m.GenreId == genreId)
                .OrderBy(m => m.Name)
                .Skip(5)
                .Take(5)
                .ToList();

            Console.WriteLine($"Films sur la page : {pageEnMemoire.Count}");
        }


        //requete 5
        public Task<List<MovieListItemVm>> GetMovieListAsync()
        {
            return _movies.Query()
                .Select(movie => new MovieListItemVm
                {
                    Name = movie.Name,
                    GenreName = movie.Genre!.Name,
                    IsAvailable = movie.IsAvailable
                })
                .ToListAsync();
        }


        //requete 6
        public Task<List<MovieCountByGenreVm>> GetMovieCountByGenreAsync()
        {
            var counts = _movies.Query()
                .GroupBy(m => m.GenreId)
                .Select(g => new { GenreId = g.Key, Count = g.Count() });

            return _genres.Query()
                .GroupJoin(counts, genre => genre.Id, count => count.GenreId,
                    (genre, matches) => new { genre.Name, Matches = matches })
                .SelectMany(g => g.Matches.DefaultIfEmpty(),
                    (g, count) => new { g.Name, Count = count == null ? 0 : count.Count })
                .OrderByDescending(g => g.Count)
                .Select(g => new MovieCountByGenreVm
                {
                    GenreName = g.Name,
                    Count = g.Count
                })
                .ToListAsync();
        }


        //requete 7
        public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
        {
            IQueryable<Movie> query = _movies.Query()
                .Include(m => m.Genre);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string term = keyword.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(term));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return query.ToListAsync();
        }


        //requete 8
        public async Task<bool> CanDeleteGenreAsync(Guid genreId)
        {
            bool hasMovies = await _movies.Query()
                .AnyAsync(m => m.GenreId == genreId);

            return !hasMovies;
        }
    }
}