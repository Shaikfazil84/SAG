using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Agent for calculating and validating build rate.
/// </summary>
public class BuildRateAgent : BaseQCRuleAgent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BuildRateAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public BuildRateAgent(ILogger<BuildRateAgent> logger) : base(logger)
    {
    }

    /// <inheritdoc/>
    public override string AgentName => "BuildRateAgent";

    /// <inheritdoc/>
    public override string RuleName => "Build Rate Check";

    /// <inheritdoc/>
    public override RuleCategory Category => RuleCategory.Survey;

    /// <inheritdoc/>
    public override int Priority => 20;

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

        double buildRate = CalculateBuildRate(
            previousDataPoint.Inclination,
            dataPoint.Inclination,
            Math.Abs(dataPoint.Depth - previousDataPoint.Depth));

        if (Math.Abs(buildRate) > configuration.MaxBuildRateThreshold)
        {
            violations.Add(CreateViolation(
                $"Build rate {buildRate:F2}°/100ft exceeds maximum threshold of ±{configuration.MaxBuildRateThreshold:F2}°/100ft",
                ViolationSeverity.Error,
                configuration.MaxBuildRateThreshold,
                Math.Abs(buildRate)));
        }

        return Task.FromResult(violations);
    }

    /// <inheritdoc/>
    protected override double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        if (previousDataPoint == null)
            return null;

        return CalculateBuildRate(
            previousDataPoint.Inclination,
            dataPoint.Inclination,
            Math.Abs(dataPoint.Depth - previousDataPoint.Depth));
    }

    /// <summary>
    /// Calculates build rate (change in inclination per 100 ft).
    /// </summary>
    private static double CalculateBuildRate(double inc1, double inc2, double courseLength)
    {
        if (courseLength <= 0)
            return 0;

        double incChange = inc2 - inc1;
        return incChange * 100 / courseLength;
    }
}
