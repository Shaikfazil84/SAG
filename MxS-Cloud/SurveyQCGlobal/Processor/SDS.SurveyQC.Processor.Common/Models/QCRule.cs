using SDS.SurveyQC.Processor.Common.Enums;

namespace SDS.SurveyQC.Processor.Common.Models;

/// <summary>
/// Defines a QC rule with configurable thresholds.
/// </summary>
public class QCRule
{
    /// <summary>
    /// Gets or sets the unique identifier for this rule.
    /// </summary>
    public string RuleId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the rule name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the rule description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether this rule is enabled.
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the rule category.
    /// </summary>
    public RuleCategory Category { get; set; } = RuleCategory.Survey;

    /// <summary>
    /// Gets or sets the rule severity when violated.
    /// </summary>
    public RuleSeverity Severity { get; set; } = RuleSeverity.Warning;

    /// <summary>
    /// Gets or sets the rule parameters.
    /// </summary>
    public Dictionary<string, object> Parameters { get; set; } = [];
}
