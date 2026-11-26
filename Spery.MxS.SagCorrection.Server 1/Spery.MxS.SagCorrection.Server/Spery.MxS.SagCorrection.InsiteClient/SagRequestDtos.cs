using System.Collections.Generic;

namespace Spery.MxS.SagCorrection.InsiteClient
{
    // Plain request DTOs matching the server's SagCorrectionRequest JSON contract. Standalone:
    // no reference to the algorithm library. Serialized camelCase by the client.

    internal sealed class SagRequest
    {
        public List<SagComponent> Components { get; set; } = new List<SagComponent>();
        public List<SagHoleSection> HoleSections { get; set; } = new List<SagHoleSection>();
        public List<SagStation> Stations { get; set; } = new List<SagStation>();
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

    internal sealed class SagComponent
    {
        public string Kind { get; set; }
        public double BitDistance { get; set; }
        public double Od { get; set; }
        public double Id { get; set; }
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

    internal sealed class SagHoleSection
    {
        public double Distance { get; set; }
        public double GaugeInches { get; set; }
        public double Wob { get; set; }
        public double Length { get; set; }
        public double OvergaugeInches { get; set; }
    }

    internal sealed class SagStation
    {
        public double Depth { get; set; }
        public double RawInclination { get; set; }
        public double Azimuth { get; set; }
        public double Toolface { get; set; }
        public double GpToolface { get; set; } = -999.25;
        public double GpDeflection { get; set; } = -999.25;
        public double HoleSize { get; set; } = -999.25;
        public int SurveySource { get; set; }
        public double Time { get; set; }
    }
}
