using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;
using Sperry.MxS.WebApp.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSJobManagerService : IMxSJobManagerService
    {
        private readonly ILogger _logger;
        private readonly Timer _cleanupTimer;
        private Dictionary<Guid, SemaphoreSlim> _wellSaveInProgress = new Dictionary<Guid, SemaphoreSlim>();
        private Dictionary<Guid, DateTime> _updateTimes = new Dictionary<Guid, DateTime>();
        private Dictionary<Guid, DateTime> _deletedWells = new Dictionary<Guid, DateTime>();

        public MxSJobManagerService(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<MxSJobManagerService>();
            _cleanupTimer = new Timer(CleanupSaveProgress, null, TimeSpan.Zero, TimeSpan.FromHours(6));
        }

        public void SaveWellJobManager(SaveWellPayload saveWellPayload, string saveCallerEnum, bool broadcastWellChange, string accessToken, Action<SaveWellPayload, string, bool, string> saveWellAction)
        {
            lock (_wellSaveInProgress)
            {
                if (!_wellSaveInProgress.ContainsKey(saveWellPayload.WellId))
                {
                    _updateTimes.TryAdd(saveWellPayload.WellId, DateTime.UtcNow);
                    _wellSaveInProgress.TryAdd(saveWellPayload.WellId, new SemaphoreSlim(1, 1));
                }
                _updateTimes[saveWellPayload.WellId] = DateTime.UtcNow;
            }
            _wellSaveInProgress[saveWellPayload.WellId].Wait();
            {
                if (!_deletedWells.ContainsKey(saveWellPayload.WellId))
                {
                    saveWellAction(saveWellPayload, saveCallerEnum, broadcastWellChange, accessToken);
                }
            }
            _wellSaveInProgress[saveWellPayload.WellId].Release();
        }

        public void DeletedWells(Guid wellId)
        {
            if(!wellId.Equals(Guid.Empty))
            {
                _deletedWells.TryAdd(wellId, DateTime.UtcNow);
            }
        }

        public List<SaveWellInProgressData> GetSaveWellInProgressData()
        {
            List<SaveWellInProgressData> result = new List<SaveWellInProgressData>();

            foreach (var item in _wellSaveInProgress)
            {
                result.Add(new SaveWellInProgressData {
                    WellId = item.Key,
                    SemaphoreSlimTotalCount = _wellSaveInProgress.Count,
                    UpdateTimesTotalCount = _updateTimes.Count,
                    SemaphoreSlimAvailableCount = item.Value.CurrentCount,
                    LastUpdatedTime = _updateTimes[item.Key] 
                });
            }
            return result;
        }

        private void CleanupSaveProgress(object state)
        {
            DateTime currentTimeUtc = DateTime.UtcNow;
            List<Guid> wellsToRemove = new List<Guid>();

            lock (_wellSaveInProgress)
            {
                foreach (var kvp in _updateTimes)
                {
                    Guid wellId = kvp.Key;
                    DateTime lastUpdateTime = kvp.Value;

                    if (lastUpdateTime.AddHours(48) < currentTimeUtc)
                    {
                        wellsToRemove.Add(wellId);
                    }
                }

                foreach (Guid wellId in wellsToRemove)
                {
                    _wellSaveInProgress.Remove(wellId);
                    _updateTimes.Remove(wellId);
                }
            }

            List<Guid> deletedWellsToRemove = _deletedWells.Where(kvp => kvp.Value.AddHours(24) < currentTimeUtc).Select(kvp => kvp.Key).ToList();
            foreach (var wellId in deletedWellsToRemove)
            {
                _deletedWells.Remove<Guid, DateTime>(wellId, out _);
            }
        }
    }
}
