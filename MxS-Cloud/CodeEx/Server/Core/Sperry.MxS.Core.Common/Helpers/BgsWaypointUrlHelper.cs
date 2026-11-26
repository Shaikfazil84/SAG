using System;

namespace Sperry.MxS.Core.Common.Helpers
{
    /// <summary>
    /// BGS serves IFR2 observatory files from a "data" directory and IFR1 waypoint files from an
    /// "IFRdata" directory on the same host, behind the same "IIFR Users" basic-auth realm.
    /// Only the trailing directory differs, so the IFR1 location is derived from the stored IFR2 URL.
    /// </summary>
    public static class BgsWaypointUrlHelper
    {
        private const string Ifr2Segment = "data/";
        private const string Ifr1Segment = "IFRdata/";

        /// <summary>
        /// Returns false when the URL does not follow the expected BGS layout, so callers can report
        /// a configuration problem rather than silently requesting a wrong address.
        /// </summary>
        public static bool TryGetIfr1Url(string ifr2Url, out string ifr1Url)
        {
            ifr1Url = null;

            if (string.IsNullOrWhiteSpace(ifr2Url))
            {
                return false;
            }

            string trimmed = ifr2Url.Trim();
            if (!trimmed.EndsWith("/", StringComparison.Ordinal))
            {
                trimmed += "/";
            }

            if (!trimmed.EndsWith(Ifr2Segment, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            ifr1Url = trimmed.Substring(0, trimmed.Length - Ifr2Segment.Length) + Ifr1Segment;
            return true;
        }
    }
}
