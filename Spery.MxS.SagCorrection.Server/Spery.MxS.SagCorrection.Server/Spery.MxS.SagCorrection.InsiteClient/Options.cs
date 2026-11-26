namespace Spery.MxS.SagCorrection.InsiteClient
{
    /// <summary>
    /// Hard-coded inputs for the INSITE client. Only well / run / server identify the data; tool
    /// type is derived from the drillstring, and mud / hole config / survey-to-bit / survey &amp;
    /// toolface descriptions are read from the saved parameter set when <see cref="ParamDesc"/> is
    /// set. The remaining values are fallbacks used only when no parameter set is available.
    /// </summary>
    internal sealed class Options
    {
        // INSITE source (identifies the data)
        public string Server { get; set; }                       // empty => resolve via GetDefaultInsiteServer()
        public string Well { get; set; } = "PBU 11-09B";
        public int Run { get; set; } = 0600;                      // shown as 0600
        public string DrillStringDesc { get; set; } = "Drillstring";

        // Saved MaxBHA parameter set NAME (the name you typed in File -> Save Parameters, e.g.
        // "Test2"). The old app stores these under the drillstring description; the client looks up
        // that list and selects the set by this name to pull mud, hole config, survey-to-bit, and
        // the survey/toolface descriptions from INSITE.
        public string ParamDesc { get; set; } = "";

        // Tool configuration
        public string DdeMode { get; set; } = "LinearV3";

        // Calculation Option in the old app: false = Basic (simplified BHA, Regulus treated as
        // rotary), true = Advanced (full BHA, Regulus runs the DDE model).
        public bool Advanced { get; set; } = true;

        // Fallbacks used only when no saved parameter set is available (INSITE is in Metric units).
        public string SurveyDesc { get; set; } = "MaxSurvey";    // First Survey > Input
        public string ToolfaceDesc { get; set; } = "PCDC";       // First Survey > Sensor
        public double MudWeightPpg { get; set; } = 1080.0;       // Mud Wt. (kg/m3)
        public double SurveyToBit { get; set; } = 29.09;         // Svy to Bit (m)
        public double HoleGaugeInches { get; set; } = 155.575;   // Hole Size (mm)
        public double HoleLengthFt { get; set; } = 60.96;        // Hole section length (m)

        // Server target
        public string Url { get; set; } = "http://localhost:5000";
        public string Path { get; set; } = "/api/sagcorrection/correct";
        public bool Insecure { get; set; } = true;
    }
}
