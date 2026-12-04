using ASPCoreFirstApp.Models;
using MongoDB.Driver;

namespace ASPCoreFirstApp.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        // La collection "reviews" est fournie par Program.cs
        public ReviewService(IMongoCollection<Review> reviews)
        {
            _reviews = reviews;
        }

        // 1. Récupérer tous les avis d'un film
        public Task<List<Review>> GetByMovieAsync(int movieId) =>
            _reviews.Find(r => r.MovieId == movieId)
                    .SortByDescending(r => r.CreatedAt)
                    .ToListAsync();

        // 2. Insérer un avis
        public Task AddAsync(Review review) =>
            _reviews.InsertOneAsync(review);

        // 3. Calculer la moyenne des notes (calculée par MongoDB)
        public async Task<double?> GetAverageAsync(int movieId)
        {
            var result = await _reviews.Aggregate()
                .Match(r => r.MovieId == movieId && r.Rating != null)
                .Group(r => r.MovieId, g => new { Average = g.Average(x => x.Rating) })
                .FirstOrDefaultAsync();

            return result?.Average;
        }
    }
}