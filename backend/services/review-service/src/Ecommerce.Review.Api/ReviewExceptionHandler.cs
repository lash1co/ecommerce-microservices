using Ecommerce.Review.Application.Common;
using Ecommerce.Review.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace Ecommerce.Review.Api;
internal sealed class ReviewExceptionHandler(IProblemDetailsService details) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        var status = exception switch { ReviewNotAllowedException => 409, ReviewDomainException => 400, _ => 500 }; context.Response.StatusCode = status;
        return await details.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = new() { Status = status, Title = status == 500 ? "Unexpected server error." : exception.Message } });
    }
}
