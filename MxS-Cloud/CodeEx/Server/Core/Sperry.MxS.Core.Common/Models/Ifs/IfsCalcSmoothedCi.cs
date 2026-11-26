using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsCalcSmoothedCi - Stores smoothed CI data (median inclination per depth window).
    /// Part of the intermediate calculation output (Calc sheet Group 2).
    /// </summary>
    public class IfsCalcSmoothedCi
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double? IncSm { get; set; }

        public int? NMeas { get; set; }

        public double? AzSm { get; set; }

        public int? NMeasAz { get; set; }

        public IfsSession Session { get; set; }

        public IfsCalcSmoothedCi()
        {
            Id = Guid.NewGuid();
        }
    }
}
