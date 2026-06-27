using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Application.Common;
using MediatR;

namespace Ecommerce.Ordering.Application.Orders;

public sealed record GetOrderQuery(Guid OrderId, Guid CustomerId) : IRequest<OrderResponse>;
public sealed record ListOrdersQuery(Guid CustomerId) : IRequest<IReadOnlyCollection<OrderResponse>>;

internal sealed class GetOrderQueryHandler(IOrderRepository repository) : IRequestHandler<GetOrderQuery, OrderResponse>
{
    public async Task<OrderResponse> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await repository.GetAsync(request.OrderId, cancellationToken);
        if (order is null || order.CustomerId != request.CustomerId) throw new OrderNotFoundException("Order was not found.");
        return OrderMapper.ToResponse(order);
    }
}

internal sealed class ListOrdersQueryHandler(IOrderRepository repository)
    : IRequestHandler<ListOrdersQuery, IReadOnlyCollection<OrderResponse>>
{
    public async Task<IReadOnlyCollection<OrderResponse>> Handle(ListOrdersQuery request, CancellationToken cancellationToken) =>
        (await repository.ListByCustomerAsync(request.CustomerId, cancellationToken)).Select(OrderMapper.ToResponse).ToArray();
}
