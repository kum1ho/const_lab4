using System.Net;

namespace Lab4.Task4;

public static class StrategyDemo
{
    public static void Run(TextWriter output)
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"lab4-image-{Guid.NewGuid():N}.bin");
        File.WriteAllBytes(tempFile, new byte[] { 1, 2, 3, 4, 5 });

        try
        {
            var fileImage = new ImageElement(
                new Uri(tempFile).AbsoluteUri,
                new IImageLoadingStrategy[]
                {
                    new FileSystemImageLoadingStrategy(),
                    new NetworkImageLoadingStrategy(new HttpClient(new FakeImageHandler(new byte[] { 9, 8, 7, 6 })))
                });

            fileImage.LoadAsync().GetAwaiter().GetResult();
            output.WriteLine($"File image loaded: {fileImage.Content?.Length} bytes");

            var networkImage = new ImageElement(
                "https://example.com/logo.png",
                new IImageLoadingStrategy[]
                {
                    new FileSystemImageLoadingStrategy(),
                    new NetworkImageLoadingStrategy(new HttpClient(new FakeImageHandler(new byte[] { 9, 8, 7, 6 })))
                });

            networkImage.LoadAsync().GetAwaiter().GetResult();
            output.WriteLine($"Network image loaded: {networkImage.Content?.Length} bytes");
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    private sealed class FakeImageHandler : HttpMessageHandler
    {
        private readonly byte[] _payload;

        public FakeImageHandler(byte[] payload)
        {
            _payload = payload;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(_payload)
            };

            return Task.FromResult(response);
        }
    }
}