using System.Security.Claims;
using Ecommerce.Payment.Application.Payments;
using MediatR;

namespace Ecommerce.Payment.Api;
public static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/payments").RequireAuthorization();
        group.MapGet("/{orderId:guid}", GetAsync); group.MapPost("/{orderId:guid}/complete", CompleteAsync); group.MapPost("/{orderId:guid}/fail", FailAsync); return endpoints;
    }
    private static async Task<IResult> GetAsync(Guid orderId, ClaimsPrincipal user, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new GetPaymentQuery(orderId, CustomerId(user)), token));
    private static async Task<IResult> CompleteAsync(Guid orderId, ClaimsPrincipal user, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new CompletePaymentCommand(orderId, CustomerId(user), true, null), token));
    private static async Task<IResult> FailAsync(Guid orderId, FailPaymentRequest request, ClaimsPrincipal user, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new CompletePaymentCommand(orderId, CustomerId(user), false, request.Reason), token));
    private static Guid CustomerId(ClaimsPrincipal user) => Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : throw new UnauthorizedAccessException();
}
public sealed record FailPaymentRequest(string Reason);
