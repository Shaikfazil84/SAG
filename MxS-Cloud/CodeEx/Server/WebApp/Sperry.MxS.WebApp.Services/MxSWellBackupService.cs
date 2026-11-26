using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.WebApp.Common.Models;
using Sperry.MxS.WebApp.Common.Services;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSWellBackupService : IMxSWellBackupService
    {
        private readonly IMxSDataProviderCommunicator _mxSDataProvider;
        private ILocalCacheService _localCacheService;
        private readonly IServerRealtimeService _serverRealtimeService;
        public MxSWellBackupService(IMxSDataProviderCommunicator mxSDataProvider, ILocalCacheService localCacheService, IServerRealtimeService serverRealtimeService)
        {
            _mxSDataProvider = mxSDataProvider;
            _localCacheService = localCacheService;
            _serverRealtimeService = serverRealtimeService;
        }

        public ResultObject<bool> SaveWellForBackup(SaveUndoPayload saveUndoPayload)
        {
            return _mxSDataProvider.PostToServer<bool>($"{DataProviderRouteConstants.SaveWellForUndo}", saveUndoPayload, "");
        }

        public ResultObject<List<WellBackup>> GetAllWellBackups()
        {
            return _mxSDataProvider.GetServerResponse<List<WellBackup>>($"{DataProviderRouteConstants.GetAllWellBackups}", "");
        }
        public ResultObject<List<WellDetailsBackup>> GetWellBackupDetails(Guid id)
        {
            return _mxSDataProvider.GetServerResponse<List<WellDetailsBackup>>($"{DataProviderRouteConstants.WellDetailsBackup}?wellId={id}", "");
        }

        public ResultObject<bool> SaveBackupWellToMain(string accessToken, Guid detailId, Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            result = _mxSDataProvider.GetServerResponse<bool>($"{DataProviderRouteConstants.SaveBackupWellToMain}?username={RequestInfoHelper.GetEmailFromToken(accessToken)}&detailId={detailId}&wellId={wellId}");
            if (result != null && result.Success)
            {
                // Update Cache
                ResultObject<byte[]> getWellResponse = _mxSDataProvider.GetServerResponseWell<byte[]>($"{DataProviderRouteConstants.GetWell}?wellId={wellId}", accessToken);
                if (getWellResponse != null && getWellResponse.Success && getWellResponse.Data != null)
                {
                    CacheData newCache = new CacheData
                    {
                        CompressedWell = getWellResponse.Data,
                        LastAccessTime = DateTime.UtcNow,
                        WellData = GZipCompression.DecompressAndDeserialize<Well>(getWellResponse.Data),
                        WellDataUpdated = true
                    };
                    _localCacheService.AddItem(wellId.ToString(), newCache);
                    _serverRealtimeService.BroadcastWellChange(wellId, MxSSaveCallerEnum.Client);
                    _serverRealtimeService.BroadcastWellChange(wellId, MxSSaveCallerEnum.Client);
                }
            }
            else
            {
                result.AddError("Error saving the well t main database, the save payload was null");
            }
            return result;
        }
    }
 }
