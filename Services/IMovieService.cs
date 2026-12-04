using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public interface IMovieService
    {
        Task<List<Movie>> GetByGenreNameAsync(string genreName);

        Task<List<Movie>> GetAllSortedAsync();

        Task<List<Movie>> GetByGenreIdAsync(Guid genreId);

        Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize);

        Task<List<MovieListItemVm>> GetMovieListAsync();

        Task<List<MovieCountByGenreVm>> GetMovieCountByGenreAsync();

        Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
        Task<bool> CanDeleteGenreAsync(Guid genreId);

    }

}