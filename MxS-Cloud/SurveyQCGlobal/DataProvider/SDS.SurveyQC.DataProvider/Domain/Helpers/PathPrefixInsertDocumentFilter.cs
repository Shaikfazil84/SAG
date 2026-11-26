using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SDS.SurveyQC.DataProvider.Domain.Helpers;

/// <summary>
/// Adds path prefix to Swagger document based on environment variable
/// </summary>
public class PathPrefixInsertDocumentFilter : IDocumentFilter
{
    private readonly string? _pathPrefix;

    /// <summary>
    /// Initializes a new instance of the <see cref="PathPrefixInsertDocumentFilter"/> class
    /// </summary>
    /// <param name="configuration">The configuration instance</param>
    public PathPrefixInsertDocumentFilter(IConfiguration configuration)
    {
        _pathPrefix = Environment.GetEnvironmentVariable("SWAGGER_ROUTE_PREFIX");
    }

    /// <summary>
    /// Applies the path prefix to all paths in the Swagger document
    /// </summary>
    /// <param name="swaggerDoc">The Swagger document</param>
    /// <param name="context">The document filter context</param>
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (string.IsNullOrWhiteSpace(_pathPrefix))
            return;

        var paths = new OpenApiPaths();
        foreach (var path in swaggerDoc.Paths)
        {
            paths.Add($"{_pathPrefix}{path.Key}", path.Value);
        }

        swaggerDoc.Paths = paths;
    }
}
