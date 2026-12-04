using AlincaSoftApi.Extensions;
using AlincaSoftApi.Validators;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace AlincaSoftApi.Concretes.ExternalService;

public class FileService : IFileService
{
    private readonly ILogger<FileService> _logger;
    private readonly Cloudinary _cloudinary;

    public FileService(IOptions<CloudinarySettings> settings, ILogger<FileService> logger)
    {
        _logger = logger;
        var s = settings.Value;
        var account = new Account(s.CloudName, s.ApiKey, s.ApiSecret);
        _cloudinary = new Cloudinary(account);
        _cloudinary.Api.Secure = true;
    }

    public async Task<string> SaveImageAsync(IFormFile file, string folderPath)
    {
        if (file is null || file.Length == 0)
            throw new BadRequestException("Şəkil boşdur.");

        if (file.Length > ValidationRules.MaxImageBytes)
            throw new BadRequestException("Şəklin ölçüsü 2MB-dan çox ola bilməz.");

        if (!file.IsImage() || !await file.HasImageSignatureAsync())
            throw new BadRequestException("Yalnız .jpg, .jpeg, .png, .gif, .webp şəkilləri qəbul edilir.");

        // folderPath-i Cloudinary folder kimi istifadə edirik (məs: "uploads/employees")
        var folder = folderPath.Replace("\\", "/").Trim('/');

        using var stream = file.OpenReadStream();

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folder,
            UseFilename = false,
            UniqueFilename = true,
            Overwrite = false
        };

        var result = await _cloudinary.UploadAsync(uploadParams);

        if (result.Error != null)
            throw new InvalidOperationException($"Cloudinary upload error: {result.Error.Message}");

        // SecureUrl — HTTPS Cloudinary linki qaytarır
        return result.SecureUrl.ToString();
    }

    public async Task DeleteImageAsync(string url)
    {
        var publicId = GetPublicId(url);
        if (publicId is null)
            return;

        try
        {
            var result = await _cloudinary.DestroyAsync(new DeletionParams(publicId));
            if (result.Error is not null)
                _logger.LogWarning("Cloudinary delete failed for {PublicId}: {Error}", publicId, result.Error.Message);
        }
        catch (Exception exception)
        {
            // The database change is already committed; an orphaned file must not fail the request.
            _logger.LogWarning(exception, "Cloudinary delete failed for {PublicId}", publicId);
        }
    }

    // https://res.cloudinary.com/{cloud}/image/upload/v123/Folder/abc.jpg -> Folder/abc
    private static string? GetPublicId(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return null;

        var segments = uri.AbsolutePath.Split('/');
        var uploadIndex = Array.IndexOf(segments, "upload");
        if (uploadIndex < 0 || uploadIndex + 1 >= segments.Length)
            return null;

        var afterUpload = segments.Skip(uploadIndex + 1).ToArray();
        if (afterUpload[0].StartsWith('v') && long.TryParse(afterUpload[0][1..], out _))
            afterUpload = afterUpload.Skip(1).ToArray();

        return Path.ChangeExtension(string.Join("/", afterUpload), null).Replace("\\", "/");
    }
}
