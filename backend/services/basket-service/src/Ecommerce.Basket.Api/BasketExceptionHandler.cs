using Ecommerce.Basket.Application.Common;
using Ecommerce.Basket.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace Ecommerce.Basket.Api;

internal sealed class BasketExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<BasketExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            ProductUnavailableException => (StatusCodes.Status409Conflict, "Product unavailable"),
            BasketBusyException => (StatusCodes.Status409Conflict, "Basket is busy"),
            BasketDomainException => (StatusCodes.Status400BadRequest, "Basket rule violation"),
            CatalogUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Catalog unavailable"),
            RedisException => (StatusCodes.Status503ServiceUnavailable, "Basket storage unavailable"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "An unhandled basket error occurred.");
        }

        httpContext.Response.StatusCode = statusCode;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message
            },
            Exception = exception
        });
    }
}
