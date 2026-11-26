namespace SDS.SurveyQC.Processor.Common.Enums;

/// <summary>
/// Severity levels for QC rules.
/// </summary>
public enum RuleSeverity
{
    /// <summary>Informational only.</summary>
    Info = 0,
    /// <summary>Warning level.</summary>
    Warning = 1,
    /// <summary>Error level.</summary>
    Error = 2,
    /// <summary>Critical level.</summary>
    Critical = 3
}
