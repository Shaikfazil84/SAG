using System.Collections.Generic;

namespace MaxSurvey.Agent.Common.Models.Sag
{
    /// <summary>
    /// Agent-side payload for storing sag correction inputs. Property names mirror the WebApp
    /// SagProcessRequest contract (Core.Common) so JSON serialization matches. Stations are not sent.
    /// </summary>
    public class SagInputPayload
    {
        public SagWellInfoPayload WellInfo { get; set; } = new SagWellInfoPayload();

        public SagParametersPayload Parameters { get; set; } = new SagParametersPayload();

        public List<SagComponentPayload> Components { get; set; } = new List<SagComponentPayload>();

        public List<SagHoleSectionPayload> HoleSections { get; set; } = new List<SagHoleSectionPayload>();
    }

    public class SagWellInfoPayload
    {
        public string InsiteWellId { get; set; }

        public string RunNumber { get; set; }

        public string SerialNumber { get; set; }

        public string RecordName { get; set; }

        public string Description { get; set; }

        public string CreatedBy { get; set; }
    }

    public class SagParametersPayload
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

    public class SagComponentPayload
    {
        public string Kind { get; set; }

        public double BitDistance { get; set; }

        public double Od { get; set; }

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

    public class SagHoleSectionPayload
    {
        public double Distance { get; set; }

        public double GaugeInches { get; set; }

        public double Wob { get; set; }

        public double Length { get; set; }

        public double OvergaugeInches { get; set; }
    }
}
