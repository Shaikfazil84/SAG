using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text.RegularExpressions;

namespace SDS.SurveyQC.Processor.Domain.Helpers;

/// <summary>
/// Transforms controller and action names from PascalCase to kebab-case.
/// </summary>
public partial class SlugifyParameterTransformer : IOutboundParameterTransformer
{
    /// <summary>
    /// Transforms value to kebab-case.
    /// </summary>
    /// <param name="value">The value to transform.</param>
    /// <returns>The transformed value in kebab-case.</returns>
    public string? TransformOutbound(object? value)
    {
        if (value == null)
            return null;

        return SlugifyRegex().Replace(value.ToString()!, "$1-$2").ToLower();
    }

    [GeneratedRegex("([a-z])([A-Z])")]
    private static partial Regex SlugifyRegex();
}
