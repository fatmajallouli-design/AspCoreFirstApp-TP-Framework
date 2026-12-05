using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;
        private readonly IGenericRepository<Rental> _rentals;
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Customer> _customers;

        public RentalService(
            ApplicationDbContext catalog,
            RentalDbContext rental,
            IGenericRepository<Rental> rentals,
            IMovieRepository movies,
            IGenericRepository<Customer> customers)
        {
            _catalog = catalog;
            _rental = rental;
            //pour TP4
            _rentals = rentals;
            _movies = movies;
            _customers = customers;
        }

        public async Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId)
        {
            
            var movie = await _catalog.Movies.FindAsync(movieId);
            if (movie == null)
                return (false, "Film introuvable.");

            if (!movie.IsAvailable)
                return (false, "Ce film est déjà loué.");

            bool customerExists = await _rental.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists)
                return (false, "Client introuvable.");

            movie.IsAvailable = false;

            try
            {
                await _catalog.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return (false, "Ce film vient d’être loué ou retiré du catalogue.");
            }

            await _catalog.SaveChangesAsync();


            try
            {
                _rental.Rentals.Add(new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.Now
                });
                await _rental.SaveChangesAsync();

                return (true, null);
            }
            catch (Exception)
            {
                // 4. Compensation : on annule la modification du catalogue
                movie.IsAvailable = true;
                await _catalog.SaveChangesAsync();

                return (false, "Erreur lors de l'enregistrement de la location. Le film reste disponible.");
            }
        }

        public Task<List<Customer>> GetCustomersAsync() =>
            _rental.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync();


        //requete 9
        public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
        {
            return _rentals.Query()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .ThenByDescending(r => r.Id)
                .Take(n)
                .ToListAsync();
        }


        //requete 10
        public async Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top)
        {
            var counts = await _rentals.Query()
                .GroupBy(r => r.MovieId)
                .Select(g => new { MovieId = g.Key, Count = g.Count() })
                .OrderByDescending(m => m.Count)
                .ThenBy(m => m.MovieId)
                .Take(top)
                .ToListAsync();

            var movieIds = counts.Select(m => m.MovieId).ToList();

            var titles = await _movies.Query()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            return counts.Select(m => new MostRentedMovieVm
            {
                MovieName = titles.GetValueOrDefault(m.MovieId, "Film retiré"),
                Count = m.Count
            }).ToList();
        }


        //requete 11
        public async Task<List<Movie>> GetNeverRentedMoviesAsync()
        {
            var rentedIds = await _rentals.Query()
                .Select(r => r.MovieId)
                .Distinct()
                .ToListAsync();

            return await _movies.Query()
                .Where(m => !rentedIds.Contains(m.Id))
                .ToListAsync();
        }


        //requete 12
        public async Task<double> GetAverageRentalsPerCustomerAsync()
        {
            return await _customers.Query()
                .AverageAsync(c => (double?)c.Rentals.Count()) ?? 0;
        }


        //I.6 Un service qui traverse deux contextes
        public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
        {
            var rentals = await _rentals.Query()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Select(r => new { r.MovieId, r.RentedAt, r.Id })
                .ToListAsync();

            var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();

            var titles = await _movies.Query()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            return rentals.Select(r => new RentalHistoryItemVm
            {
                MovieName = titles.GetValueOrDefault(r.MovieId, "Film retiré"),
                RentedAt = r.RentedAt,
                Id = r.Id
            }).ToList();
        }



        public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int id, int customerId)
        {
            var rental = await _rentals.Query()
                .Where(r => r.Id == id && r.CustomerId == customerId)
                .Select(r => new { r.Id, r.MovieId, r.RentedAt })
                .SingleOrDefaultAsync();

            if (rental == null)
                return null;

            var movieName = await _movies.Query()
                .Where(m => m.Id == rental.MovieId)
                .Select(m => m.Name)
                .SingleOrDefaultAsync();

            return new RentalHistoryItemVm
            {
                Id = rental.Id,
                MovieName = movieName ?? "Film retiré",
                RentedAt = rental.RentedAt
            };
        }
    }
}