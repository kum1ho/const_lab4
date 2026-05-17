namespace Lab4.Task4;

public interface IImageLoadingStrategy
{
    bool CanHandle(string href);

    Task<byte[]> LoadAsync(string href, CancellationToken cancellationToken = default);
}