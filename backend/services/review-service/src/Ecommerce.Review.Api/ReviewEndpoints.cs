using System.Security.Claims;
using Ecommerce.Review.Application.Reviews;
using MediatR;

namespace Ecommerce.Review.Api;
public static class ReviewEndpoints
{
    public static IEndpointRouteBuilder MapReviewEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/reviews/products/{productId:guid}", async (Guid productId, int page, int pageSize, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new GetProductReviewsQuery(productId, page, pageSize), token)));
        var customer = endpoints.MapGroup("/api/reviews").RequireAuthorization();
        customer.MapPost("/", async (CreateReviewRequest request, ClaimsPrincipal user, ISender sender, CancellationToken token) =>
        {
            var result = await sender.Send(new CreateReviewCommand(CustomerId(user), request.OrderId, request.ProductId, request.Rating, request.Comment), token);
            return Results.Created($"/api/reviews/products/{result.ProductId}", result);
        });
        customer.MapGet("/me", async (ClaimsPrincipal user, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new GetCustomerReviewsQuery(CustomerId(user)), token)));
        return endpoints;
    }
    private static Guid CustomerId(ClaimsPrincipal user) => Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : throw new UnauthorizedAccessException();
}
public sealed record CreateReviewRequest(Guid OrderId, Guid ProductId, int Rating, string Comment);
