using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Common.Extensions
{
    public static class PumpStatusFilterExtensions
    {
        public static MxSSurveyPumpStatus AllowedPumpStatus(this MxSPumpStatusFilter filter)
        {
            return filter switch
            {
                MxSPumpStatusFilter.All => MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off,
                MxSPumpStatusFilter.On => MxSSurveyPumpStatus.On,
                MxSPumpStatusFilter.Off => MxSSurveyPumpStatus.Off,
                MxSPumpStatusFilter.NAandOff => MxSSurveyPumpStatus.Off,
                _ => MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off,
            };
        }
    }

}
