using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Request model for submitting a single new CI row from the Agent.
    /// Used in the realtime IFS processing flow where only the newly arrived row
    /// is sent. MWD data (Azimuth, Depth, Inclination) is sourced from the RawSurvey table.
    /// </summary>
    public class IfsRealtimeRowRequest
    {
        public IfsWellInfo WellInfo { get; set; }

        public IfsLimitConfig LimitConfig { get; set; }

        public double Depth { get; set; }

        public double Inc { get; set; }

        public double? Az { get; set; }

        public DateTime? DateTime { get; set; }

        public bool StoreInputData { get; set; } = true;
    }
}
