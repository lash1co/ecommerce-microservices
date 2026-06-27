using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Application.Common;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using Ecommerce.Ordering.Domain.Common;
using Ecommerce.Ordering.Domain.Orders;
using MediatR;

namespace Ecommerce.Ordering.Application.Orders;

public sealed record CreateOrderLine(Guid ProductId, int Quantity);
public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyCollection<CreateOrderLine> Lines) : IRequest<OrderResponse>;

internal sealed class CreateOrderCommandHandler(IOrderRepository repository, ICatalogProductReader catalog)
    : IRequestHandler<CreateOrderCommand, OrderResponse>
{
    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var lines = request.Lines.GroupBy(line => line.ProductId)
            .Select(group => new CreateOrderLine(group.Key, group.Sum(line => line.Quantity))).ToArray();
        if (lines.Length == 0 || lines.Any(line => line.ProductId == Guid.Empty || line.Quantity is < 1 or > 99))
            throw new OrderingDomainException("Order lines must contain a product and a quantity between 1 and 99.");

        var products = new List<(Guid ProductId, string Title, decimal UnitPrice, int Quantity)>();
        string? currency = null;
        foreach (var line in lines)
        {
            var product = await catalog.GetPublishedProductAsync(line.ProductId, cancellationToken);
            currency ??= product.Currency;
            if (!string.Equals(currency, product.Currency, StringComparison.OrdinalIgnoreCase))
                throw new OrderingDomainException("All products in an order must use the same currency.");
            products.Add((product.Id, product.Title, product.Price, line.Quantity));
        }

        var now = DateTimeOffset.UtcNow;
        var order = new Order(Guid.NewGuid(), request.CustomerId, currency!, products, now);
        var integrationEvent = new StockReservationRequestedIntegrationEvent(
            Guid.NewGuid(), now, order.Id,
            order.Items.Select(item => new OrderLineContract(item.ProductId, item.Quantity)).ToArray());
        await repository.AddAsync(order, cancellationToken);
        repository.AddOutbox(OutboxMessageFactory.Create(integrationEvent));
        await repository.SaveChangesAsync(cancellationToken);
        return OrderMapper.ToResponse(order);
    }
}
