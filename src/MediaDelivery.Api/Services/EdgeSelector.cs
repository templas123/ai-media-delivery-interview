using MediaDelivery.Api.Models;

namespace MediaDelivery.Api.Services;

public sealed class EdgeSelector
{
    public EdgeNode? Select(IReadOnlyList<EdgeNode> edges) => edges.Count == 0 ? null : edges[0];
}
