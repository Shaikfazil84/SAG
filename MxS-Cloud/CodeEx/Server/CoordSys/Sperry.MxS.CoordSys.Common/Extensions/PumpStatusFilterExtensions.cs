using Sperry.MxS.CoordSys.Common.Enums;

namespace Sperry.MxS.CoordSys.Common.Extensions
{
    public static class PumpStatusFilterExtensions
    {
        public static MxSSurveyPumpStatus AllowedPumpStatus(this MxSPumpStatusFilter filter)
        {
            switch (filter)
            {
                case MxSPumpStatusFilter.All:
                    return MxSSurveyPumpStatus.NA | MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off;
                case MxSPumpStatusFilter.On:
                    return MxSSurveyPumpStatus.On;
                case MxSPumpStatusFilter.Off:
                    return MxSSurveyPumpStatus.Off;
                case MxSPumpStatusFilter.NAandOff:
                    return MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off;
                default:
                    return MxSSurveyPumpStatus.NA | MxSSurveyPumpStatus.On | MxSSurveyPumpStatus.Off;
            }
        }
    }

}
