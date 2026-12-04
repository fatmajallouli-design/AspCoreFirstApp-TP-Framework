
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewController(IMongoCollection<Review> reviews)
        {
            _reviews = reviews;
        }

        // Afficher tous les avis
        public async Task<IActionResult> Index()
        {
            var reviews = await _reviews
                .Find(_ => true)
                .ToListAsync();

            return View(reviews);
        }

        // Afficher le formulaire d'ajout
        public IActionResult Create()
        {
            return View();
        }

        // Ajouter un avis dans MongoDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (!ModelState.IsValid)
                return View(review);

            await _reviews.InsertOneAsync(review);

            return RedirectToAction(nameof(Index));
        }
    }
}
