using Serilog.Context;

namespace ContextPilot.API.Middleware;

/// <summary>
/// Adds an ID to every log line of a request and to its response. Uses the ID of the caller if there is a valid one
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[CorrelationIdHeader].ToString();
        if (correlationId.Length is 0 or > 64 || !correlationId.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_'))
        {
            correlationId = Guid.NewGuid().ToString();
        }

        context.Response.Headers[CorrelationIdHeader] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}
