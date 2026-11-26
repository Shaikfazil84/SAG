using SDS.SurveyQC.Common.Enums;

namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Represents the complete result of QC processing.
/// </summary>
public class SurveyQCResult
{
    /// <summary>
    /// Gets or sets the original process packet that was processed.
    /// </summary>
    public SurveyQCProcessPacket? SurveyQCProcessPacket { get; set; }

    /// <summary>
    /// Gets or sets the list of result datasets (one per course length).
    /// </summary>
    public List<SurveyQCResultDataset> ResultDatasets { get; set; } = [];

    /// <summary>
    /// Gets or sets the overall processing status.
    /// </summary>
    public ProcessingStatus Status { get; set; } = ProcessingStatus.Pending;

    /// <summary>
    /// Gets or sets the processing start time.
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// Gets or sets the processing completion time.
    /// </summary>
    public DateTime CompletedAt { get; set; }

    /// <summary>
    /// Gets or sets any error message if processing failed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}
