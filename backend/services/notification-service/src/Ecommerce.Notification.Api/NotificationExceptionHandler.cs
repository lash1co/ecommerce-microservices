using Microsoft.AspNetCore.Diagnostics;
namespace Ecommerce.Notification.Api;
internal sealed class NotificationExceptionHandler(IProblemDetailsService details) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        var status = exception is KeyNotFoundException ? 404 : 500; context.Response.StatusCode = status;
        return await details.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = new() { Status = status, Title = status == 500 ? "Unexpected server error." : exception.Message } });
    }
}
