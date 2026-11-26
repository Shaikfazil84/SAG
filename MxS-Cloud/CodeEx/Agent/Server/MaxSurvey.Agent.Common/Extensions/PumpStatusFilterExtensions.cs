using MaxSurvey.Agent.Common.Enums;

namespace MaxSurvey.Agent.Common.Extensions
{
    public static class PumpStatusFilterExtensions
    {
        public static MxSSurveyPumpStatus AllowedPumpStatus(this MxSPumpStatusFilter filter)
        {
            switch (filter)
            {
                case MxSPumpStatusFilter.All:
                    return MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off;
                case MxSPumpStatusFilter.On:
                    return MxSSurveyPumpStatus.On;
                case MxSPumpStatusFilter.Off:
                    return MxSSurveyPumpStatus.Off;
                case MxSPumpStatusFilter.NAandOff:
                    return MxSSurveyPumpStatus.Off;
                default:
                    return MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off;
            }
        }
    }

}
