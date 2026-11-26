namespace SDS.SurveyQC.Common.Enums;

/// <summary>
/// Represents the processing status.
/// </summary>
public enum ProcessingStatus
{
    /// <summary>Processing has not started.</summary>
    Pending = 0,
    /// <summary>Processing is in progress.</summary>
    Processing = 1,
    /// <summary>Processing completed successfully.</summary>
    Completed = 2,
    /// <summary>Processing completed with warnings.</summary>
    CompletedWithWarnings = 3,
    /// <summary>Processing failed.</summary>
    Failed = 4
}
