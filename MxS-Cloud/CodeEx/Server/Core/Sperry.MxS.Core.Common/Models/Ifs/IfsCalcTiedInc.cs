using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsCalcTiedInc - Stores smoothed CI inclination after MWD bias correction.
    /// Part of the intermediate calculation output (Calc sheet Group 4).
    /// </summary>
    public class IfsCalcTiedInc
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double IncSmTie { get; set; }

        public double? AzSmTie { get; set; }

        public IfsSession Session { get; set; }

        public IfsCalcTiedInc()
        {
            Id = Guid.NewGuid();
        }
    }
}
