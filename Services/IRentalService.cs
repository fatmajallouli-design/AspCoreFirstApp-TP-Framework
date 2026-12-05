using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public interface IRentalService
    {
        Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
        Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top);
        Task<List<Movie>> GetNeverRentedMoviesAsync();
        Task<double> GetAverageRentalsPerCustomerAsync();
        Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
        Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId);
        Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int id, int customerId);
    }
}
