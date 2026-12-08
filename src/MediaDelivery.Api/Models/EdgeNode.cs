namespace MediaDelivery.Api.Models;

public sealed class EdgeNode
{
    public string Name { get; set; } = "";
    public string BaseUrl { get; set; } = "";
    public double CostPerGb { get; set; } = 1.0;
}
