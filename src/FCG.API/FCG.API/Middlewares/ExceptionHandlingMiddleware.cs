using System.Net;
using System.Text.Json;
using KeyNotFoundException = System.Collections.Generic.KeyNotFoundException;
using ValidationException = FluentValidation.ValidationException;

namespace FCG.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                "Validation failed",
                validationException.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }).ToList()
            ),
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                exception.Message,
                null
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                exception.Message,
                null
            ),
            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                null
            ),
            ArgumentException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                null
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                "An internal server error occurred",
                null
            )
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            status = (int)statusCode,
            message,
            errors,
            timestamp = DateTime.UtcNow
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}