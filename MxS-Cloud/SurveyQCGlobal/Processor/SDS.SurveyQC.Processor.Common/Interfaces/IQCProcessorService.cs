using SDS.SurveyQC.Common.Models.Data;

namespace SDS.SurveyQC.Processor.Common.Interfaces;

/// <summary>
/// Service for processing survey QC data.
/// </summary>
public interface IQCProcessorService
{
    /// <summary>
    /// Processes a survey QC process packet and returns the results.
    /// </summary>
    /// <param name="processPacket">The process packet containing survey data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The QC result dataset.</returns>
    Task<SurveyQCResultDataset> ProcessAsync(
        SurveyQCProcessPacket processPacket,
        CancellationToken cancellationToken = default);
}
