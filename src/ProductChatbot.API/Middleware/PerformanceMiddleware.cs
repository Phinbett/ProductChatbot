using System.Diagnostics;

namespace ProductChatbot.API.Middleware;

public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMiddleware> _logger;
    private const int SlowThresholdMs = 500;

    public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Response-Time-ms"] = sw.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        await _next(context);
        sw.Stop();

        var elapsed = sw.ElapsedMilliseconds;
        if (elapsed > SlowThresholdMs)
            _logger.LogWarning("Slow request {Path} took {Elapsed}ms", context.Request.Path, elapsed);
        else
            _logger.LogDebug("{Path} took {Elapsed}ms", context.Request.Path, elapsed);
    }
}
