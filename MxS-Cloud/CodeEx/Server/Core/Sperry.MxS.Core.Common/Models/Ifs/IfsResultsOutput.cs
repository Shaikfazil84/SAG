namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Final output — merged survey (IFS + MWD) with 3D positions.
    /// </summary>
    public class IfsResultsOutput
    {
        public bool TieMWD { get; set; }
        public List<IfsFinalSurveyRow> FinalSurvey { get; set; } = new();
        public List<IfsMwdReferenceRow> MwdReferenceSurvey { get; set; } = new();
    }

    public class IfsFinalSurveyRow
    {
        public double Depth { get; set; }
        public double IncFinal { get; set; }
        public double? AzFinal { get; set; }
        public double? North { get; set; }
        public double? East { get; set; }
        public double? TVD { get; set; }
        public double? DL { get; set; }
        public bool IsMwdStation { get; set; }
    }

    public class IfsMwdReferenceRow
    {
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double Az { get; set; }
        public double? North { get; set; }
        public double? East { get; set; }
        public double? TVD { get; set; }
        public double? DL { get; set; }
    }
}
