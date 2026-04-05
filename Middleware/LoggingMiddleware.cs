namespace InventoryHub.Middleware;

// Activity 2: Middleware de logging para depurar problemas de integración
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var start = DateTime.UtcNow;

        _logger.LogInformation("[REQUEST]  {Method} {Path}{Query}",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString);

        await _next(context);

        var ms = (DateTime.UtcNow - start).TotalMilliseconds;

        _logger.LogInformation("[RESPONSE] {Method} {Path} -> {Status} ({Ms:F0}ms)",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            ms);
    }
}
