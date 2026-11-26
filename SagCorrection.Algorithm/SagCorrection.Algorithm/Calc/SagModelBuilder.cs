using System.Collections.Generic;
using GenericBHAModel;
using SagCorrection.Algorithm.Models;

namespace SagCorrection.Algorithm.Calc
{
    /// <summary>
    /// Builds a configured <see cref="ComplexModel"/> from a portable <see cref="SagCorrectionRequest"/>.
    /// Mirrors the way the old app configures the engine from the drill string, hole, mud and tool
    /// settings — but entirely from in-memory data (no INSITE / database).
    /// </summary>
    internal static class SagModelBuilder
    {
        public static ComplexModel Build(SagCorrectionRequest request, out EngineArg arg)
        {
            ComplexModel model = new ComplexModel();

            model.ToolType = MapToolType(request.ToolType);

            // Build the component list in the EXACT captured order and assign it directly. Using
            // AddDrillCollar/AddStablizer would re-sort items by distance (e.g. the bit stabilizer
            // ahead of the collar at distance 0), which changes the force model. The setter also
            // rebuilds the component index.
            List<BaseItem> items = new List<BaseItem>(request.Components.Count);
            foreach (SagBhaComponent c in request.Components)
            {
                switch (c.Kind)
                {
                    case SagComponentKind.DrillCollar:
                        DrillCollar dc = new DrillCollar
                        {
                            bitDistance = c.BitDistance,
                            OD = c.Od * UnitConv.CONV_IF,
                            ID = c.Id * UnitConv.CONV_IF,
                            material = c.Material,
                            StiffFactor = 1.0,
                            E_B_Stress = c.EnduranceBendingStress,
                            YoungsModulus = c.YoungsModulus,
                        };
                        dc.Density = c.Weight;
                        items.Add(dc);
                        break;
                    case SagComponentKind.Stabilizer:
                        items.Add(new Stabilizer
                        {
                            bitDistance = c.BitDistance,
                            gauge = c.Gauge * UnitConv.CONV_IF,
                            numBlade = c.Blades,
                            stbType = MapStabilizer(c.StabilizerType),
                            bearing = c.Bearing,
                            removable = c.Removable,
                            force = c.Force,
                        });
                        break;
                    case SagComponentKind.Bend:
                        items.Add(new Bend
                        {
                            bitDistance = c.BitDistance,
                            angle = c.AngleDegrees * UnitConv.CONV_DR,
                        });
                        break;
                }
            }
            model.BHAComponents = items;

            model.HoleSizes = BuildHoleSizes(request.HoleSections);
            model.MudWeight = request.MudWeightPpg * UnitConv.CONV_GF;
            model.FormationIndex = request.FormationIndex;
            model.UsePseudoStab = request.UsePseudoStabilizers;

            if (model.GeoPilot != null)
                model.GeoPilot.IsEDL = request.GeoPilotIsEdl;
            if (model.Regulus != null && model.Regulus.ModelConfig != null)
            {
                model.Regulus.ModelConfig.Actuator = request.RegulusActuatorForce;
                model.Regulus.ModelConfig.ActuatorPos = request.RegulusActuatorPos;
                if (!string.IsNullOrEmpty(request.DdeMode))
                    model.Regulus.ModelConfig.DDEMode = request.DdeMode;
            }

            // Mirror the app's model setup (GetOriginalBHA): motor rotary mode, no Ouija board,
            // then estimate/trim the top component so the force model is bounded like the app's.
            if (model.Motor != null)
                model.Motor.RotaryMode = request.ToolType == SagToolType.MOTOR_ROT;
            model.UseOuijaBoard = false;

            model.EstimateTopComponent();
            model.CutWellboreToCutoffDepth();

            if (model.NumStab > 0 && request.HoleSections.Count > 0)
                model.GetStablizer(0).gauge = model.GetHoleSize(0);

            double sensorToBit = request.DepthUnitFactor != 0.0
                ? request.SurveyToBit / request.DepthUnitFactor
                : request.SurveyToBit;
            model.EstimateTopComponent(sensorToBit);

            model.SaveBHAConfig();

            arg = BuildArg(request);
            return model;
        }

        public static EngineArg BuildArg(SagCorrectionRequest request)
        {
            return new EngineArg
            {
                RSS = request.Rss,
                MaxBhaToolType = request.ToolType,
                MUtg = true,
                SurveyToBit = request.SurveyToBit,
                UtDepth = request.DepthUnitFactor,
                UtDls = request.DlsUnitFactor,
                CalcHoleSize = request.CalcHoleSize,
            };
        }

        private static List<HoleConfigData> BuildHoleSizes(List<SagHoleSection> sections)
        {
            List<HoleConfigData> list = new List<HoleConfigData>(sections.Count);
            foreach (SagHoleSection s in sections)
            {
                list.Add(new HoleConfigData
                {
                    distance = s.Distance,
                    gauge = s.GaugeInches * UnitConv.CONV_IF,
                    wob = s.Wob,
                    Length = s.Length,
                    overgauge = s.OvergaugeInches * UnitConv.CONV_IF,
                });
            }
            return list;
        }

        private static BHAToolType MapToolType(SagToolType t)
        {
            switch (t)
            {
                case SagToolType.MOTOR: return BHAToolType.Motor;
                case SagToolType.MOTOR_ROT: return BHAToolType.Motor;
                case SagToolType.GEOPILOT: return BHAToolType.GeoPilot;
                case SagToolType.EZPILOT: return BHAToolType.EZPilot;
                case SagToolType.VPILOT: return BHAToolType.VPilot;
                case SagToolType.REGULUS: return BHAToolType.Regulus;
                case SagToolType.ROTARY: return BHAToolType.Rotary;
                default: return BHAToolType.None;
            }
        }

        private static StbType MapStabilizer(SagStabilizerType t)
        {
            switch (t)
            {
                case SagStabilizerType.HighSide: return StbType.STAB_HSide;
                case SagStabilizerType.LowSide: return StbType.STAB_LSide;
                case SagStabilizerType.Pseudo: return StbType.STAB_Pseudo;
                case SagStabilizerType.Wellbore: return StbType.STAB_WB;
                default: return StbType.STAB_Stabilizer;
            }
        }
    }
}
