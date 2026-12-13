using System.Diagnostics;
using Microsoft.AspNetCore.Routing;
using Back.API.Configurations;

namespace Back.API.Middleware;

public sealed class OperationalTelemetryMiddleware(RequestDelegate next, OperationalRequestLogger telemetry)
{
    private readonly ILogger _logger = telemetry.Logger;

    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        var failed = false;
        try { await next(context); }
        catch { failed = true; throw; }
        finally
        {
            // O template não inclui GUIDs, e-mails, query strings ou valores do formulário.
            var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "unmatched";
            _logger.LogInformation("HTTP {Method} {Route} returned {StatusCode} in {ElapsedMs} ms",
                context.Request.Method, route, failed ? 500 : context.Response.StatusCode,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        }
    }
}
