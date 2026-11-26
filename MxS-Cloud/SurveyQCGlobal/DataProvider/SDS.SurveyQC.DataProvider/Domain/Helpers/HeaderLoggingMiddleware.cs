namespace SDS.SurveyQC.DataProvider.Domain.Helpers;

/// <summary>
/// Middleware for logging request headers
/// </summary>
public class HeaderLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<HeaderLoggingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="HeaderLoggingMiddleware"/> class
    /// </summary>
    /// <param name="next">The next middleware delegate</param>
    /// <param name="logger">The logger instance</param>
    public HeaderLoggingMiddleware(RequestDelegate next, ILogger<HeaderLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to log request headers
    /// </summary>
    /// <param name="context">The HTTP context</param>
    /// <returns>A task representing the asynchronous operation</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        // Skip logging for health check endpoints
        if (context.Request.Path.StartsWithSegments("/healthz") ||
            context.Request.Path.StartsWithSegments("/readyz"))
        {
            await _next(context);
            return;
        }

        // Log important headers
        var headers = new Dictionary<string, string>();

        if (context.Request.Headers.TryGetValue("x-api-version", out var apiVersion))
        {
            headers["x-api-version"] = apiVersion.ToString();
        }

        if (context.Request.Headers.TryGetValue("Content-Type", out var contentType))
        {
            headers["Content-Type"] = contentType.ToString();
        }

        _logger.LogDebug(
            "Request: {Method} {Path} | Headers: {Headers}",
            context.Request.Method,
            context.Request.Path,
            string.Join(", ", headers.Select(h => $"{h.Key}={h.Value}")));

        await _next(context);
    }
}
