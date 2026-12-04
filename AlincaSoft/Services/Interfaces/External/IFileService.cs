namespace AlincaSoftApi.Services.Interfaces.External
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile file, string folderPath);
        Task DeleteImageAsync(string file);
    }
}
