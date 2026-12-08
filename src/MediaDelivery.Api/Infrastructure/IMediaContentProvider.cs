using MediaDelivery.Api.Models;

namespace MediaDelivery.Api.Infrastructure;

public interface IMediaContentProvider
{
    // edge == null means "origin only".
    Task<Stream?> OpenAsync(string mediaId, EdgeNode? edge, CancellationToken cancellationToken = default);
}
