using System.ComponentModel.DataAnnotations;

namespace DiscoverSkardu.Models;

public class CulturalExperience
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Subtitle { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Highlights { get; set; }

    [StringLength(120)]
    [Display(Name = "Season / Timing")]
    public string? SeasonOrTiming { get; set; }

    [StringLength(150)]
    public string? Location { get; set; }

    [Required]
    [StringLength(300)]
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = "/images/culture/balti-culture.jpg";

    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
