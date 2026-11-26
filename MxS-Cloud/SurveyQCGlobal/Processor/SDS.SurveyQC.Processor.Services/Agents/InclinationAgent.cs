using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Agent for validating inclination measurements.
/// </summary>
public class InclinationAgent : BaseQCRuleAgent
{
    private const double MinInclination = 0.0;
    private const double MaxInclination = 180.0;
    private const double MaxInclinationChange = 15.0; // degrees per station

    /// <summary>
    /// Initializes a new instance of the <see cref="InclinationAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public InclinationAgent(ILogger<InclinationAgent> logger) : base(logger)
    {
    }

    /// <inheritdoc/>
    public override string AgentName => "InclinationAgent";

    /// <inheritdoc/>
    public override string RuleName => "Inclination Validation";

    /// <inheritdoc/>
    public override RuleCategory Category => RuleCategory.Survey;

    /// <inheritdoc/>
    public override int Priority => 50;

    /// <inheritdoc/>
    protected override Task<List<QCViolation>> ExecuteRuleAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var violations = new List<QCViolation>();

        // Check if inclination is within valid range
        if (dataPoint.Inclination < MinInclination || dataPoint.Inclination > MaxInclination)
        {
            violations.Add(CreateViolation(
                $"Inclination {dataPoint.Inclination:F2}° is outside valid range ({MinInclination}° - {MaxInclination}°)",
                ViolationSeverity.Error,
                null,
                dataPoint.Inclination));
        }

        // Check for sudden inclination changes
        if (previousDataPoint != null)
        {
            double incChange = Math.Abs(dataPoint.Inclination - previousDataPoint.Inclination);
            if (incChange > MaxInclinationChange)
            {
                violations.Add(CreateViolation(
                    $"Inclination change of {incChange:F2}° exceeds maximum expected change of {MaxInclinationChange}° between stations",
                    ViolationSeverity.Warning,
                    MaxInclinationChange,
                    incChange));
            }
        }

        return Task.FromResult(violations);
    }

    /// <inheritdoc/>
    protected override double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        return dataPoint.Inclination;
    }
}
