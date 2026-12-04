using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;

        public CustomerController(RentalDbContext db)
        {
            _db = db;
        }

        // Afficher les clients
        public async Task<IActionResult> Index()
        {
            // --- Pour voir le SQL généré ---
            var query = _db.Customers
                .Include(c => c.MembershipType);

            Console.WriteLine(query.ToQueryString());
            // -------------------------------

            var customers = await _db.Customers
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(customers);
        }

        // Afficher le formulaire
        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        // Enregistrer un client
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                LoadMemberships();

                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return View(c);
            }

            _db.Customers.Add(c);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                })
                .ToList();
        }
    }
}