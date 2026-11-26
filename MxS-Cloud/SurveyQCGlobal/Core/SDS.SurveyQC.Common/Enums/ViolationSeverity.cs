namespace SDS.SurveyQC.Common.Enums;

/// <summary>
/// Represents the severity of a QC violation.
/// </summary>
public enum ViolationSeverity
{
    /// <summary>Informational message.</summary>
    Info = 0,
    /// <summary>Warning that should be reviewed.</summary>
    Warning = 1,
    /// <summary>Error that requires action.</summary>
    Error = 2,
    /// <summary>Critical error that blocks processing.</summary>
    Critical = 3
}
