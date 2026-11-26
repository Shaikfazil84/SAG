namespace SDS.SurveyQC.Processor.Common.Models;

/// <summary>
/// Configuration for QC rule processing.
/// </summary>
public class QCRulesConfiguration
{
    /// <summary>
    /// Gets or sets the list of configured QC rules.
    /// </summary>
    public List<QCRule> Rules { get; set; } = [];

    /// <summary>
    /// Gets or sets the default dogleg severity threshold (deg/100ft).
    /// </summary>
    public double DefaultDoglegSeverityThreshold { get; set; } = 3.0;

    /// <summary>
    /// Gets or sets the maximum dogleg severity threshold (deg/100ft).
    /// </summary>
    public double MaxDoglegSeverityThreshold { get; set; } = 10.0;

    /// <summary>
    /// Gets or sets the maximum build rate threshold (deg/100ft).
    /// </summary>
    public double MaxBuildRateThreshold { get; set; } = 5.0;

    /// <summary>
    /// Gets or sets the maximum walk rate threshold (deg/100ft).
    /// </summary>
    public double MaxWalkRateThreshold { get; set; } = 5.0;

    /// <summary>
    /// Gets or sets the gravity tolerance percentage.
    /// </summary>
    public double GravityTolerancePercent { get; set; } = 0.3;

    /// <summary>
    /// Gets or sets the expected gravity value (g).
    /// </summary>
    public double ExpectedGravity { get; set; } = 1.0;

    /// <summary>
    /// Gets or sets whether to enable parallel agent execution.
    /// </summary>
    public bool EnableParallelExecution { get; set; } = true;

    /// <summary>
    /// Gets or sets the maximum degree of parallelism.
    /// </summary>
    public int MaxDegreeOfParallelism { get; set; } = 4;
}
