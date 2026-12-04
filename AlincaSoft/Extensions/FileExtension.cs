namespace AlincaSoftApi.Extensions;

public static class FileExtension
{
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    public static bool IsImage(this IFormFile file) =>
        ImageExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant());

    /// <summary>The extension is client-controlled, so the file content is checked as well.</summary>
    public static async Task<bool> HasImageSignatureAsync(this IFormFile file)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        return IsImageHeader(header.AsSpan(0, read));
    }

    private static bool IsImageHeader(ReadOnlySpan<byte> bytes) =>
        bytes.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }) ||
        bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }) ||
        bytes.StartsWith("GIF8"u8) ||
        (bytes.Length >= 12 && bytes[..4].SequenceEqual("RIFF"u8) && bytes[8..12].SequenceEqual("WEBP"u8));
}
