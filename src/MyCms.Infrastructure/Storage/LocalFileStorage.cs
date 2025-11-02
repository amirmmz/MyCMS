using MyCms.Application.Common;

namespace MyCms.Infrastructure.Storage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;        // مسیر فیزیکی ریشه‌ی مدیا، مثلا: c:\projects\cms\media
    private readonly string _requestPath; // مسیر مجازی سرو: "/media"

    private static readonly HashSet<string> _allowedExt = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    public LocalFileStorage(string rootPhysicalPath, string requestPath = "/media")
    {
        _root = rootPhysicalPath;
        _requestPath = requestPath.StartsWith('/') ? requestPath : "/" + requestPath;
        Directory.CreateDirectory(_root);
    }

    public async Task<FileUploadResult> SaveAsync(Stream content, string fileName, string contentType, string subfolder, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(ext) || !_allowedExt.Contains(ext))
            throw new InvalidOperationException("پسوند فایل مجاز نیست. فرمت‌های مجاز: jpg, jpeg, png, webp, gif");

        // ساخت مسیر: subfolder/yyyy/MM
        var now = DateTimeOffset.UtcNow;
        var rel = Path.Combine(subfolder, now.Year.ToString(), now.Month.ToString("00"));
        var dir = Path.Combine(_root, rel);
        Directory.CreateDirectory(dir);

        // نام یکتا
        var safeName = $"{Guid.NewGuid():N}{ext.ToLower()}";
        var fullPath = Path.Combine(dir, safeName);

        // ذخیره امن
        using (var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await content.CopyToAsync(fs, ct);
            await fs.FlushAsync(ct);
        }

        var relativePath = Path.Combine(rel, safeName).Replace('\\', '/');
        var url = $"{_requestPath}/{relativePath}".Replace("//", "/");

        var fi = new FileInfo(fullPath);
        return new FileUploadResult { Url = url, RelativePath = relativePath, FileName = safeName, Size = fi.Length };
    }
}
