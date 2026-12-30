using DiscoverSkardu.Data;
using DiscoverSkardu.Models;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

public class BusinessesController : Controller
{
    private readonly ApplicationDbContext _context;

    public BusinessesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = _context.Businesses
            .Include(b => b.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.Name.ToLower().Contains(term) ||
                b.Location.ToLower().Contains(term) ||
                b.ShortDescription.ToLower().Contains(term) ||
                b.Description.ToLower().Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        var viewModel = new BusinessListViewModel
        {
            Businesses = await query.OrderByDescending(b => b.IsFeatured).ThenBy(b => b.Name).ToListAsync(),
            Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Business).ToListAsync(),
            SearchQuery = search,
            SelectedCategoryId = categoryId
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var business = await _context.Businesses
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (business == null)
        {
            return NotFound();
        }

        ViewBag.RelatedBusinesses = await _context.Businesses
            .Include(b => b.Category)
            .Where(b => b.Id != id && b.CategoryId == business.CategoryId)
            .Take(3)
            .ToListAsync();

        return View(business);
    }
}
