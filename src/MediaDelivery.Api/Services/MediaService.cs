using MediaDelivery.Api.Infrastructure;
using MediaDelivery.Api.Models;

namespace MediaDelivery.Api.Services;

public sealed class MediaService(
    IReadOnlyList<EdgeNode> edges,
    EdgeSelector selector,
    IMediaContentProvider provider)
{
    public async Task<Stream?> GetMedia(string id, CancellationToken cancellationToken = default)
    {
        var edge = selector.Select(edges);
        return await provider.OpenAsync(id, edge, cancellationToken);
    }
}
