using System.Diagnostics;
using DiscoverSkardu.Data;
using DiscoverSkardu.Models;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new HomeViewModel
        {
            FeaturedDestinations = (await _context.Destinations
                .Include(d => d.Category)
                .Where(d => d.IsFeatured)
                .ToListAsync())
                .OrderByDescending(d => d.Rating)
                .Take(6)
                .ToList(),

            CulturalHighlights = await _context.CulturalExperiences
                .Include(c => c.Category)
                .OrderByDescending(c => c.IsFeatured)
                .Take(4)
                .ToListAsync(),

            FeaturedBusinesses = await _context.Businesses
                .Include(b => b.Category)
                .Where(b => b.IsFeatured)
                .Take(4)
                .ToListAsync(),

            DestinationCategories = await _context.Categories
                .Where(c => c.ModuleType == ModuleType.Destination)
                .ToListAsync(),

            TotalDestinations = await _context.Destinations.CountAsync(),
            TotalBusinesses = await _context.Businesses.CountAsync(),
            TotalExperiences = await _context.CulturalExperiences.CountAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubscribeNewsletter(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            TempData["Error"] = "Please enter a valid email address to subscribe.";
            return RedirectToAction(nameof(Index));
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var exists = await _context.NewsletterSubscribers
            .AnyAsync(n => n.Email.ToLower() == normalizedEmail);

        if (exists)
        {
            TempData["Info"] = "You are already subscribed to Discover Skardu travel dispatches!";
            return RedirectToAction(nameof(Index));
        }

        _context.NewsletterSubscribers.Add(new NewsletterSubscriber
        {
            Email = normalizedEmail,
            SubscribedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        TempData["Success"] = "Welcome aboard! You will receive seasonal Skardu travel guides and festival updates.";
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
