namespace SDS.SurveyQC.DataProvider.Domain.Configuration;

/// <summary>
/// Swagger security definition configuration
/// </summary>
public class SwaggerSecurityDefinitionConfig
{
    /// <summary>
    /// Security definition ID
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Security type (Http, ApiKey, OAuth2, OpenIdConnect)
    /// </summary>
    public required string Type { get; set; }

    /// <summary>
    /// Security scheme
    /// </summary>
    public string? Scheme { get; set; }

    /// <summary>
    /// Bearer format (e.g., JWT)
    /// </summary>
    public string? BearerFormat { get; set; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Parameter location (Header, Query, Cookie)
    /// </summary>
    public string? In { get; set; }

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; set; }
}
