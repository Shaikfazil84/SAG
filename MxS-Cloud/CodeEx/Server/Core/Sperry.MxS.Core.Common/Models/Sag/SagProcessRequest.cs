namespace Sperry.MxS.Core.Common.Models.Sag
{
    /// <summary>
    /// Submission contract for storing Sag Correction inputs.
    /// Sent by the Agent to WebApp (Sag/ProcessSagInputs) and forwarded to DataProvider (Sag/SaveSagInputs).
    /// Stations are intentionally not included in Phase 1.
    /// </summary>
    public class SagProcessRequest
    {
        public SagWellInfo WellInfo { get; set; } = new SagWellInfo();

        public SagParameters Parameters { get; set; } = new SagParameters();

        public List<SagComponentDto> Components { get; set; } = new List<SagComponentDto>();

        public List<SagHoleSectionDto> HoleSections { get; set; } = new List<SagHoleSectionDto>();
    }

    /// <summary>
    /// Identifies the well/run the inputs belong to. Well is resolved by GUID when provided,
    /// otherwise by InsiteWellId; run by RunNumber (+ SerialNumber when provided).
    /// </summary>
    public class SagWellInfo
    {
        public Guid? WellId { get; set; }

        public string InsiteWellId { get; set; }

        public string RunNumber { get; set; }

        public string SerialNumber { get; set; }

        public string RecordName { get; set; }

        public string Description { get; set; }

        public string CreatedBy { get; set; }
    }

    /// <summary>
    /// Run-level sag parameters (everything in the sag request that is not a component or hole section).
    /// </summary>
    public class SagParameters
    {
        public double MudWeightPpg { get; set; }

        public double FormationIndex { get; set; }

        public string ToolType { get; set; }

        public bool Rss { get; set; }

        public bool UsePseudoStabilizers { get; set; } = true;

        public double SurveyToBit { get; set; }

        public double DlsUnitFactor { get; set; } = 1.0;

        public double DepthUnitFactor { get; set; } = 1.0;

        public bool CalcHoleSize { get; set; }

        public bool GeoPilotIsEdl { get; set; }

        public double RegulusActuatorForce { get; set; }

        public double RegulusActuatorPos { get; set; }

        public string DdeMode { get; set; } = "LinearV3";
    }

    public class SagComponentDto
    {
        public string Kind { get; set; }

        public double BitDistance { get; set; }

        public double Od { get; set; }

        /// <summary>Component inner diameter (sag request field 'Id').</summary>
        public double InnerDiameter { get; set; }

        public double Weight { get; set; }

        public string Material { get; set; }

        public double EnduranceBendingStress { get; set; }

        public double YoungsModulus { get; set; }

        public double Gauge { get; set; }

        public int Blades { get; set; }

        public string StabilizerType { get; set; }

        public bool Bearing { get; set; }

        public bool Removable { get; set; }

        public double Force { get; set; }

        public double AngleDegrees { get; set; }
    }

    public class SagHoleSectionDto
    {
        public double Distance { get; set; }

        public double GaugeInches { get; set; }

        public double Wob { get; set; }

        public double Length { get; set; }

        public double OvergaugeInches { get; set; }
    }
}
