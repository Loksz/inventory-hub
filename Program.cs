using InventoryHub.Middleware;
using InventoryHub.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IInventoryService, InventoryService>();

// Activity 4: Caché de respuestas para optimizar rendimiento
builder.Services.AddResponseCaching();

// Activity 1: CORS para permitir comunicación front-end → back-end
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Activity 2: Middleware global de manejo de errores (primero en la cadena)
app.UseMiddleware<ErrorHandlingMiddleware>();

// Activity 2: Middleware de logging para depurar integración
app.UseMiddleware<LoggingMiddleware>();

app.UseCors("FrontendPolicy");
app.UseResponseCaching();
app.UseStaticFiles();
app.MapControllers();

// Redirigir la raíz al frontend
app.MapFallbackToFile("index.html");

app.Run();
