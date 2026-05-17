namespace Lab4.Task4;

public sealed class ImageElement
{
    private readonly IEnumerable<IImageLoadingStrategy> _strategies;

    public ImageElement(string href, IEnumerable<IImageLoadingStrategy> strategies)
    {
        Href = href;
        _strategies = strategies;
    }

    public string Href { get; }

    public byte[]? Content { get; private set; }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        var strategy = _strategies.FirstOrDefault(imageLoadingStrategy => imageLoadingStrategy.CanHandle(Href));
        if (strategy is null)
        {
            throw new InvalidOperationException($"No strategy can handle {Href}.");
        }

        Content = await strategy.LoadAsync(Href, cancellationToken);
    }
}