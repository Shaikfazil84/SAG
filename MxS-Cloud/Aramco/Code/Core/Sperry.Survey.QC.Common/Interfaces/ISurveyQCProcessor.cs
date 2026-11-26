using Sperry.Survey.QC.Common.Models;
using System;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface ISurveyQCProcessor : IDisposable
    {
        bool ProcessRequest(ProcessRequestPayload processRequestPayload);

        QCErrorSummaryInfo GetQCErrorSummary();

        int GetSurveyQueueCount();
    }
}