using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ASPCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        // ==========================================================
        // Injection de dépendances
        //   _db      : catalogue SQL Server (TP2)
        //   _rentals : service de location, 2 bases (TP3 - 4.2)
        //   _reviews : service des avis, MongoDB (TP3 - 5)
        // ==========================================================
        private readonly ApplicationDbContext _db;
        private readonly RentalService _rentals;
        private readonly ReviewService _reviews;

        public MovieController(ApplicationDbContext db, RentalService rentals, ReviewService reviews)
        {
            _db = db;
            _rentals = rentals;
            _reviews = reviews;
        }


        // ##########################################################
        // ##########  TP1 : MVC, routage et ViewModel  #############
        // ##########################################################

        // TP1 - 1. Routage par attribut avec contraintes
        //   year : entier à 4 chiffres, month : 1 à 12 et optionnel (?)
        [Route("Movie/Released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int? month, int year)
        {
            return Content(year + "/" + month);
        }

        // TP1 - liste statique de clients (utilisée par Random et CustomerDetails)
        private List<Customer> GetCustomers()
        {
            return new List<Customer>()
            {
                new Customer { Id = 1, Name = "fatma" },
                new Customer { Id = 2, Name = "fairouz" },
                new Customer { Id = 3, Name = "abdelkader" },
                new Customer { Id = 4, Name = "wassim" }
            };
        }

        // TP1 - 2. ViewModel : un film + la liste des clients sur une seule page
        public IActionResult Random()
        {
            var movie = new Movie() { Name = "Shrek!" };
            var customers = GetCustomers();
            var viewModel = new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = customers
            };
            return View(viewModel);
        }

        // TP1 - 3. Récupération d'un client par son Id
        public IActionResult CustomerDetails(int id)
        {
            var customer = GetCustomers().SingleOrDefault(c => c.Id == id);

            if (customer == null)
                return Content("Client introuvable");

            return Content("Customer Details : " + customer.Id + " - " + customer.Name);
        }


        // ##########################################################
        // ##########  TP2 : EF Core et CRUD  #######################
        // ##########################################################

        // TP2 - Index : films lus depuis la base + nom du genre (Include)
        // TP2 - 3. Tri dynamique et pagination
        [Route("Movie")]
        [Route("Movie/Index")]
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";

            IQueryable<Movie> query = _db.Movies
                                         .Include(m => m.Genre)
                                         .AsNoTracking();

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Name)
            };

            // compter et calculer le nombre de pages
            int total = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);

            // protéger contre les numéros de page absurdes
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // ne prendre que les films de la page demandée
            var movies = await query.Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["PageSize"] = pageSize;

            return View(movies);
        }

        // TP2 - liste déroulante des genres (Create et Edit)
        private async Task LoadGenresAsync(Guid? selectedId = null)
        {
            var genres = await _db.Genres.AsNoTracking()
                                         .OrderBy(g => g.Name)
                                         .ToListAsync();

            ViewBag.Genres = new SelectList(genres, "Id", "Name", selectedId);
        }

        // TP2 - 2. Edit (GET) : formulaire pré-rempli
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        // TP2 - 2. Edit (POST) : mise à jour
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            _db.Movies.Update(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // TP2 - 2. Delete (GET) : page de confirmation
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.Include(m => m.Genre)
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // TP2 - 2. Delete (POST) : suppression
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }


        // ##########################################################
        // ##########  TP3 : Relations, Seed, 2 DbContext, MongoDB ##
        // ##########################################################

        // TP3 - 4.1 Ajout d'un film (GET) : formulaire vide
        //   (créé au TP2, complété au TP3)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View();
        }

        // TP3 - 4.1 Ajout d'un film (POST)
        //   genres depuis ApplicationDbContext, validation en français,
        //   IsAvailable = true, anti-falsification, redirection vers Index
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            // Aucun genre choisi → message en français
            if (movie.GenreId == Guid.Empty)
            {
                ModelState.Remove(nameof(Movie.GenreId));
                ModelState.AddModelError(nameof(Movie.GenreId), "Veuillez choisir un genre.");
            }

            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            movie.IsAvailable = true;   // jamais saisi par l'utilisateur

            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // TP3 - 4.2 Location d'un film (opération sur deux bases)
        //   appelle RentalService, message d'erreur en cas d'échec
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Rent(int id, int customerId)
        //{
          //  var (success, error) = await _rentals.RentAsync(id, customerId);

            //if (success)
            //{
              //  TempData["Success"] = "Film loué avec succès.";
                //return RedirectToAction(nameof(Index));
            //}

            //TempData["Error"] = error;
            //return RedirectToAction(nameof(Details), new { id });
        //}

        // TP3 - 5. Details : film (SQL Server) + avis et moyenne (MongoDB)
        //   via MovieDetailsViewModel
        //   (créé au TP1, adapté au TP2, complété au TP3)
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            // 1. Charger le film depuis SQL Server
            var movie = await _db.Movies.Include(m => m.Genre)
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
                return NotFound();

            // 2. Les clients pour le bouton « Louer » (4.2)
            //ViewBag.Customers = new SelectList(await _rentals.GetCustomersAsync(), "Id", "Name");

            // 3. Charger les avis et la moyenne depuis MongoDB
            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = await _reviews.GetByMovieAsync(movie.Id),
                AverageRating = await _reviews.GetAverageAsync(movie.Id),
                NewReview = new Review { MovieId = movie.Id }
            };

            // 4. Transmettre à la vue
            return View(vm);
        }

        // TP3 - 5. Formulaire « Donner un avis » : insérer un avis dans MongoDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview([Bind(Prefix = "NewReview")] Review review)
        {
            // Note obligatoire entre 1 et 5
            if (review.Rating is null or < 1 or > 5)
            {
                TempData["Error"] = "La note doit être entre 1 et 5.";
                return RedirectToAction(nameof(Details), new { id = review.MovieId });
            }

            // "action, suspense" → ["action", "suspense"]
            var tags = (review.TagsText ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            review.Tags = tags.Count > 0 ? tags : null;   // aucune étiquette → champ absent

            review.CreatedAt = DateTime.UtcNow;

            await _reviews.AddAsync(review);

            TempData["Success"] = "Merci pour votre avis !";
            return RedirectToAction(nameof(Details), new { id = review.MovieId });
        }
    }
}