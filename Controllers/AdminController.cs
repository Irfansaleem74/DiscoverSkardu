using DiscoverSkardu.Data;
using DiscoverSkardu.Models;
using DiscoverSkardu.Services;
using DiscoverSkardu.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IFileUploadService _fileUploadService;

    public AdminController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IFileUploadService fileUploadService)
    {
        _context = context;
        _userManager = userManager;
        _fileUploadService = fileUploadService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            TotalUsers = await _userManager.Users.CountAsync(),
            TotalDestinations = await _context.Destinations.CountAsync(),
            TotalBusinesses = await _context.Businesses.CountAsync(),
            TotalExperiences = await _context.CulturalExperiences.CountAsync(),
            PendingSubmissions = await _context.CommunitySubmissions.CountAsync(s => s.Status == SubmissionStatus.Pending),
            ApprovedSubmissions = await _context.CommunitySubmissions.CountAsync(s => s.Status == SubmissionStatus.Approved),
            RejectedSubmissions = await _context.CommunitySubmissions.CountAsync(s => s.Status == SubmissionStatus.Rejected),
            RecentSubmissions = await _context.CommunitySubmissions
                .Include(s => s.Category)
                .Include(s => s.SubmittedByUser)
                .OrderByDescending(s => s.SubmittedAt)
                .Take(6)
                .ToListAsync()
        };

        return View(model);
    }

    // ==================== COMMUNITY SUBMISSIONS ====================

    public async Task<IActionResult> Submissions(string? status)
    {
        var query = _context.CommunitySubmissions
            .Include(s => s.Category)
            .Include(s => s.SubmittedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<SubmissionStatus>(status, true, out var parsed))
        {
            query = query.Where(s => s.Status == parsed);
        }

        ViewBag.SelectedStatus = status;
        var list = await query.OrderBy(s => s.Status).ThenByDescending(s => s.SubmittedAt).ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveSubmission(int id, string? adminNotes)
    {
        var submission = await _context.CommunitySubmissions.FindAsync(id);
        if (submission == null)
            return NotFound();

        if (submission.Status == SubmissionStatus.Approved)
        {
            TempData["Info"] = "This submission is already approved.";
            return RedirectToAction(nameof(Submissions));
        }

        var admin = await _userManager.GetUserAsync(User);
        submission.Status = SubmissionStatus.Approved;
        submission.AdminNotes = string.IsNullOrWhiteSpace(adminNotes) ? "Approved and published by administrator." : adminNotes.Trim();
        submission.ReviewedAt = DateTime.UtcNow;
        submission.ReviewedByUserId = admin?.Id;

        // Promote approved submission into the corresponding public table
        switch (submission.SubmissionType)
        {
            case ModuleType.Destination:
                var baseSlug = _fileUploadService.GenerateSlug(submission.Title);
                var slug = baseSlug;
                if (await _context.Destinations.AnyAsync(d => d.Slug == slug))
                    slug = $"{baseSlug}-{Guid.NewGuid().ToString("N")[..4]}";

                _context.Destinations.Add(new Destination
                {
                    Name = submission.Title,
                    Slug = slug,
                    ShortDescription = submission.Description.Length > 240
                        ? submission.Description[..237] + "..."
                        : submission.Description,
                    Description = submission.Description,
                    Location = submission.Location,
                    BestTimeToVisit = string.IsNullOrWhiteSpace(submission.BestTimeToVisit) ? "May to October" : submission.BestTimeToVisit,
                    VisitorInfo = string.IsNullOrWhiteSpace(submission.VisitorInfo) ? "Community-contributed destination. Check local weather before travel." : submission.VisitorInfo,
                    TravelTips = string.IsNullOrWhiteSpace(submission.TravelTips) ? "Respect local culture and carry essential supplies." : submission.TravelTips,
                    ImageUrl = submission.ImageUrl,
                    CategoryId = submission.CategoryId,
                    IsFeatured = false,
                    Rating = 4.7m
                });
                break;

            case ModuleType.Business:
                _context.Businesses.Add(new Business
                {
                    Name = submission.Title,
                    ShortDescription = submission.Description.Length > 220
                        ? submission.Description[..217] + "..."
                        : submission.Description,
                    Description = submission.Description,
                    Location = submission.Location,
                    ContactPhone = string.IsNullOrWhiteSpace(submission.ContactPhone) ? "+92 5815 000000" : submission.ContactPhone,
                    ContactEmail = submission.ContactEmail,
                    PriceRange = submission.PriceRange ?? "$$",
                    ImageUrl = submission.ImageUrl,
                    CategoryId = submission.CategoryId,
                    IsFeatured = false
                });
                break;

            case ModuleType.Culture:
                _context.CulturalExperiences.Add(new CulturalExperience
                {
                    Title = submission.Title,
                    Subtitle = "Community Cultural Highlight",
                    Description = submission.Description,
                    Location = submission.Location,
                    SeasonOrTiming = submission.BestTimeToVisit ?? "Seasonal",
                    ImageUrl = submission.ImageUrl,
                    CategoryId = submission.CategoryId,
                    IsFeatured = false
                });
                break;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Submission '{submission.Title}' approved and published!";
        return RedirectToAction(nameof(Submissions));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectSubmission(int id, string? adminNotes)
    {
        var submission = await _context.CommunitySubmissions.FindAsync(id);
        if (submission == null)
            return NotFound();

        var admin = await _userManager.GetUserAsync(User);
        submission.Status = SubmissionStatus.Rejected;
        submission.AdminNotes = string.IsNullOrWhiteSpace(adminNotes) ? "Does not meet current listing guidelines." : adminNotes.Trim();
        submission.ReviewedAt = DateTime.UtcNow;
        submission.ReviewedByUserId = admin?.Id;

        await _context.SaveChangesAsync();
        TempData["Info"] = $"Submission '{submission.Title}' marked as rejected.";
        return RedirectToAction(nameof(Submissions));
    }

    // ==================== DESTINATIONS CRUD ====================

    public async Task<IActionResult> Destinations()
    {
        var list = await _context.Destinations
            .Include(d => d.Category)
            .OrderBy(d => d.Name)
            .ToListAsync();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> CreateDestination()
    {
        ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Destination).ToListAsync();
        return View(new Destination());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDestination(Destination model, IFormFile? imageFile)
    {
        ModelState.Remove(nameof(Destination.Slug));
        if (imageFile != null && imageFile.Length > 0)
        {
            model.ImageUrl = await _fileUploadService.SaveImageAsync(imageFile, "destinations") ?? model.ImageUrl;
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Destination).ToListAsync();
            return View(model);
        }

        var baseSlug = _fileUploadService.GenerateSlug(model.Name);
        model.Slug = await _context.Destinations.AnyAsync(d => d.Slug == baseSlug)
            ? $"{baseSlug}-{Guid.NewGuid().ToString("N")[..4]}"
            : baseSlug;

        _context.Destinations.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Destination '{model.Name}' created.";
        return RedirectToAction(nameof(Destinations));
    }

    [HttpGet]
    public async Task<IActionResult> EditDestination(int id)
    {
        var item = await _context.Destinations.FindAsync(id);
        if (item == null) return NotFound();
        ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Destination).ToListAsync();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDestination(int id, Destination model, IFormFile? imageFile)
    {
        if (id != model.Id) return BadRequest();
        var existing = await _context.Destinations.FindAsync(id);
        if (existing == null) return NotFound();

        ModelState.Remove(nameof(Destination.Slug));
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Destination).ToListAsync();
            return View(model);
        }

        if (imageFile != null && imageFile.Length > 0)
        {
            existing.ImageUrl = await _fileUploadService.SaveImageAsync(imageFile, "destinations") ?? existing.ImageUrl;
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            existing.ImageUrl = model.ImageUrl.Trim();
        }

        existing.Name = model.Name;
        existing.ShortDescription = model.ShortDescription;
        existing.Description = model.Description;
        existing.Location = model.Location;
        existing.Altitude = model.Altitude;
        existing.BestTimeToVisit = model.BestTimeToVisit;
        existing.VisitorInfo = model.VisitorInfo;
        existing.TravelTips = model.TravelTips;
        existing.CategoryId = model.CategoryId;
        existing.IsFeatured = model.IsFeatured;
        existing.Rating = model.Rating;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Destination '{existing.Name}' updated.";
        return RedirectToAction(nameof(Destinations));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDestination(int id)
    {
        var item = await _context.Destinations.FindAsync(id);
        if (item != null)
        {
            _context.Destinations.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Info"] = $"Destination '{item.Name}' deleted.";
        }
        return RedirectToAction(nameof(Destinations));
    }

    // ==================== BUSINESSES CRUD ====================

    public async Task<IActionResult> Businesses()
    {
        var list = await _context.Businesses
            .Include(b => b.Category)
            .OrderBy(b => b.Name)
            .ToListAsync();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> CreateBusiness()
    {
        ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Business).ToListAsync();
        return View(new Business());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBusiness(Business model, IFormFile? imageFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            model.ImageUrl = await _fileUploadService.SaveImageAsync(imageFile, "businesses") ?? model.ImageUrl;
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Business).ToListAsync();
            return View(model);
        }

        _context.Businesses.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Business '{model.Name}' added.";
        return RedirectToAction(nameof(Businesses));
    }

    [HttpGet]
    public async Task<IActionResult> EditBusiness(int id)
    {
        var item = await _context.Businesses.FindAsync(id);
        if (item == null) return NotFound();
        ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Business).ToListAsync();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBusiness(int id, Business model, IFormFile? imageFile)
    {
        if (id != model.Id) return BadRequest();
        var existing = await _context.Businesses.FindAsync(id);
        if (existing == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.ModuleType == ModuleType.Business).ToListAsync();
            return View(model);
        }

        if (imageFile != null && imageFile.Length > 0)
        {
            existing.ImageUrl = await _fileUploadService.SaveImageAsync(imageFile, "businesses") ?? existing.ImageUrl;
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            existing.ImageUrl = model.ImageUrl.Trim();
        }

        existing.Name = model.Name;
        existing.ShortDescription = model.ShortDescription;
        existing.Description = model.Description;
        existing.Location = model.Location;
        existing.ContactPhone = model.ContactPhone;
        existing.ContactEmail = model.ContactEmail;
        existing.WebsiteUrl = model.WebsiteUrl;
        existing.PriceRange = model.PriceRange;
        existing.CategoryId = model.CategoryId;
        existing.IsFeatured = model.IsFeatured;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Business '{existing.Name}' updated.";
        return RedirectToAction(nameof(Businesses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBusiness(int id)
    {
        var item = await _context.Businesses.FindAsync(id);
        if (item != null)
        {
            _context.Businesses.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Info"] = $"Business '{item.Name}' deleted.";
        }
        return RedirectToAction(nameof(Businesses));
    }

    // ==================== CATEGORIES ====================

    public async Task<IActionResult> Categories()
    {
        var list = await _context.Categories
            .Include(c => c.Destinations)
            .Include(c => c.Businesses)
            .Include(c => c.CulturalExperiences)
            .OrderBy(c => c.ModuleType)
            .ThenBy(c => c.Name)
            .ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name, ModuleType moduleType, string? description, string? iconClass)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction(nameof(Categories));
        }

        var slug = _fileUploadService.GenerateSlug(name);
        if (await _context.Categories.AnyAsync(c => c.Slug == slug && c.ModuleType == moduleType))
        {
            TempData["Error"] = "A category with that name already exists in this module.";
            return RedirectToAction(nameof(Categories));
        }

        _context.Categories.Add(new Category
        {
            Name = name.Trim(),
            Slug = slug,
            ModuleType = moduleType,
            Description = description?.Trim(),
            IconClass = string.IsNullOrWhiteSpace(iconClass) ? "bi-tag" : iconClass.Trim()
        });
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Category '{name}' created.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Destinations)
            .Include(c => c.Businesses)
            .Include(c => c.CulturalExperiences)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound();

        if (category.Destinations.Any() || category.Businesses.Any() || category.CulturalExperiences.Any())
        {
            TempData["Error"] = "Cannot delete a category that still has linked listings.";
            return RedirectToAction(nameof(Categories));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        TempData["Info"] = $"Category '{category.Name}' deleted.";
        return RedirectToAction(nameof(Categories));
    }

    // ==================== USERS ====================

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.OrderByDescending(u => u.JoinedAt).ToListAsync();
        var model = new List<AdminUserViewModel>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            var count = await _context.CommunitySubmissions.CountAsync(s => s.SubmittedByUserId == u.Id);
            model.Add(new AdminUserViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Location = u.Location,
                JoinedAt = u.JoinedAt,
                Role = roles.FirstOrDefault() ?? "User",
                SubmissionCount = count
            });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdminRole(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var currentAdmin = await _userManager.GetUserAsync(User);
        if (currentAdmin?.Id == user.Id)
        {
            TempData["Error"] = "You cannot remove your own Admin role.";
            return RedirectToAction(nameof(Users));
        }

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            await _userManager.RemoveFromRoleAsync(user, "Admin");
            await _userManager.AddToRoleAsync(user, "User");
            TempData["Info"] = $"{user.FullName} is now a standard User.";
        }
        else
        {
            await _userManager.RemoveFromRoleAsync(user, "User");
            await _userManager.AddToRoleAsync(user, "Admin");
            TempData["Success"] = $"{user.FullName} promoted to Admin.";
        }

        return RedirectToAction(nameof(Users));
    }
}
