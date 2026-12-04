namespace AlincaSoftApi.Abstractions;

public interface IFileService
{
    Task<string> SaveImageAsync(IFormFile file, string folderPath);

    /// <summary>Best effort: failures are logged and never thrown.</summary>
    Task DeleteImageAsync(string url);
}
