using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Agent for calculating and validating dogleg severity.
/// </summary>
public class DoglegSeverityAgent : BaseQCRuleAgent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DoglegSeverityAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public DoglegSeverityAgent(ILogger<DoglegSeverityAgent> logger) : base(logger)
    {
    }

    /// <inheritdoc/>
    public override string AgentName => "DoglegSeverityAgent";

    /// <inheritdoc/>
    public override string RuleName => "Dogleg Severity Check";

    /// <inheritdoc/>
    public override RuleCategory Category => RuleCategory.Survey;

    /// <inheritdoc/>
    public override int Priority => 10;

    /// <inheritdoc/>
    public override bool CanProcess(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        // Need a previous data point to calculate dogleg
        return dataPoint != null && previousDataPoint != null;
    }

    /// <inheritdoc/>
    protected override Task<List<QCViolation>> ExecuteRuleAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var violations = new List<QCViolation>();

        if (previousDataPoint == null)
            return Task.FromResult(violations);

        // Calculate dogleg severity using minimum curvature method
        double doglegSeverity = CalculateDoglegSeverity(
            previousDataPoint.Inclination,
            dataPoint.Inclination,
            previousDataPoint.Azimuth,
            dataPoint.Azimuth,
            Math.Abs(dataPoint.Depth - previousDataPoint.Depth));

        // Check against threshold
        if (doglegSeverity > configuration.MaxDoglegSeverityThreshold)
        {
            violations.Add(CreateViolation(
                $"Dogleg severity {doglegSeverity:F2}°/100ft exceeds maximum threshold of {configuration.MaxDoglegSeverityThreshold:F2}°/100ft",
                ViolationSeverity.Error,
                configuration.MaxDoglegSeverityThreshold,
                doglegSeverity));
        }
        else if (doglegSeverity > configuration.DefaultDoglegSeverityThreshold)
        {
            violations.Add(CreateViolation(
                $"Dogleg severity {doglegSeverity:F2}°/100ft exceeds warning threshold of {configuration.DefaultDoglegSeverityThreshold:F2}°/100ft",
                ViolationSeverity.Warning,
                configuration.DefaultDoglegSeverityThreshold,
                doglegSeverity));
        }

        return Task.FromResult(violations);
    }

    /// <inheritdoc/>
    protected override double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        if (previousDataPoint == null)
            return null;

        return CalculateDoglegSeverity(
            previousDataPoint.Inclination,
            dataPoint.Inclination,
            previousDataPoint.Azimuth,
            dataPoint.Azimuth,
            Math.Abs(dataPoint.Depth - previousDataPoint.Depth));
    }

    /// <summary>
    /// Calculates dogleg severity using the minimum curvature method.
    /// </summary>
    private static double CalculateDoglegSeverity(
        double inc1, double inc2,
        double azi1, double azi2,
        double courseLength)
    {
        if (courseLength <= 0)
            return 0;

        // Convert to radians
        double inc1Rad = inc1 * Math.PI / 180;
        double inc2Rad = inc2 * Math.PI / 180;
        double azi1Rad = azi1 * Math.PI / 180;
        double azi2Rad = azi2 * Math.PI / 180;

        // Calculate dogleg angle using spherical law of cosines
        double cosDogleg = Math.Cos(inc1Rad) * Math.Cos(inc2Rad) +
                          Math.Sin(inc1Rad) * Math.Sin(inc2Rad) * Math.Cos(azi2Rad - azi1Rad);

        // Clamp to valid range for acos
        cosDogleg = Math.Max(-1, Math.Min(1, cosDogleg));

        double doglegAngle = Math.Acos(cosDogleg) * 180 / Math.PI;

        // Normalize to per 100 ft (or meters)
        double doglegSeverity = doglegAngle * 100 / courseLength;

        return doglegSeverity;
    }
}
