using SDS.SurveyQC.Common.Enums;

namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Represents a QC rule violation.
/// </summary>
public class QCViolation
{
    /// <summary>
    /// Gets or sets the rule that was violated.
    /// </summary>
    public string RuleName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the violation message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the severity of the violation.
    /// </summary>
    public ViolationSeverity Severity { get; set; } = ViolationSeverity.Warning;

    /// <summary>
    /// Gets or sets the expected value.
    /// </summary>
    public double? ExpectedValue { get; set; }

    /// <summary>
    /// Gets or sets the actual value that caused the violation.
    /// </summary>
    public double? ActualValue { get; set; }
}
