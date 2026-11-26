using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Agent for validating azimuth measurements.
/// </summary>
public class AzimuthAgent : BaseQCRuleAgent
{
    private const double MinAzimuth = 0.0;
    private const double MaxAzimuth = 360.0;
    private const double MaxAzimuthChange = 30.0; // degrees per station at high inclination

    /// <summary>
    /// Initializes a new instance of the <see cref="AzimuthAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public AzimuthAgent(ILogger<AzimuthAgent> logger) : base(logger)
    {
    }

    /// <inheritdoc/>
    public override string AgentName => "AzimuthAgent";

    /// <inheritdoc/>
    public override string RuleName => "Azimuth Validation";

    /// <inheritdoc/>
    public override RuleCategory Category => RuleCategory.Survey;

    /// <inheritdoc/>
    public override int Priority => 60;

    /// <inheritdoc/>
    protected override Task<List<QCViolation>> ExecuteRuleAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var violations = new List<QCViolation>();

        // Check if azimuth is within valid range
        if (dataPoint.Azimuth < MinAzimuth || dataPoint.Azimuth >= MaxAzimuth)
        {
            violations.Add(CreateViolation(
                $"Azimuth {dataPoint.Azimuth:F2}° is outside valid range ({MinAzimuth}° - {MaxAzimuth}°)",
                ViolationSeverity.Error,
                null,
                dataPoint.Azimuth));
        }

        // Check for sudden azimuth changes (only meaningful at higher inclinations)
        if (previousDataPoint != null && dataPoint.Inclination > 5)
        {
            double aziChange = Math.Abs(dataPoint.Azimuth - previousDataPoint.Azimuth);
            
            // Handle wrap-around
            if (aziChange > 180)
                aziChange = 360 - aziChange;

            if (aziChange > MaxAzimuthChange)
            {
                violations.Add(CreateViolation(
                    $"Azimuth change of {aziChange:F2}° exceeds maximum expected change of {MaxAzimuthChange}° between stations",
                    ViolationSeverity.Warning,
                    MaxAzimuthChange,
                    aziChange));
            }
        }

        // Check azimuth reliability at low inclinations
        if (dataPoint.Inclination < 3)
        {
            violations.Add(CreateViolation(
                $"Azimuth reading may be unreliable at low inclination ({dataPoint.Inclination:F2}°)",
                ViolationSeverity.Info,
                null,
                dataPoint.Inclination));
        }

        return Task.FromResult(violations);
    }

    /// <inheritdoc/>
    protected override double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        return dataPoint.Azimuth;
    }
}
