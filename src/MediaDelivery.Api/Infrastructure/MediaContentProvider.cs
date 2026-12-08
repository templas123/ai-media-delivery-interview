using MediaDelivery.Api.Models;
using MediaDelivery.Api.Runtime;

namespace MediaDelivery.Api.Infrastructure;

public sealed class MediaContentProvider : IMediaContentProvider
{
    private readonly MediaRuntime _runtime;
    private readonly ILogger<MediaContentProvider> _logger;

    public MediaContentProvider(MediaPaths paths, ILogger<MediaContentProvider> logger)
    {
        _logger = logger;
        _runtime = new MediaRuntime(paths.OriginRoot, paths.EdgeRoot);
    }

    public Task<Stream?> OpenAsync(string mediaId, EdgeNode? edge, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.Run(() => Open(mediaId, edge?.Name));
    }

    private Stream? Open(string mediaId, string? edgeName)
    {
        var status = _runtime.Open(mediaId, edgeName, out var handle);
        if (status == MediaRuntime.Ok)
            return new RuntimeMediaStream(_runtime, handle);

        if (status == MediaRuntime.IoError)
            _logger.LogWarning("Media request failed");

        return null;
    }
}

public sealed record MediaPaths(string OriginRoot, string EdgeRoot);
