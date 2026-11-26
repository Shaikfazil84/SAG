using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SDS.SurveyQC.DataProvider.Domain.Configuration;

/// <summary>
/// Configures Swagger options with API versioning
/// </summary>
public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureSwaggerOptions"/> class
    /// </summary>
    /// <param name="provider">The API version description provider</param>
    /// <param name="configuration">The configuration instance</param>
    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider, IConfiguration configuration)
    {
        _provider = provider;
        _configuration = configuration;
    }

    /// <summary>
    /// Configures the Swagger generation options
    /// </summary>
    /// <param name="options">The Swagger generation options</param>
    public void Configure(SwaggerGenOptions options)
    {
        // Generate Swagger doc for each API version
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = _configuration.GetValue<string>("Swagger:Title") ?? "SurveyQC API",
                Version = description.ApiVersion.ToString(),
                Description = _configuration.GetValue<string>("Swagger:Description") 
                    ?? "Survey QC API"
            });
        }
    }
}
