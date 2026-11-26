using System;
using System.Threading;
using MaxSurvey.Agent.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace MaxSurvey.Agent.Common.Helpers
{
    public class MemoryCleanerHelper : IMemoryCleanerHelper
    {
        private readonly ILogger<MemoryCleanerHelper> _logger;
        Timer _timer;
        int _timerRefreshTime = 300 * 1000; // 5 minute
        private long _thresholdMemorySize = 200 * 1024 * 1024; // 200 MB

        public MemoryCleanerHelper(ILogger<MemoryCleanerHelper> logger)
        {
            _logger = logger;
        }
        public void Initialize()
        {
            if (_timer == null)
            {
                _timer = new Timer(OnTimerEllapse, null, _timerRefreshTime, _timerRefreshTime);
            }
        }

        private void OnTimerEllapse(object value)
        {
            try
            {
                _timer.Change(int.MaxValue, int.MaxValue);
                var totalMemory = GC.GetTotalMemory(false);
                if (totalMemory > _thresholdMemorySize)
                {
                    _logger.LogInformation("Total available memory before collection: {0:N0}", System.GC.GetTotalMemory(false));
                    GC.Collect();
                    _logger.LogInformation("Total available memory after collection: {0:N0}", System.GC.GetTotalMemory(true));
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in Sperry.MxC.Core.Common.Helpers.MemoryCleanerHelper.OnTimerEllapse Method");
            }
            finally
            {
                _timer.Change(_timerRefreshTime, _timerRefreshTime);
            }
        }
    }
}
