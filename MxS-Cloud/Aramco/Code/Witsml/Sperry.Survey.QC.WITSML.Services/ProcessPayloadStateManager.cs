using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.WITSML.Services
{
    public class ProcessPayloadStateManager : IProcessPayloadStateManager
    {
        private ConcurrentDictionary<string, ProcessRequestPayload> _payloadsProcessed = new ConcurrentDictionary<string, ProcessRequestPayload>();

        public bool AddPayload(ProcessRequestPayload processRequestPayload)
        {
            if (!string.IsNullOrEmpty(processRequestPayload.WellboreInfo?.WellboreId?.Value))
            {
                if (!_payloadsProcessed.ContainsKey(processRequestPayload.WellboreInfo?.WellboreId?.Value))
                {
                    _payloadsProcessed.TryAdd(processRequestPayload.WellboreInfo?.WellboreId?.Value, processRequestPayload);
                    return true;
                }
                else
                {
                    if (_payloadsProcessed[processRequestPayload.WellboreInfo?.WellboreId?.Value].WellboreSurveys.Count < processRequestPayload.WellboreSurveys.Count)
                    {
                        _payloadsProcessed[processRequestPayload.WellboreInfo?.WellboreId?.Value] = processRequestPayload;
                        return true;
                    }
                }
            }
            return false;
        }

        public bool ClearPayload(string wellboreId)
        {
            if (_payloadsProcessed.ContainsKey(wellboreId))
            {
                ProcessRequestPayload processRequestPayload;
                return _payloadsProcessed.TryRemove(wellboreId, out processRequestPayload);
            }
            return false;
        }

        public void ClearAll()
        {
            _payloadsProcessed.Clear();
        }
    }
}
