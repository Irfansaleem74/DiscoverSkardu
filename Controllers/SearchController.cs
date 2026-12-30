using DiscoverSkardu.Data;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

public class SearchController : Controller
{
    private readonly ApplicationDbContext _context;

    public SearchController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? q, string? type)
    {
        var term = q?.Trim().ToLower() ?? string.Empty;
        var filter = string.IsNullOrWhiteSpace(type) ? "all" : type.ToLower();

        var viewModel = new SearchViewModel
        {
            Query = q,
            TypeFilter = filter
        };

        if (filter == "all" || filter == "destinations")
        {
            var destQuery = _context.Destinations.Include(d => d.Category).AsQueryable();
            if (!string.IsNullOrEmpty(term))
            {
                destQuery = destQuery.Where(d =>
                    d.Name.ToLower().Contains(term) ||
                    d.Location.ToLower().Contains(term) ||
                    d.ShortDescription.ToLower().Contains(term) ||
                    d.Description.ToLower().Contains(term) ||
                    (d.Category != null && d.Category.Name.ToLower().Contains(term)));
            }
            viewModel.Destinations = await destQuery.OrderBy(d => d.Name).ToListAsync();
        }

        if (filter == "all" || filter == "businesses")
        {
            var bizQuery = _context.Businesses.Include(b => b.Category).AsQueryable();
            if (!string.IsNullOrEmpty(term))
            {
                bizQuery = bizQuery.Where(b =>
                    b.Name.ToLower().Contains(term) ||
                    b.Location.ToLower().Contains(term) ||
                    b.ShortDescription.ToLower().Contains(term) ||
                    b.Description.ToLower().Contains(term) ||
                    (b.Category != null && b.Category.Name.ToLower().Contains(term)));
            }
            viewModel.Businesses = await bizQuery.OrderBy(b => b.Name).ToListAsync();
        }

        if (filter == "all" || filter == "culture")
        {
            var culQuery = _context.CulturalExperiences.Include(c => c.Category).AsQueryable();
            if (!string.IsNullOrEmpty(term))
            {
                culQuery = culQuery.Where(c =>
                    c.Title.ToLower().Contains(term) ||
                    (c.Subtitle != null && c.Subtitle.ToLower().Contains(term)) ||
                    c.Description.ToLower().Contains(term) ||
                    (c.Location != null && c.Location.ToLower().Contains(term)) ||
                    (c.Category != null && c.Category.Name.ToLower().Contains(term)));
            }
            viewModel.CulturalExperiences = await culQuery.OrderBy(c => c.Title).ToListAsync();
        }

        return View(viewModel);
    }
}
