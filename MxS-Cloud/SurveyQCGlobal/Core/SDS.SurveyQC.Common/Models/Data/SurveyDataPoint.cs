namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Represents a single survey data point with depth and measurement values.
/// </summary>
public class SurveyDataPoint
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
    /// Gets or sets the total magnetic field measurement.
    /// </summary>
    public double BTotal { get; set; }

    /// <summary>
    /// Gets or sets the magnetic dip angle.
    /// </summary>
    public double Dip { get; set; }
}
