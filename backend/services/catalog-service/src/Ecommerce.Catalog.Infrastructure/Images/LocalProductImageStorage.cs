using Ecommerce.Catalog.Application.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Ecommerce.Catalog.Infrastructure.Images;

internal sealed class LocalProductImageStorage : IProductImageStorage
{
    private static readonly IReadOnlyDictionary<string, string> ExtensionsByContentType =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/webp"] = ".webp"
        };

    private readonly ImageStorageOptions _options;
    private readonly string _rootPath;

    public LocalProductImageStorage(IOptions<ImageStorageOptions> options, IHostEnvironment environment)
    {
        _options = options.Value;
        _rootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, _options.RootPath));
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        if (!ExtensionsByContentType.TryGetValue(contentType, out var extension))
        {
            throw new InvalidOperationException("Only JPEG, PNG, and WebP images are supported.");
        }

        await ValidateSignatureAsync(content, contentType, cancellationToken);

        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var destination = Path.Combine(_rootPath, storedFileName);
        await using var file = new FileStream(
            destination,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            FileOptions.Asynchronous);
        await content.CopyToAsync(file, cancellationToken);

        return $"{_options.PublicBasePath.TrimEnd('/')}/{storedFileName}";
    }

    public Task DeleteAsync(string imageUrl, CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(imageUrl);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Task.CompletedTask;
        }

        var filePath = Path.GetFullPath(Path.Combine(_rootPath, fileName));
        if (!string.Equals(Path.GetDirectoryName(filePath), _rootPath, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The image path is outside the configured catalog storage.");
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        if (File.Exists(filePath))
        {
            throw new IOException($"Catalog image '{fileName}' could not be deleted.");
        }

        return Task.CompletedTask;
    }

    private static async Task ValidateSignatureAsync(
        Stream content,
        string contentType,
        CancellationToken cancellationToken)
    {
        if (!content.CanSeek)
        {
            throw new InvalidOperationException("The uploaded image stream must be seekable.");
        }

        var signature = new byte[12];
        var bytesRead = await content.ReadAsync(signature, cancellationToken);
        content.Position = 0;

        var isValid = contentType.ToLowerInvariant() switch
        {
            "image/jpeg" => bytesRead >= 3 && signature[0] == 0xFF && signature[1] == 0xD8 && signature[2] == 0xFF,
            "image/png" => bytesRead >= 8 && signature.AsSpan(0, 8).SequenceEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            "image/webp" => bytesRead >= 12 &&
                            signature.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                            signature.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };

        if (!isValid)
        {
            throw new InvalidOperationException("The file content does not match its declared image type.");
        }
    }
}
