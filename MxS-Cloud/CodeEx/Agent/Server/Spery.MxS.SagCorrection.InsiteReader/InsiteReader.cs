using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Halliburton.INSITE.ClassAdi;
using GenericBHAModel;
using Sperry.Geometry.Common;
using Sperry.Geometry.Interfaces;
using Sperry.Geometry.Models;

namespace Spery.MxS.SagCorrection.InsiteReader
{
    /// <summary>Tool-specific config derived from the drillstring subtype.</summary>
    internal struct ToolConfig
    {
        public double RegulusActuatorForce;
        public double RegulusActuatorPos;
        public bool GeoPilotIsEdl;
    }

    /// <summary>
    /// Reads the real sag-correction inputs from INSITE (BHA from the Drillstring record, saved
    /// parameters, and the survey) and maps them to a <see cref="SagRequest"/> — the same payload
    /// the old desktop app fed the engine. x86 / net481, because the INSITE assemblies are x86.
    /// </summary>
    public sealed class InsiteReader
    {
        private readonly AdiDB _db = new AdiDB();
        private Options _options;

        public void Connect(string server)
        {
            if (string.IsNullOrEmpty(server))
                server = Sperry.Utilities.SperryUtils.GetDefaultInsiteServer();

            if (_db.IsConnected()) _db.Disconnect();
            _db.Initialize(server, true);
            if (!_db.IsConnected())
                throw new InvalidOperationException($"Could not connect to INSITE server '{server}'.");
        }

        public SagRequest BuildRequest(Options o)
        {
            _options = o;

            // GetParameterList (and other db.Well/db.Run-based reads) use the connection's current
            // well/run, so point the connection at the requested well/run explicitly.
            _db.Well = o.Well;
            _db.Run = InsiteConstants.GetRunFromInt(o.Run);

            // 1) Saved parameters (mud weight, hole config, survey descriptors, survey-to-bit).
            InputParameters par = LoadParameters(o);
            Console.WriteLine(par != null
                ? $"Loaded parameter set '{o.ParamDesc}' from INSITE."
                : "No saved parameter set; using the Options values for mud / survey-to-bit / hole.");

            // 2) BHA model from the INSITE "Drillstring" record. Tool type + tool-specific config
            //    (Regulus actuator, GeoPilot EDL) are derived from the drillstring subtype.
            ComplexModel bm = LoadBhaModel(o, out bool isRegulus, out string toolType, out ToolConfig toolCfg);

            // 3) Survey stations from the INSITE "Survey" record, with the same per-tool records the
            //    desktop app reads (GP toolface/deflection, ACAL hole size, internal tool offset).
            string surveyDesc = !string.IsNullOrEmpty(par?.InputDesc1) ? par.InputDesc1 : o.SurveyDesc;
            string tfDesc = !string.IsNullOrEmpty(par?.SensorDesc1) ? par.SensorDesc1 : o.ToolfaceDesc;
            if (string.IsNullOrEmpty(surveyDesc))
                throw new InvalidOperationException("No survey description available (no saved parameter set and no hard-coded default).");

            bool rss = IsRss(toolType);
            //var ctx = new SurveyReadContext
            //{
            //    Well = o.Well,
            //    Run = o.Run,
            //    SurveyDesc = surveyDesc,
            //    ToolfaceDesc = rss ? null : tfDesc,   // separate toolface dataset only for non-RSS
            //    Rss = rss,
            //    ToolfaceRec = !string.IsNullOrEmpty(par?.GPToolfaceRec) ? par.GPToolfaceRec : InsiteConstants.SurveyRecord.GPToolFace,
            //    GpToolfaceDesc = par?.GPToolfaceDesc,
            //    DeflectionRec = !string.IsNullOrEmpty(par?.GPDeflectionRec) ? par.GPDeflectionRec : InsiteConstants.SurveyRecord.GPDeflection,
            //    GpDeflectionDesc = par?.GPDeflectionDesc,
            //    HoleSizeDesc = (par != null && par.UseACAL) ? par.ACALDesc : null,
            //    StartDepth = par?.StartDepth1 ?? 0.0,
            //    EndDepth = par?.EndDepth1 ?? 0.0,
            //};
            //List<SagStation> stations = new SurveyReader(_db).Read(ctx);

            double depthUnitFactor = GetUnitFactor("Depth");

            // Mud / survey-to-bit / hole are read the same way the desktop app populates them:
            //   - Mud weight: saved parameter set when present, else the app's default of 10.0 ppg
            //     (SetDefaultBHA), NOT the raw Options kg/m3 placeholder.
            //   - Survey-to-bit: saved set, else the sensor's "Dist From Bit" bag (GetDistanceFromBit).
            //   - Hole: saved set, else the drillstring's hole geometry (bm.HoleSizes), else Options.
            double holeToInches = GetUnitFactor("Bit diameter") * UnitConv.CONV_IF;

            double mudPpg = par != null
                ? par.MudWeight / UnitConv.CONV_GF
                : InsiteConstants.DefaultMudWeightPpg;

            double surveyToBit;
            if (par != null && par.SvyToBit1 > 0)
                surveyToBit = par.SvyToBit1;
            else
            {
                // "Dist From Bit" bag is in base units; convert to display units (the server applies
                // DepthUnitFactor), mirroring the desktop app's GetDistanceFromBit() * m_utDepth.
                double distFromBit = GetDistanceFromBit(o.Well, o.Run, tfDesc) * depthUnitFactor;
                surveyToBit = distFromBit > 0 ? distFromBit : o.SurveyToBit;
            }

            // 4) Map to the request contract.
            var request = new SagRequest
            {
                ToolType = toolType,
                Rss = rss,
                MudWeightPpg = mudPpg,
                FormationIndex = bm.FormationIndex,
                UsePseudoStabilizers = bm.UsePseudoStab,
                SurveyToBit = surveyToBit,
                DdeMode = o.DdeMode,
                //Stations = stations,
                Components = MapComponents(bm),
                HoleSections = MapHoleSections(par, bm, holeToInches),
                RegulusActuatorForce = toolCfg.RegulusActuatorForce,
                RegulusActuatorPos = toolCfg.RegulusActuatorPos,
                GeoPilotIsEdl = toolCfg.GeoPilotIsEdl,
                // Unit factors from the INSITE unit set (same as the desktop app's arg.ut_depth / ut_DLS).
                DepthUnitFactor = depthUnitFactor,
                DlsUnitFactor = GetUnitFactor("Dogleg severity") / 100.0,
                CalcHoleSize = par != null && par.UseACAL,
            };

            return request;
        }

