using MediaDelivery.Api.Infrastructure;
using MediaDelivery.Api.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace MediaDelivery.Tests;

public class ProviderSmokeTests
{
    [Fact]
    public async Task Provider_ServesOriginFixture()
    {
        var provider = new MediaContentProvider(FixturePaths(), NullLogger<MediaContentProvider>.Instance);

        using var stream = await provider.OpenAsync("demo", null);

        Assert.NotNull(stream);
        Assert.Equal("origin demo media", new StreamReader(stream).ReadToEnd().Trim());
    }

    [Fact]
    public async Task Provider_ServesEdgeFixtureAndReturnsNullForUnknownMedia()
    {
        var provider = new MediaContentProvider(FixturePaths(), NullLogger<MediaContentProvider>.Instance);
        var edge = new EdgeNode { Name = "edge-eu-1" };

        using var stream = await provider.OpenAsync("edge-demo", edge);

        Assert.Equal("edge demo media", new StreamReader(stream!).ReadToEnd().Trim());
        Assert.Null(await provider.OpenAsync("missing", edge));
    }

    internal static MediaPaths FixturePaths()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "sample-data")))
            dir = dir.Parent;

        var root = Path.Combine(dir!.FullName, "sample-data");
        return new MediaPaths(Path.Combine(root, "origin"), Path.Combine(root, "edges"));
    }
}
