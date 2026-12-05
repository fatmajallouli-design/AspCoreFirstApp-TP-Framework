using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRentalService _rentals;

    public RentalController(
        UserManager<ApplicationUser> userManager,
        IRentalService rentals)
    {
        _userManager = userManager;
        _rentals = rentals;
    }

    [HttpGet]
    public async Task<IActionResult> MesLocations()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId is not int customerId)
            return View(new List<ASPCoreFirstApp.ViewModels.RentalHistoryItemVm>());

        var locations = await _rentals.GetRentalHistoryAsync(customerId);
        return View(locations);
    }


    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId is not int customerId)
            return NotFound();

        var location = await _rentals.GetRentalDetailsAsync(id, customerId);

        if (location == null)
            return NotFound();

        return View(location);
    }


    [HttpPost("Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var userId = _userManager.GetUserId(User);
        var user = userId == null
            ? null
            : await _userManager.FindByIdAsync(userId);

        if (user?.CustomerId is not int customerId)
        {
            TempData["Error"] = "Ce compte n'est associé à aucun client.";
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        var (success, error) = await _rentals.RentAsync(movieId, customerId);

        if (!success)
        {
            TempData["Error"] = error;
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        TempData["Success"] = "Film loué avec succès.";
        return RedirectToAction(nameof(MesLocations));
    }
}