using System.Text.Json;
using InventoryHub.DTOs;

namespace InventoryHub.Middleware;

// Activity 2: Middleware global de manejo de errores para respuestas JSON consistentes
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var response = ApiResponse<object>.Fail("Ocurrió un error interno. Intente más tarde.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
