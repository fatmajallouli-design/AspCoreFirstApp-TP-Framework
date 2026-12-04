using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;

        public RentalService(ApplicationDbContext catalog, RentalDbContext rental)
        {
            _catalog = catalog;
            _rental = rental;
        }

        public async Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId)
        {
            // 1. Vérifications
            var movie = await _catalog.Movies.FindAsync(movieId);
            if (movie == null)
                return (false, "Film introuvable.");

            if (!movie.IsAvailable)
                return (false, "Ce film est déjà loué.");

            bool customerExists = await _rental.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists)
                return (false, "Client introuvable.");

            // 2. Base catalogue : le film n'est plus disponible
            movie.IsAvailable = false;
            await _catalog.SaveChangesAsync();

            // 3. Base location : nouvelle ligne Rental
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
    }
}