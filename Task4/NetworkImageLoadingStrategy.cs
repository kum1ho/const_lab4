namespace Lab4.Task4;

public sealed class NetworkImageLoadingStrategy : IImageLoadingStrategy
{
    private readonly HttpClient _httpClient;

    public NetworkImageLoadingStrategy(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public bool CanHandle(string href)
    {
        return Uri.TryCreate(href, UriKind.Absolute, out var uri)
            && (uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
                || uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<byte[]> LoadAsync(string href, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetByteArrayAsync(href, cancellationToken);
    }
}