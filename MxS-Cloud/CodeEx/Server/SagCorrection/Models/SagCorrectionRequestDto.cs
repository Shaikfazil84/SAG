using System.Collections.Generic;
using SagCorrection.Algorithm.Models;

namespace Spery.MxS.SagCorrection.Server.Models
{
    /// <summary>
    /// API request contract for a sag-correction run. Mirrors the algorithm library's
    /// <see cref="SagCorrectionRequest"/> so the public HTTP contract stays decoupled from the
    /// library's internal types. Enums are serialized as strings.
    /// </summary>
    public sealed class SagCorrectionRequestDto
    {
        /// <summary>BHA components ordered as supplied; distances are measured from the bit (ft).</summary>
        public List<SagBhaComponentDto> Components { get; set; } = new List<SagBhaComponentDto>();

        /// <summary>Hole sections (nearest the bit first).</summary>
        public List<SagHoleSectionDto> HoleSections { get; set; } = new List<SagHoleSectionDto>();

        /// <summary>Survey stations to correct (ordered by increasing depth).</summary>
        public List<SagSurveyStationDto> Stations { get; set; } = new List<SagSurveyStationDto>();

        /// <summary>Mud weight (ppg).</summary>
        public double MudWeightPpg { get; set; }

        /// <summary>Formation index (unitless).</summary>
        public double FormationIndex { get; set; }

        /// <summary>MaxBHA tool type.</summary>
        public SagToolType ToolType { get; set; }

        /// <summary>True for RSS tools (Geo-Pilot / Regulus).</summary>
        public bool Rss { get; set; }

        /// <summary>Use pseudo stabilizers to constrain the BHA within the wellbore.</summary>
        public bool UsePseudoStabilizers { get; set; } = true;

        /// <summary>Survey-sensor-to-bit distance (ft).</summary>
        public double SurveyToBit { get; set; }

        /// <summary>Dogleg unit factor.</summary>
        public double DlsUnitFactor { get; set; } = 1.0;

        /// <summary>Depth unit factor (1.0 when depths are in feet).</summary>
        public double DepthUnitFactor { get; set; } = 1.0;

        /// <summary>When true, the per-station hole size overrides the BHA hole gauge.</summary>
        public bool CalcHoleSize { get; set; }

        /// <summary>Geo-Pilot EDL flag (affects toolface handling for Geo-Pilot).</summary>
        public bool GeoPilotIsEdl { get; set; }

        /// <summary>Regulus actuator (pad) force used as the baseline before per-station scaling.</summary>
        public double RegulusActuatorForce { get; set; }

        /// <summary>Regulus actuator (pad) position index along the BHA.</summary>
        public double RegulusActuatorPos { get; set; }

        /// <summary>DDE calculation mode for Regulus ("LinearV3" = Advanced, "LinearV2"/"NonLinear" legacy).</summary>
        public string DdeMode { get; set; } = "LinearV3";
    }

    /// <summary>A single BHA component (drill collar, stabilizer or bend).</summary>
    public sealed class SagBhaComponentDto
    {
        public SagComponentKind Kind { get; set; }

        /// <summary>Distance from the bit (ft).</summary>
        public double BitDistance { get; set; }

        // Drill collar
        public double Od { get; set; }
        public double Id { get; set; }
        /// <summary>Density/weight passed to the engine.</summary>
        public double Weight { get; set; }
        public string Material { get; set; }
        public double EnduranceBendingStress { get; set; }
        public double YoungsModulus { get; set; } = 28260000;

        // Stabilizer
        public double Gauge { get; set; }
        public int Blades { get; set; }
        public SagStabilizerType StabilizerType { get; set; }
        public bool Bearing { get; set; }
        public bool Removable { get; set; } = true;
        public double Force { get; set; }

        // Bend
        public double AngleDegrees { get; set; }
    }

    /// <summary>A hole section used to configure the engine's hole sizes.</summary>
    public sealed class SagHoleSectionDto
    {
        /// <summary>Distance from the bit where this section starts (ft).</summary>
        public double Distance { get; set; }
        /// <summary>Hole gauge (in).</summary>
        public double GaugeInches { get; set; }
        /// <summary>Weight on bit for this section (lb).</summary>
        public double Wob { get; set; }
        /// <summary>Section length (ft).</summary>
        public double Length { get; set; }
        /// <summary>Overgauge amount (in).</summary>
        public double OvergaugeInches { get; set; }
    }

    /// <summary>A survey station to correct.</summary>
    public sealed class SagSurveyStationDto
    {
        /// <summary>False keeps the station as dogleg context without correcting it.</summary>
        public bool Calculate { get; set; } = true;

        /// <summary>Measured depth (ft).</summary>
        public double Depth { get; set; }
        /// <summary>Raw (measured) inclination in DEGREES.</summary>
        public double RawInclination { get; set; }
        /// <summary>Azimuth (deg).</summary>
        public double Azimuth { get; set; }
        /// <summary>Final toolface used by the math (deg) for motor/non-RSS tools.</summary>
        public double Toolface { get; set; }
        /// <summary>Geo-Pilot / Regulus toolface (deg); use -999.25 when absent.</summary>
        public double GpToolface { get; set; } = -999.25;
        /// <summary>Geo-Pilot / Regulus deflection; use -999.25 when absent.</summary>
        public double GpDeflection { get; set; } = -999.25;
        /// <summary>Hole size at this station (in); use -999.25 when absent.</summary>
        public double HoleSize { get; set; } = -999.25;
        /// <summary>Survey source code.</summary>
        public int SurveySource { get; set; }
        /// <summary>Time &amp; date value (as stored by the old app).</summary>
        public double Time { get; set; }
    }
}
