namespace SDS.SurveyQC.Common.Enums;

/// <summary>
/// Represents the QC status of a data point.
/// </summary>
public enum QCStatus
{
    /// <summary>Unknown status.</summary>
    Unknown = 0,
    /// <summary>Data point passed all QC checks.</summary>
    Passed = 1,
    /// <summary>Data point has warnings but is acceptable.</summary>
    Warning = 2,
    /// <summary>Data point failed QC checks.</summary>
    Failed = 3
}
