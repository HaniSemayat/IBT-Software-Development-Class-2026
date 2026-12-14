using System.Text.RegularExpressions;

namespace AddisEats.Api.Services.Uploads;

public static class UploadLimits
{
    public const long MaxFileBytes = 5 * 1024 * 1024;
    public const long MaxRequestBytes = MaxFileBytes + (64 * 1024);
}

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct);
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct);
    Task DeleteAsync(string storedName, CancellationToken ct);
    Task<int> DeleteOrphansAsync(
        IReadOnlySet<string> referencedNames,
        DateTime olderThanUtc,
        CancellationToken ct);
}

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;
    private static readonly Regex SafeName = new(
        @"^[0-9a-fA-F]{32}\.(jpg|jpeg|png|webp)$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public LocalFileStorage(IConfiguration configuration)
    {
        var configured = configuration["Uploads:Directory"];

        _root = !string.IsNullOrWhiteSpace(configured)
            ? Path.GetFullPath(configured)
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AddisEats",
                "uploads");

        Directory.CreateDirectory(_root);
    }

    private string Resolve(string storedName)
    {
        if (string.IsNullOrWhiteSpace(storedName) ||
            !SafeName.IsMatch(storedName))
            throw new ArgumentException("Invalid stored file name.");

        var fullPath = Path.GetFullPath(Path.Combine(_root, storedName));
        var relative = Path.GetRelativePath(_root, fullPath);

        if (relative.StartsWith("..", StringComparison.Ordinal) ||
            Path.IsPathRooted(relative))
            throw new ArgumentException("Invalid storage path.");

        return fullPath;
    }

    public async Task<string> SaveAsync(
        Stream content, string storedName, CancellationToken ct)
    {
        var path = Resolve(storedName);

        await using var output = new FileStream(
            path,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            FileOptions.Asynchronous);

        await content.CopyToAsync(output, ct);
        return storedName;
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var path = Resolve(storedName);

        if (!File.Exists(path))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            FileOptions.Asynchronous);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var path = Resolve(storedName);

        if (File.Exists(path))
            File.Delete(path);

        return Task.CompletedTask;
    }

    public Task<int> DeleteOrphansAsync(
        IReadOnlySet<string> referencedNames,
        DateTime olderThanUtc,
        CancellationToken ct)
    {
        var deleted = 0;

        foreach (var path in Directory.EnumerateFiles(_root))
        {
            ct.ThrowIfCancellationRequested();

            var storedName = Path.GetFileName(path);

            if (!SafeName.IsMatch(storedName))
                continue;

            if (referencedNames.Contains(storedName))
                continue;

            var lastWriteUtc = File.GetLastWriteTimeUtc(path);

            if (lastWriteUtc >= olderThanUtc)
                continue;

            File.Delete(path);
            deleted++;
        }

        return Task.FromResult(deleted);
    }
}

public sealed record ValidatedImage(
    string Extension,
    string ContentType,
    string OriginalName);

public static class ImageUploadValidator
{
    private static readonly Dictionary<string, string> Allowed = new(
        StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp"
    };

    public static async Task<(ValidatedImage? Image, string? ErrorCode, string? Message)>
        ValidateAsync(IFormFile? file, CancellationToken ct)
    {
        if (file is null)
            return (null, "FILE_REQUIRED", "An image file is required.");

        if (file.Length == 0)
            return (null, "FILE_EMPTY", "The uploaded file is empty.");

        if (file.Length > UploadLimits.MaxFileBytes)
            return (null, "FILE_TOO_LARGE", "The image must not exceed 5 MB.");

        var originalName = Path.GetFileName(file.FileName ?? "");
        var extension = Path.GetExtension(originalName);

        if (string.IsNullOrWhiteSpace(extension) ||
            !Allowed.TryGetValue(extension, out var expectedContentType))
        {
            return (null, "FILE_EXTENSION_INVALID",
                "Only JPG, JPEG, PNG, and WEBP images are allowed.");
        }

        if (!string.Equals(
            file.ContentType,
            expectedContentType,
            StringComparison.OrdinalIgnoreCase))
        {
            return (null, "FILE_CONTENT_TYPE_INVALID",
                "The declared content type does not match the file extension.");
        }

        await using var stream = file.OpenReadStream();

        var header = new byte[12];
        var count = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);

        bool validSignature = extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" =>
                count >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            ".png" =>
                count >= 8 &&
                header.Take(8).SequenceEqual(
                    new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),

            ".webp" =>
                count >= 12 &&
                header[0] == (byte)'R' &&
                header[1] == (byte)'I' &&
                header[2] == (byte)'F' &&
                header[3] == (byte)'F' &&
                header[8] == (byte)'W' &&
                header[9] == (byte)'E' &&
                header[10] == (byte)'B' &&
                header[11] == (byte)'P',

            _ => false
        };

        if (!validSignature)
            return (null, "FILE_SIGNATURE_INVALID",
                "The file contents do not match the declared image format.");

        return (
            new ValidatedImage(
                extension.ToLowerInvariant(),
                expectedContentType,
                originalName.Length > 180
                    ? originalName[..180]
                    : originalName),
            null,
            null);
    }

    public static string ContentTypeFromStoredName(string storedName)
    {
        var extension = Path.GetExtension(storedName);

        return Allowed.TryGetValue(extension, out var contentType)
            ? contentType
            : "application/octet-stream";
    }
}

public sealed class ImageUploadForm
{
    public IFormFile? File { get; set; }
    public string? Caption { get; set; }
}

