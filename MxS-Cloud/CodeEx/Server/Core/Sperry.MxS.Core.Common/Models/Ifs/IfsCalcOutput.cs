namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Intermediate calculation outputs — corresponds to the "Calc" sheet in Excel.
    /// </summary>
    public class IfsCalcOutput
    {
        public List<IfsFilteredCi> FilteredCi { get; set; } = new();
        public List<IfsSmoothedCi> SmoothedCi { get; set; } = new();
        public List<IfsInterpolatedMwd> InterpolatedMwd { get; set; } = new();
        public List<IfsTiedInc> TiedInc { get; set; } = new();
    }

    public class IfsFilteredCi
    {
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double? Az { get; set; }
    }

    public class IfsSmoothedCi
    {
        public double Depth { get; set; }
        public double? IncSm { get; set; }
        public int? NMeas { get; set; }
        public double? AzSm { get; set; }
        public int? NMeasAz { get; set; }
    }

    public class IfsInterpolatedMwd
    {
        public double Depth { get; set; }
        public double? IncInterp { get; set; }
        public double? AzInterp { get; set; }
    }

    public class IfsTiedInc
    {
        public double Depth { get; set; }
        public double IncSmTie { get; set; }
        public double? AzSmTie { get; set; }
    }
}
