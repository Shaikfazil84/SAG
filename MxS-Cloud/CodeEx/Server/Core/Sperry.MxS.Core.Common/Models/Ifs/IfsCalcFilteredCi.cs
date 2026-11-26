using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsCalcFilteredCi - Stores filtered CI readings that passed the spike filter.
    /// Part of the intermediate calculation output (Calc sheet Group 1).
    /// </summary>
    public class IfsCalcFilteredCi
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double Inc { get; set; }

        public double? Az { get; set; }

        public IfsSession Session { get; set; }

        public IfsCalcFilteredCi()
        {
            Id = Guid.NewGuid();
        }
    }
}
