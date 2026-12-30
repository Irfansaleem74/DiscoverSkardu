using System.ComponentModel.DataAnnotations;

namespace DiscoverSkardu.Models;

public enum SubmissionStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public class CommunitySubmission
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Submission Type")]
    public ModuleType SubmissionType { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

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

    [Required]
    [StringLength(300)]
    [Display(Name = "Photo")]
    public string ImageUrl { get; set; } = "/images/destinations/shangrila.jpg";

    public SubmissionStatus Status { get; set; } = SubmissionStatus.Pending;

    [StringLength(500)]
    [Display(Name = "Admin Review Notes")]
    public string? AdminNotes { get; set; }

    [Required]
    public string SubmittedByUserId { get; set; } = string.Empty;
    public ApplicationUser? SubmittedByUser { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedByUserId { get; set; }
}
