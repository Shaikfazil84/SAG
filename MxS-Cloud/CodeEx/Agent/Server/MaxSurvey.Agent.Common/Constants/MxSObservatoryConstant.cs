using System;

namespace MaxSurvey.Agent.Common.Constants
{
    public class MxSObservatoryConstant
    {
        public const int ObservatoryReadingRange = 30;

        public static readonly TimeSpan DefaultTimeForOneTimeReading = new TimeSpan(31, 0, 0, 0);

        public const string ActiveWebsiteStatus = "Active";

        public const string StandbyWebsiteStatus = "Standby";
    }
}
