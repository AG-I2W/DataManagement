using Microsoft.Extensions.Options;
using System.IO;

namespace DataManagement.Desktop.Services.Implementations;

public class ImageService : IImageService
{
    private readonly DataSettings _dataSettings;
    private readonly string[] _supportedFormats;

    public ImageService(IOptions<DataSettings> dataSettings)
    {
        _dataSettings = dataSettings.Value;
        _supportedFormats = _dataSettings.SupportedImageFormats;
    }

    public async Task<byte[]> ResizeImageAsync(byte[] imageData, int maxWidth, int maxHeight)
    {
        // This is a simplified implementation
        // In a real application, you would use a library like ImageSharp or System.Drawing
        await Task.CompletedTask;
        return imageData; // Placeholder - implement actual image resizing
    }

    public async Task<byte[]> CreateThumbnailAsync(byte[] imageData, int size = 150)
    {
        return await ResizeImageAsync(imageData, size, size);
    }

    public bool IsValidImageFormat(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return false;

        var extension = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();
        return Array.Exists(_supportedFormats, format => format.Equals(extension, StringComparison.OrdinalIgnoreCase));
    }

    public string GetImageMimeType(string fileName)
    {
        var extension = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();
        return extension switch
        {
            "jpg" => "image/jpeg",
            "jpeg" => "image/jpeg",
            "png" => "image/png",
            "bmp" => "image/bmp",
            "gif" => "image/gif",
            _ => "application/octet-stream"
        };
    }
}