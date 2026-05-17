namespace Lab4.Task4;

public sealed class FileSystemImageLoadingStrategy : IImageLoadingStrategy
{
    public bool CanHandle(string href)
    {
        return Uri.TryCreate(href, UriKind.Absolute, out var uri) && uri.Scheme.Equals(Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase);
    }

    public Task<byte[]> LoadAsync(string href, CancellationToken cancellationToken = default)
    {
        var path = Uri.UnescapeDataString(new Uri(href).LocalPath);
        return File.ReadAllBytesAsync(path, cancellationToken);
    }
}