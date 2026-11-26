using System;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsMwdSurvey
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double Az { get; set; }
        public double? North { get; set; }
        public double? East { get; set; }
        public double? TVD { get; set; }
        public double? DL { get; set; }
    }
}
