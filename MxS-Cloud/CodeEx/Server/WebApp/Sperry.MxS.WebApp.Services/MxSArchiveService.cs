using DocumentFormat.OpenXml.Bibliography;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSArchiveService : IMxSArchiveService
    {
        private readonly IMxSArchiveCommunicator _archiveCommunicator;

        public MxSArchiveService(IMxSArchiveCommunicator archiveCommunicator)
        {
            _archiveCommunicator = archiveCommunicator;
            // Timer removed - archiving should only be triggered manually via API calls
        }

        public ResultObject SyncObservatoryDataFromOriginalToarchive(DateTime cutoffDate)
        {
            string cutoffDateParam = cutoffDate.ToString("yyyy-MM-ddTHH:mm:ssZ");
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.SyncObservatoryDataFromOriginalToarchive}?cutoffDate={cutoffDateParam}");
        }

        public ResultObject MoveWellFromOriginalToArchive(Guid wellId)
        {
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.MoveWellFromOriginalToArchive}?wellId={wellId}");
        }
        
        public ResultObject SyncWellsFromOriginalToArchive(DateTime cutoffDate)
        {
            string cutoffDateParam = cutoffDate.ToString("yyyy-MM-ddTHH:mm:ssZ");
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.SyncWellsDataToArchive}?cutoffDate={cutoffDateParam}");
        }

        public ResultObject<string> CheckVersion()
        {
            return _archiveCommunicator.GetServerResponse<string>($"{ArchiveRouteConstants.VersionUrl}");
        }

        public ResultObject DeleteArchiveDataInOriginal(DateTime cutoffDate)
        {
            string cutoffDateParam = cutoffDate.ToString("yyyy-MM-ddTHH:mm:ssZ");
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.DeleteArchiveData}?cutoffDate={cutoffDateParam}");
        }
      
        public ResultObject DeleteWellsInActiveDatabase(DateTime cutoffDate)
        {
            string cutoffDateParam = cutoffDate.ToString("yyyy-MM-ddTHH:mm:ssZ");
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.ForceDeleteWellsFromSourceDatabase}?cutoffDate={cutoffDateParam}");
        }

        public ResultObject DeleteWellsInArchiveDatabase()
        {
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.DeleteWellsInArchiveDB}");
        }

        public ResultObject DeleteObsReadingsInArchive()
        {
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.DeleteObsReadingsInArchive}");
        }

        public ResultObject<byte[]> GetArchiveWell(Guid archiveWellId)
        {
            return _archiveCommunicator.GetServerResponseWell<byte[]>($"{ArchiveRouteConstants.GetArchiveWell}?archiveWellId={archiveWellId}");
        }

        public ResultObject<List<Well>> GetArchiveWells()
        {
            return _archiveCommunicator.GetServerResponse<List<Well>>($"{ArchiveRouteConstants.GetArchiveWellList}");
        }

        public ResultObject<int> GetArchiveWellCount()
        {
            return _archiveCommunicator.GetServerResponse<int>($"{ArchiveRouteConstants.GetArchiveWellCount}");
        }

        public ResultObject<bool> SaveArchiveWell(Guid wellId)
        {
            return _archiveCommunicator.GetServerResponse<bool>($"{ArchiveRouteConstants.SaveArchiveWell}?wellId={wellId}");
        }
    }
}
