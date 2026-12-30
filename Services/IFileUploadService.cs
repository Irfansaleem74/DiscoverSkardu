using Microsoft.AspNetCore.Http;

namespace DiscoverSkardu.Services;

public interface IFileUploadService
{
    Task<string?> SaveImageAsync(IFormFile? file, string subfolder = "uploads");
    string GenerateSlug(string input);
}
