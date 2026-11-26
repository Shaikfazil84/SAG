using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Serilog;

namespace Spery.MxS.SagCorrection.Server.Middleware
{
    /// <summary>
    /// Converts unhandled exceptions into a consistent ProblemDetails-style JSON payload
    /// (HTTP 500) and logs them. Keeps the Regulus/MATLAB failure surface predictable for clients.
    /// </summary>
    public sealed class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);
                await WriteProblem(context, ex);
            }
        }

        private static Task WriteProblem(HttpContext context, Exception ex)
        {
            if (context.Response.HasStarted)
                return Task.CompletedTask;

            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";

            var payload = new
            {
                type = "https://httpstatuses.com/500",
                title = "An unexpected error occurred while processing the request.",
                status = (int)HttpStatusCode.InternalServerError,
                detail = ex.Message,
            };

            return context.Response.WriteAsync(JsonConvert.SerializeObject(payload));
        }
    }
}
