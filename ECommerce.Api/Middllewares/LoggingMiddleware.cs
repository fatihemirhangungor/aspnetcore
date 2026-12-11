namespace ECommerce.Api.Middlewares;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;

    public LoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ILogger<LoggingMiddleware> logger)
    {
        logger.LogInformation("1. Http isteği, loglama işlemine geldi.");
        await _next(context);
        logger.LogInformation("5. Response oluştu: {Method} {Path} {StatusCode}", context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
}