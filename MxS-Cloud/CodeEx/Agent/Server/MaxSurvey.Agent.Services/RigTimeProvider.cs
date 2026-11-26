using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Infrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IRigTimeProvider))]
    public class RigTimeProvider : IRigTimeProvider
    {
        private readonly IPersistent _persistent;
        private IWellMonitor _wellMonitor;

        [ImportingConstructor]
        public RigTimeProvider(IPersistent persistent, IWellMonitor wellMonitor)
        {
            _persistent = persistent;
            _wellMonitor = wellMonitor;
        }

        public DateTime? GetRigDateTime()
        {
            DateTime? rigTime = GetRigTimeFromInSite();
            var information = _persistent.GetData<QueryRigTimeInformation>(GetQueryRigTimePath());
            if (information == null)
            {
                information = BuildDefaultQueryRigTimeInformation();
                return HandleRigTimeWhenNoReferenceTime(rigTime, information);
            }

            if (rigTime == null)
            {
                information.SurveyActive = false;
                _persistent.PersistentData(information, GetQueryRigTimePath());
                return null;
            }
            if (rigTime.Value == information.RigTime)
            {
                information.SurveyActive = false;
                _persistent.PersistentData(information, GetQueryRigTimePath());
                return null;
            }

            var now = DateTime.UtcNow;
            var actualTimespan = now - information.QueryTime;
            var rigTimespan = rigTime.Value - information.RigTime;
            information.QueryTime = now;
            information.RigTime = rigTime.Value;
            if (Math.Abs(actualTimespan.TotalSeconds - rigTimespan.TotalSeconds) > MxSConstants.StaleThreshold && information.SurveyActive)
            {
                information.SurveyActive = false;
                rigTime = null;
            }
            else
            {
                information.SurveyActive = true;
            }
            _persistent.PersistentData(information, GetQueryRigTimePath());

            return rigTime;
        }

        private string GetQueryRigTimePath()
        {
            return MxSConstants.QueryRigTimeInformationPath;
        }

        private DateTime? GetRigTimeFromInSite()
        {
            DataPacket packet = _wellMonitor.GetLastRow(MxSConstants.TimeDepthRecordName + "|" + MxSConstants.TimeDepthRecordDescription);
            return packet != null ? packet.RowDataTime : null;
        }

        private DateTime? HandleRigTimeWhenNoReferenceTime(DateTime? rigTime, QueryRigTimeInformation information)
        {
            DateTime? returnTime = null;
            if (rigTime != null)
            {
                Thread.Sleep(MxSConstants.InsiteTimeActiveTestWaitMiliSec);
                var newRigTime = GetRigTimeFromInSite();
                var newQueryTime = DateTime.UtcNow;
                if (newRigTime == rigTime)
                {
                    PersistentInactiveRigTime(rigTime, information);
                }
                else
                {
                    returnTime = HandleActiveRigTime(rigTime, information, newRigTime, newQueryTime);
                }
            }
            return returnTime;
        }

        private DateTime? HandleActiveRigTime(DateTime? rigTime, QueryRigTimeInformation information, DateTime? newRigTime, DateTime newQueryTime)
        {
            DateTime? returnTime = null;
            if (newRigTime != null)
            {
                if ((newRigTime.Value - rigTime.Value).TotalSeconds < MxSConstants.StaleThreshold)
                {
                    returnTime = rigTime;
                    PersistentActiveRigTime(information, newRigTime, newQueryTime);
                }
                else
                {
                    returnTime = newRigTime - (DateTime.UtcNow - information.QueryTime);
                    PersistentActiveRigTime(information, newRigTime, newQueryTime);

                }
            }
            return returnTime;
        }

        private void PersistentActiveRigTime(QueryRigTimeInformation information, DateTime? newRigTime, DateTime newQueryTime)
        {

            information.QueryTime = newQueryTime;
            information.RigTime = newRigTime.Value;
            information.SurveyActive = true;
            _persistent.PersistentData(information, GetQueryRigTimePath());
        }

        private void PersistentInactiveRigTime(DateTime? rigTime, QueryRigTimeInformation information)
        {
            information.RigTime = rigTime.Value;
            information.SurveyActive = false;
            _persistent.PersistentData(information, GetQueryRigTimePath());
        }

        private QueryRigTimeInformation BuildDefaultQueryRigTimeInformation()
        {
            return new QueryRigTimeInformation
            {
                QueryTime = DateTime.UtcNow,
                SurveyActive = false
            };
        }

        public void Dispose()
        { }
    }
}
