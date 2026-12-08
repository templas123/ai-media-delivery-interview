using MediaDelivery.Api.Infrastructure;
using MediaDelivery.Api.Models;
using MediaDelivery.Api.Services;

namespace MediaDelivery.Tests;

public class MediaServiceTests
{
    private static readonly EdgeNode Edge = new() { Name = "edge-1", BaseUrl = "http://localhost:9001" };

    [Fact]
    public async Task EdgeHasMedia_ReturnsEdgeContent()
    {
        var provider = new FakeProvider(edgeContent: [1, 2, 3], originContent: [9]);
        var service = new MediaService([Edge], new EdgeSelector(), provider);

        var result = await service.GetMedia("demo");

        Assert.Equal(new byte[] { 1, 2, 3 }, Read(result));
    }

    [Fact]
    public async Task EdgeLacksMedia_ReturnsOriginContent()
    {
        var provider = new FakeProvider(edgeContent: null, originContent: [4, 5, 6]);
        var service = new MediaService([Edge], new EdgeSelector(), provider);

        var result = await service.GetMedia("demo");

        Assert.Equal(new byte[] { 4, 5, 6 }, Read(result));
    }

    [Fact]
    public async Task NeitherHasMedia_ReturnsNull()
    {
        var service = new MediaService([Edge], new EdgeSelector(), new FakeProvider(null, null));

        Assert.Null(await service.GetMedia("missing"));
    }

    private static byte[] Read(Stream? stream)
    {
        using var memory = new MemoryStream();
        stream!.CopyTo(memory);
        return memory.ToArray();
    }

    private sealed class FakeProvider(byte[]? edgeContent, byte[]? originContent) : IMediaContentProvider
    {
        public Task<Stream?> OpenAsync(string mediaId, EdgeNode? edge, CancellationToken cancellationToken = default)
        {
            var content = edge is not null && edgeContent is not null ? edgeContent : originContent;
            return Task.FromResult<Stream?>(content is null ? null : new MemoryStream(content));
        }
    }
}
