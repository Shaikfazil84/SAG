using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Helpers
{
    public class TimeHelper
    {
        private static string _timePartFormat = "h\\:mm\\:ss";

        private static string _dayPartFormat = "d\\.";

        private static readonly string UtcDisplayName = TimeZoneInfo.Utc.DisplayName;

        public static string GetTimeSpanString(long? ticks)
        {
            if (ticks == null)
                return null;
            string returnString = (ticks > 0 ? "-" : "+");
            TimeSpan timeSpan = -TimeSpan.FromTicks(ticks.Value);
            if (timeSpan.TotalDays >= 1 || timeSpan.TotalDays <= -1)
            {
                returnString += timeSpan.ToString(_dayPartFormat + _timePartFormat);
            }
            else
            {
                returnString += timeSpan.ToString(_timePartFormat);
            }
            return returnString;
        }
    }
}
