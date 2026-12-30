using DiscoverSkardu.Data;
using DiscoverSkardu.Models;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

public class CultureController : Controller
{
    private readonly ApplicationDbContext _context;

    public CultureController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = _context.CulturalExperiences
            .Include(c => c.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Title.ToLower().Contains(term) ||
                (c.Subtitle != null && c.Subtitle.ToLower().Contains(term)) ||
                c.Description.ToLower().Contains(term) ||
                (c.Location != null && c.Location.ToLower().Contains(term)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == categoryId.Value);
        }

        var viewModel = new CultureListViewModel
        {
            Experiences = await query.OrderByDescending(c => c.IsFeatured).ThenBy(c => c.Title).ToListAsync(),
            Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Culture).ToListAsync(),
            SearchQuery = search,
            SelectedCategoryId = categoryId
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var experience = await _context.CulturalExperiences
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (experience == null)
        {
            return NotFound();
        }

        ViewBag.RelatedExperiences = await _context.CulturalExperiences
            .Include(c => c.Category)
            .Where(c => c.Id != id)
            .Take(3)
            .ToListAsync();

        return View(experience);
    }
}
