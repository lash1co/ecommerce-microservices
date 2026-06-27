using Microsoft.AspNetCore.Diagnostics;
namespace Ecommerce.Payment.Api;
internal sealed class PaymentExceptionHandler(IProblemDetailsService details) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var status = exception is KeyNotFoundException ? 404 : exception is ArgumentException or InvalidOperationException ? 409 : 500; context.Response.StatusCode = status;
        return await details.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = new() { Status = status, Title = status == 500 ? "Unexpected server error." : exception.Message } });
    }
}
