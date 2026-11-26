using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Agent for validating gravity field measurements.
/// </summary>
public class GravityFieldAgent : BaseQCRuleAgent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GravityFieldAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public GravityFieldAgent(ILogger<GravityFieldAgent> logger) : base(logger)
    {
    }

    /// <inheritdoc/>
    public override string AgentName => "GravityFieldAgent";

    /// <inheritdoc/>
    public override string RuleName => "Gravity Field Check";

    /// <inheritdoc/>
    public override RuleCategory Category => RuleCategory.Survey;

    /// <inheritdoc/>
    public override int Priority => 40;

    /// <inheritdoc/>
    protected override Task<List<QCViolation>> ExecuteRuleAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var violations = new List<QCViolation>();

        // Calculate percentage deviation from expected gravity
        double deviation = Math.Abs(dataPoint.GTotal - configuration.ExpectedGravity) / configuration.ExpectedGravity * 100;

        if (deviation > configuration.GravityTolerancePercent)
        {
            violations.Add(CreateViolation(
                $"Gravity field {dataPoint.GTotal:F4}g deviates {deviation:F2}% from expected {configuration.ExpectedGravity:F4}g (tolerance: {configuration.GravityTolerancePercent:F2}%)",
                ViolationSeverity.Warning,
                configuration.ExpectedGravity,
                dataPoint.GTotal));
        }

        return Task.FromResult(violations);
    }

    /// <inheritdoc/>
    protected override double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        return dataPoint.GTotal;
    }
}
