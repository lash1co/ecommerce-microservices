using System.Text;
using Ecommerce.BuildingBlocks.Messaging;
using RabbitMQ.Client;
using Xunit;

namespace Ecommerce.BuildingBlocks.Messaging.Tests;

public sealed class RabbitMqRetryPolicyTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2L, 2)]
    [InlineData("3", 3)]
    public void Reads_retry_count_from_supported_header_types(object value, int expected)
    {
        var header = value is string text ? Encoding.UTF8.GetBytes(text) : value;
        var properties = new BasicProperties
        {
            Headers = new Dictionary<string, object?> { ["x-retry-count"] = header },
        };

        Assert.Equal(expected, RabbitMqRetryPolicy.GetRetryCount(properties));
    }

    [Fact]
    public void Missing_retry_header_starts_at_zero()
    {
        Assert.Equal(0, RabbitMqRetryPolicy.GetRetryCount(new BasicProperties()));
    }
}
