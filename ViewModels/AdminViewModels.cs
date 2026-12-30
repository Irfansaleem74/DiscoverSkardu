using DiscoverSkardu.Models;

namespace DiscoverSkardu.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalDestinations { get; set; }
    public int TotalBusinesses { get; set; }
    public int TotalExperiences { get; set; }
    public int PendingSubmissions { get; set; }
    public int ApprovedSubmissions { get; set; }
    public int RejectedSubmissions { get; set; }
    public IEnumerable<CommunitySubmission> RecentSubmissions { get; set; } = Enumerable.Empty<CommunitySubmission>();
}

public class AdminUserViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Location { get; set; }
    public DateTime JoinedAt { get; set; }
    public string Role { get; set; } = "User";
    public int SubmissionCount { get; set; }
}
