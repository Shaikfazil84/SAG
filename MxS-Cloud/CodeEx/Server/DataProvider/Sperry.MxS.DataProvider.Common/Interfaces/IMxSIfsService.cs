using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSIfsService
    {
        ResultObject<IfsUploadAndProcessResponse> UploadIfsExcel(IFormFile file, Guid? sessionId, Guid? runId, Guid? wellId);
        ResultObject<IfsCalculationRequest> GetIfsInputsForCalculation(Guid sessionId);
        ResultObject<bool> SaveIfsResults(SaveIfsResultsRequest request);
        ResultObject<IfsResultsResponse> GetIfsResults(Guid sessionId);
        ResultObject<List<IfsSession>> GetIfsSessionsByWell(Guid wellId, Guid? runId);
        ResultObject<List<IfsWellStatus>> GetIfsStatusByWells(List<Guid> wellIds);
        ResultObject<IfsSessionResponse> CreateIfsSession(IfsProcessRequest request);
        ResultObject<bool> SaveIfsResultsWithInputs(SaveIfsResultsRequest request);
        ResultObject<IfsSession> GetIfsSessionConfig(Guid wellId, Guid runId);
        ResultObject<IfsWellRunInfo> GetWellRunInfo(Guid wellId, Guid runId);
        ResultObject<IfsSession> UpdateIfsSessionConfig(IfsUpdateConfigRequest request);
        /// <param name="resolveByWellId">
        /// Opt-in for callers whose wells have no ADI InsiteWellId (third-party webhook sources): resolves the
        /// well by <see cref="IfsWellInfo.WellId"/> instead. Default false keeps the existing InsiteWellId lookup.
        /// </param>
        ResultObject<IfsCalculationRequest> StoreIfsRealtimeRow(IfsRealtimeRowRequest request, bool resolveByWellId = false);
        ResultObject<IfsResultsResponse> GetIfsResultsByWell(string insiteWellId, string runNumber);
        ResultObject<List<IfsStaleInfo>> SetIfsInputEnabled(List<IfsInputEnabledUpdate> updates);
        ResultObject<List<IfsStaleInfo>> DeleteIfsInput(List<Guid> inputId);
        ResultObject<bool> ApproveIfsSession(Guid sessionId, bool isApproved, string approvedBy);
    }
}