        /// <summary>Replicates the desktop app's m_ut* factors: the display value of 1.0 base unit.</summary>
        private double GetUnitFactor(string unitName)
        {
            try
            {
                var unit = new AdiUnitInfo(unitName);
                _db.QueryUnitInfo(unit, _db.QueryUnitOptionShortName(unitName));
                return unit.FromBase(1.0);
            }
            catch
            {
                return 1.0;
            }
        }

        /// <summary>
        /// Reads "Dist From Bit" from the sensor's "&lt;sensor&gt; Info" bag in INSITE (base units),
        /// mirroring the desktop app's GetDistanceFromBit. Returns 0 if unavailable.
        /// </summary>
        private double GetDistanceFromBit(string well, int run, string sensor)
        {
            if (string.IsNullOrEmpty(sensor)) return 0.0;
            double result = 0.0;
            try
            {
                AdiDataSet ads = new AdiDataSet(_db, sensor + " Info", "",
                    AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);
                ads.Well = well;
                ads.Run = InsiteConstants.GetRunFromInt(run);
                ads.RealTimeMode = false;
                ads.BagDataMode = true;
                ads.Mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);

                if (ads.Open())
                {
                    AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Read);
                    StringCollection ar = new StringCollection();
                    ar.Add("Dist From Bit");
                    bd.AddVariables(ar);
                    if (bd.Open() && bd.Read())
                        bd.GetValue(0, 0, ref result);
                }
                ads.Dispose();
            }
            catch { }
            return result;
        }

        private InputParameters LoadParameters(Options o)
        {
            if (string.IsNullOrEmpty(o.ParamDesc)) return null;

            // Mirror the old app: parameter sets are stored under the DRILLSTRING description, and
            // each set is identified by its Name (e.g. "Test2"). So look up the list by drillstring
            // description, then select the set whose Name matches ParamDesc.
            _db.Well = o.Well;
            _db.Run = InsiteConstants.GetRunFromInt(o.Run);
            List<InputParameters> list = InputParameters.GetParameterList(_db, o.DrillStringDesc);
            if (list == null || list.Count == 0) return null;

            return list.Find(p => p != null && string.Equals(p.Name, o.ParamDesc, StringComparison.OrdinalIgnoreCase));
        }

        private ComplexModel LoadBhaModel(Options o, out bool isRegulus, out string toolType, out ToolConfig toolCfg)
        {
            var reader = new InsiteDrillStringReader(true, 0.0) { DB = _db };
            IDrillString drillstring = reader.GetDrillStrings(o.Well, o.Run, o.DrillStringDesc);
            if (drillstring == null)
                throw new InvalidOperationException(
                    $"No Drillstring '{o.DrillStringDesc}' found for well '{o.Well}' run '{o.Run}'.");

            isRegulus = drillstring.ToolStringType == BHAToolType.Regulus;
            toolType = MapToolType(drillstring.ToolStringType);

            // Tool-specific config, derived from the drillstring subtype (same as the desktop app).
            // Read Regulus actuator force / pad index BEFORE any conversion of the drillstring.
            toolCfg = new ToolConfig();
            if (drillstring is RegulusString rs)
            {
                try { toolCfg.RegulusActuatorForce = Sperry.Drilling.iCruiseUtility.GetiCruisePadForce(rs.RegulusGUID); }
                catch { }
                try { toolCfg.RegulusActuatorPos = rs.GetRegulusPadIndex(); }
                catch { }

                // Basic mode: treat Regulus as a plain string so simplification and model building
                // do not run the Regulus pad logic (UpdateiCruisePad) on the reduced BHA. Advanced
                // mode keeps the Regulus string and builds the full DDE model.
                if (!o.Advanced)
                    drillstring = new OtherString { StringData = drillstring.StringData };
            }
            else if (drillstring is GeoPilotString gp)
            {
                toolCfg.GeoPilotIsEdl = gp.IsEDLOrHybrid;
            }

            // Basic mode collapses the raw drillstring into the reduced sag model (equivalent-stiffness
            // collars + preserved bends/stabilizers). Advanced mode keeps the full component detail.
            bool isEZPilot = drillstring.ToolStringType == BHAToolType.EZPilot;
            if (!o.Advanced)
                BhaSimplifier.Simplify(drillstring.StringData.BaseComponents, isEZPilot);

            var bm = new ComplexModel();
            // Advanced Regulus builds the full DDE model; Basic (or non-Regulus) does not.
            bool dde = o.Advanced && isRegulus;
            InsiteDrillStringReader.UpdateModelFromDrillString(bm, drillstring, dde);
            bm.EstimateTopComponent();

            // Match the desktop app: set the near-bit stabilizer's gauge/blades to the bit's, and
            // default any zero collar endurance bending stress.
            UpdateFirstStabilizerWithBit(bm, drillstring);

            // The desktop app always enables pseudo stabilizers before calculating.
            bm.UsePseudoStab = true;

            return bm;
        }

        /// <summary>
        /// Port of the desktop app's UpdateFirstStabilizerWithBit: if the first stabilizer sits at
        /// the bit (bitDistance ~ 0), set its gauge/blades to the bit's size/blade count, and default
        /// any collar with zero endurance bending stress.
        /// </summary>
        private static void UpdateFirstStabilizerWithBit(ComplexModel bm, IDrillString drillString)
        {
            var comps = bm.BHAComponents;
            if (comps == null) return;

            int i = comps.FindIndex(bi => bi.GetType() == typeof(Stabilizer));
            if (i < 0 || Math.Abs(comps[i].bitDistance) > 0.0001) return;

            var newItems = new List<BaseItem>();
            var dup = ((Stabilizer)comps[i]).Duplicate() as Stabilizer;
            dup.gauge = drillString.StringData.BitSize;
            dup.numBlade = drillString.StringData.BitBladeCount;
            for (int j = 0; j < comps.Count; j++)
            {
                var du = comps[j].Duplicate();
                if (du is DrillCollar dc && dc.E_B_Stress <= 0.00001)
                    dc.E_B_Stress = dc.material == "Steel" ? 5760037 : 4320028;
                newItems.Add(j == i ? dup : du);
            }

            bm.BHAComponents = newItems;
            bm.SaveBHAConfig();
        }

        /// <summary>Maps the INSITE drillstring tool type to the server's SagToolType string,
        /// mirroring how the desktop app derives the tool type from the drillstring subtype.</summary>
        private static string MapToolType(BHAToolType t)
        {
            switch (t)
            {
                case BHAToolType.Motor: return "MOTOR";
                case BHAToolType.GeoPilot: return "GEOPILOT";
                case BHAToolType.EZPilot: return "EZPILOT";
                case BHAToolType.VPilot: return "VPILOT";
                case BHAToolType.Regulus: return "REGULUS";
                default: return "ROTARY"; // Rotary / None
            }
        }

        private static List<SagComponent> MapComponents(ComplexModel bm)
        {
            var components = new List<SagComponent>();
            foreach (BaseItem item in bm.BHAComponents)
            {
                if (item is DrillCollar dc)
                {
                    components.Add(new SagComponent
                    {
                        Kind = "DrillCollar",
                        BitDistance = dc.bitDistance,
                        Od = dc.OD / UnitConv.CONV_IF,
                        Id = dc.ID / UnitConv.CONV_IF,
                        Weight = dc.Density,
                        Material = dc.material,
                        EnduranceBendingStress = dc.E_B_Stress,
                        YoungsModulus = dc.YoungsModulus,
                    });
                }
                else if (item is Stabilizer stb)
                {
                    components.Add(new SagComponent
                    {
                        Kind = "Stabilizer",
                        BitDistance = stb.bitDistance,
                        Gauge = stb.gauge / UnitConv.CONV_IF,
                        Blades = stb.numBlade,
                        StabilizerType = MapStab(stb.stbType),
                        Bearing = stb.bearing,
                        Removable = stb.removable,
                        Force = stb.force,
                    });
                }
                else if (item is Bend bend)
                {
                    components.Add(new SagComponent
                    {
                        Kind = "Bend",
                        BitDistance = bend.bitDistance,
                        AngleDegrees = bend.angle * UnitConv.CONV_RD,
                    });
                }
            }
            return components;
        }

        private List<SagHoleSection> MapHoleSections(InputParameters par, ComplexModel bm, double holeToInches)
        {
            var sections = new List<SagHoleSection>();

            // Priority: saved parameter set's hole config.
            if (par != null && par.HoleConfig != null && par.HoleConfig.Count > 0)
            {
                foreach (HoleConfigData h in par.HoleConfig)
                {
                    sections.Add(new SagHoleSection
                    {
                        Distance = h.distance,
                        GaugeInches = h.gauge / UnitConv.CONV_IF,
                        Wob = h.wob,
                        Length = h.Length,
                        OvergaugeInches = h.overgauge / UnitConv.CONV_IF,
                    });
                }
                return sections;
            }

            // No saved set: use the hole geometry read from the drillstring record (bm.HoleSizes,
            // set by InsiteDrillStringReader.UpdateModelFromDrillString from StringData.BoreHoleList),
            // exactly as the desktop app's golden export does. gauge is in base units (ft) -> inches.
            if (bm != null && bm.HoleSizes != null && bm.HoleSizes.Count > 0)
            {
                foreach (HoleConfigData h in bm.HoleSizes)
                {
                    sections.Add(new SagHoleSection
                    {
                        Distance = h.distance,
                        GaugeInches = h.gauge / UnitConv.CONV_IF,
                        Wob = h.wob,
                        Length = h.Length,
                        OvergaugeInches = h.overgauge / UnitConv.CONV_IF,
                    });
                }
                return sections;
            }

            // Otherwise a single Options hole section, matching the desktop app's single-hole mode:
            // gauge converted from display units to inches (222 mm -> 8.740 in), Length left at 0.
            double gaugeIn = (_options != null && holeToInches != 0) ? _options.HoleGaugeInches / holeToInches : 0.0;
            sections.Add(new SagHoleSection
            {
                Distance = 0.0,
                GaugeInches = gaugeIn,
                Wob = 0.0,
                Length = 0.0,
                OvergaugeInches = 0.0,
            });

            return sections;
        }

        private static bool IsRss(string toolType)
        {
            return string.Equals(toolType, "GEOPILOT", StringComparison.OrdinalIgnoreCase)
                || string.Equals(toolType, "REGULUS", StringComparison.OrdinalIgnoreCase);
        }

        private static string MapStab(StbType t)
        {
            switch (t)
            {
                case StbType.STAB_HSide: return "HighSide";
                case StbType.STAB_LSide: return "LowSide";
                case StbType.STAB_Pseudo: return "Pseudo";
                case StbType.STAB_WB: return "Wellbore";
                default: return "Stabilizer";
            }
        }
    }
}
