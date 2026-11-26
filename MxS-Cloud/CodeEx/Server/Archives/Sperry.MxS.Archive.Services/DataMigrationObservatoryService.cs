using Sperry.MxS.Archive.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Services
{
    public class DataMigrationObservatoryService
    {
        private IMxSDataMigrationProcessor _dataMigrationProcessor;
        public DataMigrationObservatoryService(IMxSDataMigrationProcessor dataMigrationProcessor)
        {
            _dataMigrationProcessor = dataMigrationProcessor;
        }
        public void OnStart()
        {
            try
            {
                Task.Factory.StartNew(_dataMigrationProcessor.Run);
            }
            catch { }
        }

        public void OnStop()
        {
            try
            {
                if (_dataMigrationProcessor != null)
                {
                    _dataMigrationProcessor.Stop();
                }
            }
            catch { }
        }
    }
}
