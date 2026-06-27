using Ecommerce.Inventory.Application.Items;
using Ecommerce.Inventory.Application.Reservations;
using MediatR;

namespace Ecommerce.Inventory.Api;

internal static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var inventory = endpoints.MapGroup("/api/inventory");

        inventory.MapGet("/products/{productId:guid}", async (
            Guid productId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new GetInventoryItemQuery(productId), cancellationToken)));

        var admin = inventory.MapGroup(string.Empty)
            .RequireAuthorization(policy => policy.RequireRole("Admin"));

        admin.MapPut("/products/{productId:guid}", async (
            Guid productId,
            SetStockRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(
                new SetStockCommand(productId, request.QuantityOnHand),
                cancellationToken)));

        admin.MapPost("/reservations", async (
            ReserveStockRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new ReserveStockCommand(
                request.OrderId,
                request.Lines.Select(line =>
                    new StockReservationLineRequest(line.ProductId, line.Quantity)).ToArray());
            var reservation = await sender.Send(command, cancellationToken);
            return Results.Created($"/api/inventory/reservations/{reservation.OrderId}", reservation);
        });

        admin.MapGet("/reservations/{orderId:guid}", async (
            Guid orderId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new GetReservationQuery(orderId), cancellationToken)));

        admin.MapPost("/reservations/{orderId:guid}/release", async (
            Guid orderId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new ReleaseStockCommand(orderId), cancellationToken)));

        admin.MapPost("/reservations/{orderId:guid}/commit", async (
            Guid orderId,
            ISender sender,
            CancellationToken cancellationToken) =>
            Results.Ok(await sender.Send(new CommitStockCommand(orderId), cancellationToken)));

        return endpoints;
    }

    private sealed record SetStockRequest(int QuantityOnHand);
    private sealed record ReserveStockLineRequest(Guid ProductId, int Quantity);
    private sealed record ReserveStockRequest(Guid OrderId, IReadOnlyCollection<ReserveStockLineRequest> Lines);
}
