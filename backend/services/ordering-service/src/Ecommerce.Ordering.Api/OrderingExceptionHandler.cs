using Ecommerce.Ordering.Application.Common;
using Ecommerce.Ordering.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace Ecommerce.Ordering.Api;

internal sealed class OrderingExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            OrderNotFoundException => StatusCodes.Status404NotFound,
            ProductUnavailableException => StatusCodes.Status409Conflict,
            OrderingDomainException => StatusCodes.Status409Conflict,
            CatalogUnavailableException => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };
        context.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new() { Status = status, Title = status == 500 ? "Unexpected server error." : exception.Message }
        });
    }
}
