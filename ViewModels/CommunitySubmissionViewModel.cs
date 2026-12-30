using System.ComponentModel.DataAnnotations;
using DiscoverSkardu.Models;
using Microsoft.AspNetCore.Http;

namespace DiscoverSkardu.ViewModels;

public class CommunitySubmissionViewModel
{
    [Required]
    [Display(Name = "What are you sharing?")]
    public ModuleType SubmissionType { get; set; } = ModuleType.Destination;

    [Required]
    [StringLength(120)]
    [Display(Name = "Title / Name")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Detailed Description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [StringLength(120)]
    [Display(Name = "Best Time to Visit")]
    public string? BestTimeToVisit { get; set; }

    [StringLength(600)]
    [Display(Name = "Visitor Information")]
    public string? VisitorInfo { get; set; }

    [StringLength(600)]
    [Display(Name = "Travel Tips")]
    public string? TravelTips { get; set; }

    [StringLength(40)]
    [Display(Name = "Contact Phone")]
    public string? ContactPhone { get; set; }

    [EmailAddress]
    [StringLength(120)]
    [Display(Name = "Contact Email")]
    public string? ContactEmail { get; set; }

    [StringLength(50)]
    [Display(Name = "Price Range")]
    public string? PriceRange { get; set; }

    [Display(Name = "Upload Photograph")]
    public IFormFile? ImageFile { get; set; }

    [StringLength(300)]
    [Display(Name = "Or Image URL")]
    public string? ImageUrl { get; set; }

    public IEnumerable<Category> AvailableCategories { get; set; } = Enumerable.Empty<Category>();
}
