using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Processor.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Common.Extensions
{
    public static class DictionaryExtension
    {
        public static IDictionary<Guid, IList<ObservatoryReading>> ReadObservatoryDatabyStation(
            this Dictionary<Guid, IList<DateTime>> observatorystationsTimeList, 
            IMxSObservatoryRepository observatoryService,
            ICloudObservatoryService cloudObservatoryService = null)
        {
            var observatories = new Dictionary<Guid, IList<ObservatoryReading>>();
            var isRigSite = EnvironmentHelper.IsRigSite();

            foreach (var observatoryStation in observatorystationsTimeList)
            {
                var times = observatoryStation.Value.OrderBy(item => item).ToList();
                while (times.Any())
                {
                    var started = times.First();
                    var lastTime = started.Add(ObservatoryConstant.DefaultTimeForOneTimeReading);
                    var ended = times.FindLast(item => item <= lastTime);
                    times.Where(deleted => deleted <= lastTime).ToList().ForEach(item => times.Remove(item));

                    started = started.AddSeconds(-ObservatoryConstant.ObservatoryReadingRange);
                    ended = ended.AddSeconds(ObservatoryConstant.ObservatoryReadingRange);

                    ObservatoryReadingsRequest observatoryReadingsRequest = new ObservatoryReadingsRequest
                    {
                        StationId = observatoryStation.Key,
                        StartTime = started,
                        EndTime = ended,
                        IsProcessorCall =true
                    };
                    List<ObservatoryReading> observatoryResult;

                    if (isRigSite && cloudObservatoryService != null)
                    {
                        // RigSite environment - fetch from cloud WebApp API
                        observatoryResult = cloudObservatoryService.GetObservatoryReadingsFromCloud(
                         observatoryReadingsRequest);
                    }
                    else
                    {
                        // Cloud/other environment - use local database
                        observatoryResult = observatoryService.GetObservatoryReadings(observatoryStation.Key, started, ended);
                    }

                    if (observatoryResult != null && observatoryResult.Any())
                    {
                        observatories.MergeObservatoryData(new Dictionary<Guid, IList<ObservatoryReading>>
                        {
                            {observatoryStation.Key, observatoryResult}
                        });
                    }
                }
            }
            return observatories;
        }


        public static void MergeObservatoryData(this IDictionary<Guid, IList<ObservatoryReading>> observatories, IDictionary<Guid, IList<ObservatoryReading>> newObservatories)
        {
            if (newObservatories == null || !newObservatories.Any())
            {
                return;
            }
            foreach (var item in newObservatories)
            {
                if (item.Value == null || !item.Value.Any())
                {
                    continue;
                }
                if (!observatories.ContainsKey(item.Key))
                {
                    observatories.Add(item.Key, new List<ObservatoryReading>());
                }
                item.Value.ToList().ForEach(x => observatories[item.Key].Add(x));
            }
        }

    }
}
