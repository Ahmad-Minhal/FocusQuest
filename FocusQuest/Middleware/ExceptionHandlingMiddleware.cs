using System.Net;
using System.Text.Json;
using FocusQuest.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Middleware;

/// <summary>
/// Central error-handling middleware that converts domain, validation, and database
/// exceptions into clear, user-friendly responses without exposing sensitive details.
/// </summary>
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorType, friendlyMessage) = exception switch
        {
            ValidationException vex => (
                HttpStatusCode.BadRequest,
                "ValidationError",
                vex.Message
            ),
            RuleViolationException rex => (
                HttpStatusCode.UnprocessableEntity,
                rex.RuleCode,
                rex.Message
            ),
            RecordNotFoundException nfex => (
                HttpStatusCode.NotFound,
                "NotFound",
                nfex.Message
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Forbidden,
                "Forbidden",
                "You are not authorized to access this feature."
            ),
            DbUpdateException or SqliteException => (
                HttpStatusCode.ServiceUnavailable,
                "DatabaseError",
                "A database error occurred while saving your changes (the database may be busy). Please try again in a moment."
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                "ServerError",
                "An unexpected error occurred while processing your request. Please try again."
            )
        };

        _logger.LogError(exception, "Unhandled {ErrorType} ({StatusCode}) on {Path}: {Message}",
            errorType, (int)statusCode, context.Request.Path, exception.Message);

        if (context.Response.HasStarted)
        {
            return;
        }

        var isApiRequest = context.Request.Path.StartsWithSegments("/api")
            || context.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase)
            || string.Equals(context.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

        if (isApiRequest)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var payload = JsonSerializer.Serialize(new
            {
                status = (int)statusCode,
                error = errorType,
                message = friendlyMessage
            });

            await context.Response.WriteAsync(payload);
            return;
        }

        var encodedMessage = Uri.EscapeDataString(friendlyMessage);
        context.Response.Clear();
        context.Response.Redirect($"/Home/Error?statusCode={(int)statusCode}&message={encodedMessage}");
    }
}
