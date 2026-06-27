using System.Security.Claims;
using Ecommerce.Ordering.Application.Orders;
using MediatR;

namespace Ecommerce.Ordering.Api;

public static class OrderingEndpoints
{
    public static IEndpointRouteBuilder MapOrderingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/orders").RequireAuthorization();
        group.MapPost("/", CreateAsync);
        group.MapGet("/", ListAsync);
        group.MapGet("/{orderId:guid}", GetAsync);
        group.MapPost("/{orderId:guid}/confirm-delivery", ConfirmDeliveryAsync);
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(CreateOrderRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new CreateOrderCommand(GetCustomerId(user), request.Items.Select(item => new CreateOrderLine(item.ProductId, item.Quantity)).ToArray()), cancellationToken);
        return Results.Created($"/api/orders/{response.Id}", response);
    }
    private static async Task<IResult> ListAsync(ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        Results.Ok(await sender.Send(new ListOrdersQuery(GetCustomerId(user)), cancellationToken));
    private static async Task<IResult> GetAsync(Guid orderId, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        Results.Ok(await sender.Send(new GetOrderQuery(orderId, GetCustomerId(user)), cancellationToken));
    private static async Task<IResult> ConfirmDeliveryAsync(Guid orderId, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        Results.Ok(await sender.Send(new ConfirmDeliveryCommand(orderId, GetCustomerId(user)), cancellationToken));
    private static Guid GetCustomerId(ClaimsPrincipal user) => Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var value)
        ? value : throw new UnauthorizedAccessException("Customer identity is missing.");
}

public sealed record CreateOrderRequest(IReadOnlyCollection<CreateOrderItemRequest> Items);
public sealed record CreateOrderItemRequest(Guid ProductId, int Quantity);
