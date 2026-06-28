using Microsoft.Extensions.Options;

namespace Ecommerce.ApiGateway;

public sealed class ServiceHealthOptions
{
    public const string SectionName = "ServiceHealth";
    public Dictionary<string, string> Endpoints { get; init; } = [];
}

public sealed record ServiceHealthResult(bool IsHealthy, DateTimeOffset CheckedOnUtc, IReadOnlyDictionary<string, string> Services);

public sealed class ServiceHealthProbe(HttpClient client, IOptions<ServiceHealthOptions> options)
{
    public async Task<ServiceHealthResult> CheckAsync(CancellationToken cancellationToken)
    {
        var checks = options.Value.Endpoints.Select(entry => CheckOneAsync(entry.Key, entry.Value, cancellationToken));
        var results = await Task.WhenAll(checks);
        var services = results.ToDictionary(result => result.Name, result => result.Status);
        return new ServiceHealthResult(services.Values.All(status => status == "healthy"), DateTimeOffset.UtcNow, services);
    }

    private async Task<(string Name, string Status)> CheckOneAsync(string name, string endpoint, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.GetAsync(endpoint, cancellationToken);
            return (name, response.IsSuccessStatusCode ? "healthy" : $"unhealthy:{(int)response.StatusCode}");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return (name, "unreachable");
        }
    }
}
