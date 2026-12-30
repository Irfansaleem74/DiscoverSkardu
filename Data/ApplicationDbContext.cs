using DiscoverSkardu.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DiscoverSkardu.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<CulturalExperience> CulturalExperiences => Set<CulturalExperience>();
    public DbSet<CommunitySubmission> CommunitySubmissions => Set<CommunitySubmission>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => new { c.Slug, c.ModuleType }).IsUnique();
        });

        builder.Entity<Destination>(entity =>
        {
            entity.HasIndex(d => d.Slug).IsUnique();
            entity.HasOne(d => d.Category)
                  .WithMany(c => c.Destinations)
                  .HasForeignKey(d => d.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Business>(entity =>
        {
            entity.HasOne(b => b.Category)
                  .WithMany(c => c.Businesses)
                  .HasForeignKey(b => b.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CulturalExperience>(entity =>
        {
            entity.HasOne(ce => ce.Category)
                  .WithMany(c => c.CulturalExperiences)
                  .HasForeignKey(ce => ce.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CommunitySubmission>(entity =>
        {
            entity.HasOne(s => s.Category)
                  .WithMany()
                  .HasForeignKey(s => s.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.SubmittedByUser)
                  .WithMany(u => u.Submissions)
                  .HasForeignKey(s => s.SubmittedByUserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<NewsletterSubscriber>(entity =>
        {
            entity.HasIndex(n => n.Email).IsUnique();
        });
    }
}
