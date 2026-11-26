using SDS.SurveyQC.Common.Enums;

namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Represents a single QC calculation result data point.
/// </summary>
public class SurveyQCResultDataPoint
{
    /// <summary>
    /// Gets or sets the timestamp when the data was recorded.
    /// </summary>
    public DateTime DateTime { get; set; }

    /// <summary>
    /// Gets or sets the measured depth value.
    /// </summary>
    public double Depth { get; set; }

    /// <summary>
    /// Gets or sets the inclination angle in degrees.
    /// </summary>
    public double Inclination { get; set; }

    /// <summary>
    /// Gets or sets the azimuth angle in degrees.
    /// </summary>
    public double Azimuth { get; set; }

    /// <summary>
    /// Gets or sets the total gravity field measurement.
    /// </summary>
    public double GTotal { get; set; }

    /// <summary>
    /// Gets or sets the previous depth value for calculation reference.
    /// </summary>
    public double PreviousDepth { get; set; }

    /// <summary>
    /// Gets or sets the previous inclination value for calculation reference.
    /// </summary>
    public double PreviousInclination { get; set; }

    /// <summary>
    /// Gets or sets the previous azimuth value for calculation reference.
    /// </summary>
    public double PreviousAzimuth { get; set; }

    /// <summary>
    /// Gets or sets the course length (distance between survey stations).
    /// </summary>
    public double CourseLength { get; set; }

    /// <summary>
    /// Gets or sets the calculated dogleg severity.
    /// </summary>
    public double DoglegSeverity { get; set; }

    /// <summary>
    /// Gets or sets the calculated build rate.
    /// </summary>
    public double BuildRate { get; set; }

    /// <summary>
    /// Gets or sets the calculated walk rate (turn rate).
    /// </summary>
    public double WalkRate { get; set; }

    /// <summary>
    /// Gets or sets the TD activity flag.
    /// </summary>
    public ushort TDActivity { get; set; }

    /// <summary>
    /// Gets or sets the QC status for this data point.
    /// </summary>
    public QCStatus QCStatus { get; set; } = QCStatus.Unknown;

    /// <summary>
    /// Gets or sets any QC violations found for this data point.
    /// </summary>
    public List<QCViolation> Violations { get; set; } = [];
}
