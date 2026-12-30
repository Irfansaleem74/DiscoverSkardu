using System.ComponentModel.DataAnnotations;

namespace DiscoverSkardu.Models;

public class Business
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Business Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(260)]
    [Display(Name = "Short Summary")]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    [Display(Name = "Contact Phone")]
    public string ContactPhone { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(120)]
    [Display(Name = "Contact Email")]
    public string? ContactEmail { get; set; }

    [StringLength(250)]
    [Display(Name = "Website")]
    public string? WebsiteUrl { get; set; }

    [StringLength(50)]
    [Display(Name = "Price Range")]
    public string? PriceRange { get; set; }

    [Required]
    [StringLength(300)]
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = "/images/businesses/hotel-default.jpg";

    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
