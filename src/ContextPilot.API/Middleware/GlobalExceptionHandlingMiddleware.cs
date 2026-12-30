using ContextPilot.Core.Interfaces;

namespace ContextPilot.API.Middleware;

/// <summary>
/// Turns exceptions into responses, without giving internal details to the caller
/// </summary>
public class GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("The caller cancelled the request");
        }
        catch (ChatModelException exception)
        {
            logger.LogError(exception, "The model gave no answer");
            await WriteAsync(context, StatusCodes.Status503ServiceUnavailable, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception");
            await WriteAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    private static Task WriteAsync(HttpContext context, int status, string detail) =>
        Results.Problem(detail, statusCode: status).ExecuteAsync(context);
}
