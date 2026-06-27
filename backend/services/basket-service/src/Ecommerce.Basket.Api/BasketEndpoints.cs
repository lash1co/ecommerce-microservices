using System.Security.Claims;
using Ecommerce.Basket.Application.Baskets;
using MediatR;

namespace Ecommerce.Basket.Api;

internal static class BasketEndpoints
{
    public static IEndpointRouteBuilder MapBasketEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var basket = endpoints.MapGroup("/api/basket").RequireAuthorization();

        basket.MapGet(string.Empty, async (
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var customerId))
            {
                return Results.Unauthorized();
            }

            return Results.Ok(await sender.Send(new GetBasketQuery(customerId), cancellationToken));
        });

        basket.MapPost("/items", async (
            AddBasketItemRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var customerId))
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(
                new AddBasketItemCommand(customerId, request.ProductId, request.Quantity),
                cancellationToken);
            return Results.Ok(result);
        });

        basket.MapPut("/items/{productId:guid}", async (
            Guid productId,
            UpdateBasketItemRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var customerId))
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(
                new UpdateBasketItemCommand(customerId, productId, request.Quantity),
                cancellationToken);
            return Results.Ok(result);
        });

        basket.MapDelete("/items/{productId:guid}", async (
            Guid productId,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var customerId))
            {
                return Results.Unauthorized();
            }

            return Results.Ok(await sender.Send(
                new RemoveBasketItemCommand(customerId, productId),
                cancellationToken));
        });

        basket.MapDelete(string.Empty, async (
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var customerId))
            {
                return Results.Unauthorized();
            }

            await sender.Send(new ClearBasketCommand(customerId), cancellationToken);
            return Results.NoContent();
        });

        return endpoints;
    }

    private static bool TryGetCustomerId(ClaimsPrincipal user, out Guid customerId)
    {
        return Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out customerId);
    }

    private sealed record AddBasketItemRequest(Guid ProductId, int Quantity);
    private sealed record UpdateBasketItemRequest(int Quantity);
}
