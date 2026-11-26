using System;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsFinalSurvey
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }
        public double Depth { get; set; }
        public double IncFinal { get; set; }
        public double? AzFinal { get; set; }
        public double? North { get; set; }
        public double? East { get; set; }
        public double? TVD { get; set; }
        public double? DL { get; set; }
        public bool IsMwdStation { get; set; }
    }
}
