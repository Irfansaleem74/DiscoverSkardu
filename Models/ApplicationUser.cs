using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DiscoverSkardu.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Location { get; set; }

    [StringLength(500)]
    public string? Bio { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CommunitySubmission> Submissions { get; set; } = new List<CommunitySubmission>();
}
