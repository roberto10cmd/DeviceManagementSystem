using System.Net;
using System.Text.Json;

namespace DeviceManagement.Api.Middleware;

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
        catch (Exceptions.NotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found: {Message}", ex.Message);
            await WriteErrorResponse(context, HttpStatusCode.NotFound, new
            {
                status = 404,
                error = "Not Found",
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Bad request: {Message}", ex.Message);
            await WriteErrorResponse(context, HttpStatusCode.BadRequest, new
            {
                status = 400,
                error = "Bad Request",
                message = ex.Message
            });
        }
        catch (Exceptions.ForbiddenException ex)
        {
            _logger.LogWarning(ex, "Forbidden request: {Message}", ex.Message);
            await WriteErrorResponse(context, HttpStatusCode.Forbidden, new
            {
                status = 403,
                error = "Forbidden",
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteErrorResponse(context, HttpStatusCode.InternalServerError, new
            {
                status = 500,
                error = "Internal Server Error",
                message = "An unexpected error occurred."
            });
        }
    }

    private static async Task WriteErrorResponse(HttpContext context, HttpStatusCode statusCode, object body)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
