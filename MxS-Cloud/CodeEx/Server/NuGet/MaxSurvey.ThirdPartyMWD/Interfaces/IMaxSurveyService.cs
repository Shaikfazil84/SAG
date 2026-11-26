using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyMWD.Models;
using static MaxSurvey.ThirdPartyMWD.MaxSurveyServices;

namespace MaxSurvey.ThirdPartyMWD.Interfaces
{
    internal interface IMaxSurveyService : IDisposable
    {
        bool IsConnected();

        Task<bool> Initialize(MxSConnectionCredentials mxSConnectionCredentials, NotificationHandlerDelegate notificationHandler = null);

        Task<ResultObject<List<ThirdPartyWell>>> GetWellList();

        Task<ResultObject<ImportSurveyResult>> ParseExcelData(Guid wellId, string filePath);

        Task<ResultObject> ProcessSurveys(Guid wellId, ImportSurveyResult importSurveyResult);
    }
}
