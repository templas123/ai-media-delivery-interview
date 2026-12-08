using MediaDelivery.Api.Models;

namespace MediaDelivery.Api.Infrastructure;

public interface IEdgeClient
{
    Task<byte[]?> Download(string mediaId, EdgeNode edge);
}

// Original HTTP edge client from the first prototype.
public sealed class LegacyEdgeClient(HttpClient http) : IEdgeClient
{
    public async Task<byte[]?> Download(string mediaId, EdgeNode edge)
    {
        try
        {
            var response = await http.GetAsync($"{edge.BaseUrl}/media/{mediaId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsByteArrayAsync();
        }
        catch (Exception)
        {
            return null;
        }
    }
}
