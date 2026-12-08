using MediaDelivery.Api;
using MediaDelivery.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediaDelivery(builder.Configuration["SampleDataPath"] ?? FindSampleData());

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/media/{id}", async (string id, MediaService mediaService, CancellationToken cancellationToken) =>
{
    var content = await mediaService.GetMedia(id, cancellationToken);
    if (content is null)
        return Results.NotFound();

    return Results.Stream(content, "video/mp4", $"{id}.mp4");
});

app.Run();

static string FindSampleData()
{
    var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
    while (dir is not null)
    {
        var candidate = Path.Combine(dir.FullName, "sample-data");
        if (Directory.Exists(candidate))
            return candidate;
        dir = dir.Parent;
    }

    return Path.Combine(Directory.GetCurrentDirectory(), "sample-data");
}

public partial class Program;
