using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Configuration;
using Xunit;

namespace Ecommerce.ApiGateway.Tests;

public sealed class GatewayTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public GatewayTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task Health_is_public_and_returns_correlation_id()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Correlation-ID"));
    }

    [Fact]
    public async Task Protected_route_rejects_anonymous_request_before_proxying()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var response = await client.GetAsync("/api/basket", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public void Configuration_contains_all_service_routes()
    {
        var config = _factory.Services.GetRequiredService<IProxyConfigProvider>().GetConfig();
        Assert.Equal(9, config.Routes.Count);
        Assert.Equal(8, config.Clusters.Count);
    }
}
