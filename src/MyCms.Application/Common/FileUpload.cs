namespace MyCms.Application.Common;

public sealed class FileUploadResult
{
    public required string Url { get; init; }       // مثل /media/products/2025/09/abc.jpg
    public required string RelativePath { get; init; } // products/2025/09/abc.jpg
    public required string FileName { get; init; }  // abc.jpg
    public long Size { get; init; }
}

public interface IFileStorage
{
    Task<FileUploadResult> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        string subfolder,                 // مثل "products" یا "posts"
        CancellationToken ct = default);
}
