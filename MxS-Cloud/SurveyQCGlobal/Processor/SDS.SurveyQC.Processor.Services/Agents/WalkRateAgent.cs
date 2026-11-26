using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Agent for calculating and validating walk rate (turn rate).
/// </summary>
public class WalkRateAgent : BaseQCRuleAgent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WalkRateAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public WalkRateAgent(ILogger<WalkRateAgent> logger) : base(logger)
    {
    }

    /// <inheritdoc/>
    public override string AgentName => "WalkRateAgent";

    /// <inheritdoc/>
    public override string RuleName => "Walk Rate Check";

    /// <inheritdoc/>
    public override RuleCategory Category => RuleCategory.Survey;

    /// <inheritdoc/>
    public override int Priority => 30;

    /// <inheritdoc/>
    public override bool CanProcess(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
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

        double walkRate = CalculateWalkRate(
            previousDataPoint.Azimuth,
            dataPoint.Azimuth,
            previousDataPoint.Inclination,
            dataPoint.Inclination,
            Math.Abs(dataPoint.Depth - previousDataPoint.Depth));

        if (Math.Abs(walkRate) > configuration.MaxWalkRateThreshold)
        {
            violations.Add(CreateViolation(
                $"Walk rate {walkRate:F2}°/100ft exceeds maximum threshold of ±{configuration.MaxWalkRateThreshold:F2}°/100ft",
                ViolationSeverity.Error,
                configuration.MaxWalkRateThreshold,
                Math.Abs(walkRate)));
        }

        return Task.FromResult(violations);
    }

    /// <inheritdoc/>
    protected override double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        if (previousDataPoint == null)
            return null;

        return CalculateWalkRate(
            previousDataPoint.Azimuth,
            dataPoint.Azimuth,
            previousDataPoint.Inclination,
            dataPoint.Inclination,
            Math.Abs(dataPoint.Depth - previousDataPoint.Depth));
    }

    /// <summary>
    /// Calculates walk rate (change in direction per 100 ft), weighted by inclination.
    /// </summary>
    private static double CalculateWalkRate(double azi1, double azi2, double inc1, double inc2, double courseLength)
    {
        if (courseLength <= 0)
            return 0;

        // Calculate azimuth change, handling wrap-around at 360 degrees
        double aziChange = azi2 - azi1;
        if (aziChange > 180)
            aziChange -= 360;
        else if (aziChange < -180)
            aziChange += 360;

        // Average inclination for weighting
        double avgInc = (inc1 + inc2) / 2;

        // Walk rate is typically weighted by sin of inclination
        // At low inclinations, azimuth changes are less significant
        double avgIncRad = avgInc * Math.PI / 180;
        double weightedAziChange = aziChange * Math.Sin(avgIncRad);

        return weightedAziChange * 100 / courseLength;
    }
}
