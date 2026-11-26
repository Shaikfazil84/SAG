using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class MaxSurveyServerObservatoryService
    {
        private IMxSDataProcessor _dataProcessor;
        private IMxSWaitObservatoryProcessor _waitObservatoryProcessor;
        
        public MaxSurveyServerObservatoryService(IMxSWaitObservatoryProcessor waitObservatoryProcessor, IMxSDataProcessor dataProcessor)
        {
            _waitObservatoryProcessor = waitObservatoryProcessor;
            _dataProcessor = dataProcessor;
        }

        public void OnStart()
        {
            try
            {
                Task.Factory.StartNew(_dataProcessor.Run);
                Task.Factory.StartNew(_waitObservatoryProcessor.Run);
            }
            catch (Exception)
            {
                //  _log.WriteEntry(string.Format("{0} start with exception.\r\n", SourceName, ex.FormatException()), EventLogEntryType.Error);
            }
        }

        public void OnStop()
        {
            try
            {
                if (_dataProcessor != null)
                {
                    _dataProcessor.Stop();
                }
                if (_waitObservatoryProcessor != null)
                {
                    _waitObservatoryProcessor.Stop();
                }
            }
            catch (Exception)
            {
                //   _log.WriteEntry(string.Format("{0} stop with exception.\r\n", SourceName, ex.FormatException()), EventLogEntryType.Error);
            }
        }
    }
}
