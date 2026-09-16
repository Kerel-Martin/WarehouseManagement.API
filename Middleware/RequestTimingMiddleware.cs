using System.Diagnostics;

namespace WarehouseManagement.API.Middleware;

public sealed class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();

            context.Response.Headers["X-Response-Time-ms"] =
                stopwatch.ElapsedMilliseconds.ToString();

            return Task.CompletedTask;
        });

        await _next(context);
    }
}