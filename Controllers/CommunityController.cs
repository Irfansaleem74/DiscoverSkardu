using DiscoverSkardu.Data;
using DiscoverSkardu.Models;
using DiscoverSkardu.Services;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

[Authorize]
public class CommunityController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IFileUploadService _fileUploadService;

    public CommunityController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IFileUploadService fileUploadService)
    {
        _context = context;
        _userManager = userManager;
        _fileUploadService = fileUploadService;
    }

    [HttpGet]
    public async Task<IActionResult> Submit(ModuleType? type)
    {
        var model = new CommunitySubmissionViewModel
        {
            SubmissionType = type ?? ModuleType.Destination,
            AvailableCategories = await _context.Categories.OrderBy(c => c.ModuleType).ThenBy(c => c.Name).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(CommunitySubmissionViewModel model)
    {
        model.AvailableCategories = await _context.Categories.OrderBy(c => c.ModuleType).ThenBy(c => c.Name).ToListAsync();

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        string imageUrl = "/images/destinations/shangrila.jpg";
        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            try
            {
                var uploaded = await _fileUploadService.SaveImageAsync(model.ImageFile, "uploads");
                if (!string.IsNullOrEmpty(uploaded))
                    imageUrl = uploaded;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return View(model);
            }
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            imageUrl = model.ImageUrl.Trim();
        }

        var submission = new CommunitySubmission
        {
            SubmissionType = model.SubmissionType,
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Location = model.Location.Trim(),
            CategoryId = model.CategoryId,
            BestTimeToVisit = model.BestTimeToVisit?.Trim(),
            VisitorInfo = model.VisitorInfo?.Trim(),
            TravelTips = model.TravelTips?.Trim(),
            ContactPhone = model.ContactPhone?.Trim(),
            ContactEmail = model.ContactEmail?.Trim(),
            PriceRange = model.PriceRange?.Trim(),
            ImageUrl = imageUrl,
            Status = SubmissionStatus.Pending,
            SubmittedByUserId = user.Id,
            SubmittedAt = DateTime.UtcNow
        };

        _context.CommunitySubmissions.Add(submission);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Thank you! Your submission has been saved and is pending admin review.";
        return RedirectToAction(nameof(MySubmissions));
    }

    [HttpGet]
    public async Task<IActionResult> MySubmissions()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var submissions = await _context.CommunitySubmissions
            .Include(s => s.Category)
            .Where(s => s.SubmittedByUserId == user.Id)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();

        return View(submissions);
    }
}
