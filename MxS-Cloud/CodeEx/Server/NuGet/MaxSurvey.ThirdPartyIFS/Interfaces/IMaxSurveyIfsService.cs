using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyIFS.Models;
using static MaxSurvey.ThirdPartyIFS.MaxSurveyIfsServices;

namespace MaxSurvey.ThirdPartyIFS.Interfaces
{
    internal interface IMaxSurveyIfsService : IDisposable
    {
        bool IsConnected();

        Task<bool> Initialize(MxSConnectionCredentials mxSConnectionCredentials, NotificationHandlerDelegate notificationHandler = null);

        Task<ResultObject<List<ThirdPartyWell>>> GetWellList();

        Task<ResultObject<ThirdPartyWell>> GetWell(Guid wellId);

        Task<ResultObject<ThirdPartyIfsResult>> GetIfsResult(Guid wellId, Guid? runId = null);

        Task<ResultObject<ImportSurveyResult>> ParseIfsExcelData(Guid wellId, string filePath, Guid? sessionId = null);

        Task<ResultObject> SubmitIfsSurveys(Guid wellId, Guid runId, ImportSurveyResult importSurveyResult);
    }
}
