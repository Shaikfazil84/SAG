using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSIfsService
    {
        ResultObject<IfsUploadAndProcessResponse> UploadAndProcessIfs(string accessToken, IFormFile file, Guid? sessionId, Guid? runId, Guid? wellId);
        ResultObject<IfsCalculationResponse> ProcessIfs(string accessToken, IfsProcessRequest request);
        ResultObject<IfsCalculationResponse> SubmitIfsSurveys(string accessToken, IfsSubmitSurveysRequest request);
        ResultObject<IfsCalculationResponse> SubmitIfsUploadRows(string accessToken, IfsSubmitUploadRowsRequest request);
        ResultObject<IfsCalculationResponse> ProcessRealtimeIfsRow(string accessToken, IfsRealtimeRowRequest request, bool resolveByWellId = false);
        ResultObject<IfsResultsResponse> GetIfsResults(string accessToken, Guid sessionId);
        ResultObject<IfsResultsResponse> GetIfsResultsByWell(string accessToken, string insiteWellId, string runNumber);
        ResultObject<List<IfsSession>> GetIfsSessionsByWell(string accessToken, Guid wellId, Guid? runId);
        ResultObject<List<IfsWellStatus>> GetIfsStatusByWells(string accessToken, List<Guid> wellIds);
        ResultObject<IfsSession> GetIfsSessionConfig(string accessToken, Guid wellId, Guid runId);
        ResultObject<IfsCalculationResponse> UpdateIfsSessionConfig(string accessToken, IfsUpdateConfigRequest request);
        ResultObject<IfsCalculationResponse> ReprocessIfs(string accessToken, Guid sessionId);
        ResultObject<bool> SetIfsInputEnabled(string accessToken, List<IfsInputEnabledUpdate> updates);
        ResultObject<bool> DeleteIfsInputs(string accessToken, List<Guid> inputId);
        ResultObject<bool> ApproveIfsSession(string accessToken, Guid sessionId, bool isApproved, string approvedBy, Guid wellId);
    }
}
