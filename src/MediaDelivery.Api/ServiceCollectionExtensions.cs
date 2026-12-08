using MediaDelivery.Api.Infrastructure;
using MediaDelivery.Api.Models;
using MediaDelivery.Api.Services;

namespace MediaDelivery.Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMediaDelivery(this IServiceCollection services, string sampleDataRoot)
    {
        services.AddSingleton<IReadOnlyList<EdgeNode>>(
        [
            new EdgeNode { Name = "edge-eu-1", BaseUrl = "http://localhost:9001" },
            new EdgeNode { Name = "edge-us-1", BaseUrl = "http://localhost:9002" },
        ]);
        services.AddSingleton(new MediaPaths(
            Path.Combine(sampleDataRoot, "origin"),
            Path.Combine(sampleDataRoot, "edges")));
        services.AddSingleton<EdgeSelector>();
        services.AddSingleton<IMediaContentProvider, MediaContentProvider>();
        services.AddTransient<MediaService>();
        return services;
    }
}
