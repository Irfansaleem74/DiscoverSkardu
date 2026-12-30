using DiscoverSkardu.Data;
using DiscoverSkardu.Models;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

public class DestinationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DestinationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = _context.Destinations
            .Include(d => d.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d =>
                d.Name.ToLower().Contains(term) ||
                d.Location.ToLower().Contains(term) ||
                d.ShortDescription.ToLower().Contains(term) ||
                d.Description.ToLower().Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(d => d.CategoryId == categoryId.Value);
        }

        var viewModel = new DestinationListViewModel
        {
            Destinations = await query.OrderByDescending(d => d.IsFeatured).ThenBy(d => d.Name).ToListAsync(),
            Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Destination).ToListAsync(),
            SearchQuery = search,
            SelectedCategoryId = categoryId
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var destination = await _context.Destinations
            .Include(d => d.Category)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (destination == null)
        {
            return NotFound();
        }

        ViewBag.RelatedDestinations = await _context.Destinations
            .Include(d => d.Category)
            .Where(d => d.Id != id && d.CategoryId == destination.CategoryId)
            .Take(3)
            .ToListAsync();

        return View(destination);
    }
}
