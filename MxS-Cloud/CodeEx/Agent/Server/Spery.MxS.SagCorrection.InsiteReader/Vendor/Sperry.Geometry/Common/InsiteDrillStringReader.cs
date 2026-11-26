
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sperry.Drilling;
using Halliburton.INSITE.ClassAdi;
using Sperry.Geometry.Interfaces;
using Sperry.Geometry.Models;
using GenericBHAModel;

namespace Sperry.Geometry.Common
{
    public class InsiteDrillStringReader : IDrillStringReader
    {
        private const double FtToInch = 12.0;

        private double _inclination = 5.0;
        //private double _utAngle = 1.0; // deault from MaxBHA

        private SortedList<double, BHABaseComponent> _components = new SortedList<double, BHABaseComponent>();
        private DrillStringData _output = new DrillStringData();

        private bool BaseComponentBreakDown { get; set; }

        public AdiDB DB { get; set; }

        public InsiteDrillStringReader(bool compBreakDown, double inclination = 5.0)
        {
            BaseComponentBreakDown = compBreakDown;
            this._inclination = inclination;
        }

        public static void UpdateModelFromDrillString(ComplexModel bm, IDrillString drillstring, bool dde = false)
        {
            var ds = drillstring.StringData;
            bm.Reset();
            bm.ToolType = drillstring.ToolStringType;

            Hashtable matTable = new Hashtable();

            var compList = ds.BaseComponents;
            //var compList = ds.GetDDEComponents();
            if (drillstring.ToolStringType == BHAToolType.Regulus)
            {
                //compList = ds.GetDDEComponents();
                var regulus = drillstring as RegulusString;
                regulus.UpdateiCruisePad();

                bm.Regulus.ModelConfig.Actuator = 2000;
                bm.Regulus.ModelConfig.ActuatorPos = regulus.GetRegulusPadIndex();
            }

            if (dde) compList = ds.GetDDEComponents();

            for (int i = 0; i < compList.Count; i++)
            {
                var comp = compList[i];

                if (comp.ComponentType == BhaComponentBaseType.Collar ||
                    comp.ComponentType == BhaComponentBaseType.StabilizeCollar)	//Collar
                {
                    string material = "Steel";
                    if (comp.NonMagnetic) material = "NonMagnetic";

                    double ebstress = comp.EBStress;

                    if (matTable.ContainsKey(material))
                    {
                        MaterialData mat = matTable[material] as MaterialData;
                        if (mat != null)
                            ebstress = mat.m_fEBStress;
                    }
                    else
                    {
                        MaterialData mat = UtilsGeometry.GetMaterialData(material);
                        matTable.Add(material, mat);
                    }

                    bm.AddDrillCollar(comp.Position, comp.Param0, comp.ID, comp.Density, material, comp.EBStress, comp.YoungsModulus);
                    if (comp.ComponentType == BhaComponentBaseType.StabilizeCollar)
                        bm.AddStablizer(comp.Position + comp.Length, comp.Param0, comp.Blade, StbType.STAB_Stabilizer);
                    //  Debug.WriteLine("  Distance: " + comp.position * m_utDepth + "   OD: " + comp.param1 * m_utDiameter + "   ID: " + comp.param2 * m_utDiameter + "dens: " + comp.param3 + " Type :" + comp.type.ToString() + " mat: " + material );
                }
                else if (comp.ComponentType == BhaComponentBaseType.Stabilizer)	//Stab/Pad
                {
                    if (comp.Pad)
                    {
                        if (drillstring.ToolStringType == BHAToolType.EZPilot)
                            bm.AddStablizer(comp.Position, comp.Param0, comp.Blade, StbType.STAB_HSide, true);
                        else if (drillstring.ToolStringType == BHAToolType.VPilot)
                            bm.AddStablizer(comp.Position, comp.Param0, comp.Blade, StbType.STAB_HSide, false);
                        else
                            bm.AddStablizer(comp.Position, comp.Param0, comp.Blade, StbType.STAB_LSide);
                    }
                    else
                    {
                        var pos = comp.Position;
                        //if (comp.IsBitSleeve) pos += comp.Length / 2;
                        bm.AddStablizer(pos, comp.Param0, comp.Blade, StbType.STAB_Stabilizer);
                    }

                    //Debug.WriteLine("  Distance: " + comp.position * m_utDepth + "   Gauge: " + comp.param1 * m_utDiameter + "   Blade: " + comp.param2 + " Type :" + comp.type.ToString());
                }
                else if (comp.ComponentType == BhaComponentBaseType.Bend)			//Bend
                {
                    bm.AddBend(comp.Position, comp.Param0);
                    //Debug.WriteLine("  Distance: " + comp.position * m_utDepth + "   Gauge: " + comp.param1 * m_utDiameter + comp.type.ToString());
                }
            }
            bm.Motor.MotorPosition = drillstring.MotorPositon;
            bm.HoleSizes = drillstring.StringData.BoreHoleList;
            bm.CutWellboreToCutoffDepth();

            bm.SaveBHAConfig();
        }

        private void UpdateHoleSectionLength(DrillStringData drillstring, double totallengthorPos)
        {
            if (drillstring.BoreHoleList.Count > 0)
            {
                // Fix for CS1612: copy, modify, and re-assign the struct
                var last = drillstring.BoreHoleList[drillstring.BoreHoleList.Count - 1];
                last.Length = totallengthorPos - drillstring.BoreHoleList.Sum(h => h.Length);
                drillstring.BoreHoleList[drillstring.BoreHoleList.Count - 1] = last;
            }
        }

        //public List<HoleConfigData> UpdateHoleSectionLengths(string well, int run, string description, double bitdepth, List<HoleConfigData> holeDepth)
        //{
        //    double casingLen = 0;
        //    try
        //    {
        //        var reader = new GeometryReader();
        //        List<HoleConfigData> holeSections = new List<HoleConfigData>();
        //        string szError = "";
        //        if (reader.Open(DB, EnumGeometryReader.geoBorehole, well, run, description, ref szError))
        //        {
        //            foreach (BHComponent bhComp in reader)
        //            {
        //                holeSections.Add(bhComp);
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine(szError);
        //        }
        //    }
        //    catch
        //    {
        //    }
        //    return casingLen;
        //}


        public double GetCasingLength(string well, int run, string description)
        {
            double casingLen = 0;
            try
            {
                var reader = new GeometryReader();

                string szError = "";
                if (reader.Open(DB, EnumGeometryReader.geoBorehole, well, run, description, ref szError))
                {
                    foreach (BHComponent bhComp in reader)
                    {
                        if (bhComp.Category == "Casing")
                        {
                            double cl = 0;
                            try
                            {
                                cl = Convert.ToDouble(bhComp.Parameters["Length"].Base);
                            }
                            catch
                            {
                                cl = 0;
                            }
                            casingLen += cl;
                        }
                    }
                }
                else
                {
                    Console.WriteLine(szError);
                }
            }
            catch
            {
            }
            return casingLen;
        }

        public double GetRiserLength(string well, int run, string description)
        {
            double riserLen = 0;
            try
            {
                var reader = new GeometryReader();

                string szError = "";
                if (reader.Open(DB, EnumGeometryReader.geoBorehole, well, run, description, ref szError))
                {
                    foreach (BHComponent bhComp in reader)
                    {
                        if (bhComp.Category == "Riser")
                        {
                            double cl = 0;
                            try
                            {
                                cl = Convert.ToDouble(bhComp.Parameters["Length"].Base);
                            }
                            catch
                            {
                                cl = 0;
                            }
                            riserLen += cl;
                        }
                    }
                }
                else
                {
                    Console.WriteLine(szError);
                }
            }
            catch
            {
            }
            return riserLen;
        }

        public IDrillString GetDrillStrings(string well, int run, string description)
        {
            try
            {
                var reader = new GeometryReader();

                string szError = "";
                if (reader.Open(DB, EnumGeometryReader.geoDrillstring, well, run, description, ref szError))
                {
                    var ds = this.ComponentToBase(reader);
                    ds.StringData.CasingLength = this.GetCasingLength(well, run, "Borehole");
                    ds.StringData.RiserLength = this.GetRiserLength(well, run, "Borehole");
                    return ds;
                }
                else
                {
                    Console.WriteLine(szError);
                    return null;
                }

            }
            catch
            {
                throw new Exception("Fail to load drillstring");
            }
        }

        private IDrillString ComponentToBase(GeometryReader reader)
        {
            string compName = "";
            double prevPos = 0, pos = 0;

            IDrillString drillstring = null;
            _output = new DrillStringData();

            try
            {
                bool iCruise = IsDDEiCruiseString(reader);
                foreach (DSComponent dsComp in reader)
                {
                    compName = dsComp.Name;
                    if (iCruise && dsComp.Class == "Bit")
                    {
                        var bcomps = GetBaseComponentsOfBit(pos, dsComp);
                        for (int i = 0; i < bcomps.Count; i++)
                        {
                            bool ifCreateStab = i == bcomps.Count - 1;
                            prevPos = AddDSComponentToDrillString(compName, ref pos, ref drillstring, dsComp, bcomps[i], ifCreateStab);
                        }
                    }
                    else
                    {
                        var baseComp = this.GetBaseComp(pos, dsComp);
                        prevPos = AddDSComponentToDrillString(compName, ref pos, ref drillstring, dsComp, baseComp);
                    }
                }
            }
            catch (Exception ex)
            {
                _output.ErrorMessage = ex.Message + "\n\n Target site: " + ex.TargetSite + "\n\n Source : " + ex.Source + "\n\n Inner Ex: " + ex.InnerException + "\n\nComponent: " + compName;
                return new OtherString() { StringData = _output };
            }

            _output.Successful = true;
            _output.BaseComponents = _components.Values.ToList();

            if (drillstring == null)
            {
                drillstring = new OtherString { StringData = _output };
            }
            return drillstring;
        }

        private double AddDSComponentToDrillString(string compName, ref double pos, ref IDrillString drillstring, DSComponent dsComp, BHABaseComponent baseComp, bool ifCreateStabilizer = true)
        {
            double prevPos;
            _output.ComponentNames.Add(compName);
            if (ifCreateStabilizer)
            {
                CheckForBends(dsComp, pos);
                CheckForStabilizers(dsComp, pos);
            }

            if (BaseComponentBreakDown)
            {
                if (dsComp.Class == "Motor" || dsComp.Class == "Turbine" || dsComp.Class == "Reamer")
                {
                    if (drillstring == null)
                    {
                        var motorString = new MotorString() { StringData = _output };

                        _output.StringType = BHAToolType.Motor;
                        ComponentToBaseMotorTurbine(motorString, pos, dsComp, baseComp);
                        drillstring = motorString;
                    }
                    else
                    {
                        baseComp.IsComplex = CheckForToolSections(dsComp, pos, baseComp.Length, baseComp.EBStress);
                        if (!baseComp.IsComplex)
                        {
                            AddBhaToComponents(pos, dsComp, baseComp);
                        }
                    }

                    drillstring.MotorPositon = pos;

                }
                else if (dsComp.Class == "Rotary Steerable")
                {
                    double gauge = ComputeGauge(dsComp);
                    if (dsComp.Category == "EZ-Pilot")        //RST
                    {
                        var epString = new EZPilotString() { StringData = _output };

                        ComponentToBaseEZPilot(epString, pos, dsComp, gauge, baseComp);
                        drillstring = epString;
                    }
                    else if (dsComp.Category == "Geo-Pilot")      //Geo-Pilot
                    {
                        if (dsComp.Name.Contains("Flex Collar"))
                        {
                            //ComponentToBaseGioPilot(null, pos, dsComp, gauge, baseComp);
                            baseComp.IsComplex = CheckForToolSections(dsComp, pos, baseComp.Length, baseComp.EBStress);
                        }
                        else
                        {
                            var gs = new GeoPilotString() { StringData = _output, };

                            ComponentToBaseGeoPilot(gs, pos, dsComp, gauge, baseComp);
                            drillstring = gs;
                        }
                    }
                    else if (dsComp.Category == "Regulus" || dsComp.Category == "iCruise")     //Regulus/iCruise
                        {
                        if (dsComp.Name.Contains("Flex Sub"))
                        {
                            drillstring = new OtherString { StringData = _output };
                            baseComp.IsComplex = CheckForToolSections(dsComp, pos, baseComp.Length, baseComp.EBStress);
                        }
                        else
                        {
                            var gs = new RegulusString() { StringData = _output, };

                            var rs = CheckCompPropertyValue(dsComp, "iCruise RstrSiz");
                            gs.RestrictorSize = Convert.ToInt32(rs * 12 * 32);       //convert to 1/32 in

                            gs.TurbineStage = CheckCompPropertyOptionValue(dsComp, "TurbineStage").ToUpper();
                            gs.TurbineConfig = CheckCompPropertyOptionValue(dsComp, "TurbineConfig").ToUpper();
                            gs.CerebroOption = CheckCompPropertyOptionValue(dsComp, "CerebroOption").ToUpper();

                            ComponentToBaseRegulus(gs, pos, dsComp, baseComp);
                            drillstring = gs;
                        }
                    }
                    else if (dsComp.Category == "GXT Motors")
                    {
                        //drillstring = new MotorString() { StringData = _output };
                        ComponentToBaseGXTMotors(pos, dsComp, baseComp);
                        //_output.StringType = DrillStringType.Motor;
                    }
                }
                else if (dsComp.Class == "Vertical Drilling")
                {
                    var vs = new VPilotString() { StringData = _output };
                    ComponentToBaseVertocalDrilling(vs, pos, dsComp, baseComp);
                    drillstring = vs;
                }
                else if (dsComp.Class != "Bore Hole" && dsComp.Class != "Coil Tubing")        //All Drill Collar
                {
                    ComponentToBaseAllOthersNonBoreholeCoilTubing(pos, dsComp, baseComp);
                }
            }
            else
            {
                AddComponentByCategory(pos, dsComp, baseComp);
            }

            if (ifCreateStabilizer)
                CreateStabilizerOrBend(pos, dsComp, baseComp.Length);

            prevPos = pos;
            pos += baseComp.Length;
            return prevPos;
        }
        
        private List<BHABaseComponent> GetBaseComponentsOfBit(double pos, DSComponent dsComp)
        {
            _output.BitTfa = CheckCompPropertyValue(dsComp, "Bit TFA") * 144; //convert to in2
            _output.BitLength = CheckCompPropertyValue(dsComp, "Length");

            var objBit = dsComp.Parameters["Model"].Base;
            if (objBit != null) _output.BitModel = Convert.ToString(objBit);
            objBit = dsComp.Parameters["Serial Number"].Base;
            if (objBit != null) _output.BitSerialNum = Convert.ToString(objBit);

            Console.WriteLine($"Bit Model {_output.BitModel}    Serial Number: {_output.BitSerialNum}   TFA: {_output.BitTfa}");



            double bitProfHeight = CheckBitProfileHeight(dsComp);
            var baseComp = GetBaseComp(pos, dsComp);
            List<BHABaseComponent> comps = new List<Models.BHABaseComponent>();
            if (bitProfHeight == 0 || bitProfHeight >= baseComp.Length)
            {
                var obj = dsComp.Parameters["Gauge"].Base;
                if (obj != null) baseComp.Param0 = Convert.ToDouble(obj);

                comps.Add(baseComp);
            }
            else
            {
                baseComp.Length = bitProfHeight;
                baseComp.Position = pos;
                //baseComp.Name = "Bit Profile";
                var obj = dsComp.Parameters["Gauge"].Base;
                if (obj != null) baseComp.Param0 = Convert.ToDouble(obj);

                var baseBit = GetBaseComp(pos, dsComp);
                baseBit.Length -= bitProfHeight;
                baseBit.Position = pos + bitProfHeight;

                comps.Add(baseComp);
                comps.Add(baseBit);
            }
            return comps;
        }

        private bool IsDDEiCruiseString(GeometryReader reader)
        {
            foreach (DSComponent dsComp in reader)
            {
                //if (dsComp.Class == "Rotary Steerable" && (dsComp.Category == "Regulus" || dsComp.Category == "iCruise"))
                if ((dsComp.Category == "Regulus" || dsComp.Category == "iCruise") && !dsComp.Name.Contains("Flex Sub"))
                {
                    return true;
                }
            }
            return false;
        }

        private double CheckCompPropertyValue(DSComponent comp, string propName)
        {
            double t = 0;
            try
            {
                object obj = comp.Parameters[propName].Base;
                t = obj != null ? Convert.ToDouble(obj) : 0;
            }
            catch
            {
                _output.DataIncorrectWarning += comp.Name + $" does not have Bit {propName} entered.\n";
                t = 0;
            }
            return t;
        }

        private string CheckCompPropertyOptionValue(DSComponent comp, string propName)
        {
            string t = string.Empty;
            try
            {
                object obj = comp.Parameters[propName].Option;
                t = obj != null ? obj.ToString() : string.Empty;
            }
            catch
            {
                _output.DataIncorrectWarning += comp.Name + $" does not have Bit {propName} entered.\n";
                t = string.Empty;
            }
            return t;
        }

        private double CheckBitProfileHeight(DSComponent comp)
        {
            double t = 0;
            try
            {
                if (comp.Class == "Bit")
                {
                    object obj = comp.Parameters["BitProfHeight"].Base;
                    t = obj != null ? Convert.ToDouble(obj) : 0;
                    if (t <= 0)
                        _output.DataIncorrectWarning += comp.Name + " does not have Bit profile Height entered.\n";
                }
            }
            catch
            {
                _output.DataIncorrectWarning += comp.Name + " does not have Bit profile Height entered.\n";
                t = 0;
            }
            return t;
        }

        private BHABaseComponent GetBaseComp(double pos, DSComponent comp)
        {
            var baseComp = new BHABaseComponent()
            {
                Name = comp.Name,
                NonMagnetic = comp.NonMag
            };

            object obj = comp.Parameters["Length"].Base;
            if (obj != null)
                baseComp.Length = (double)obj;

            // depth cut off used for determining where last bha component is

            double distfrmbtm = GeoUtils.GetDisfrmbtm(comp, baseComp.Length);

            obj = comp.Parameters["OD"].Base;
            if (obj != null) baseComp.Param0 = Convert.ToDouble(obj);

            obj = comp.Parameters["ID"].Base;
            if (obj != null) baseComp.ID = Convert.ToDouble(obj);

            if (comp.Class == "MWD" || comp.Class == "LWD")
            {
                double t = 0;
                obj = comp.Parameters["Stiffness OD"].Base;
                t = obj != null ? Convert.ToDouble(obj) : 0;
                if (t > 0)
                    baseComp.Param0 = t;
                else
                    _output.DataIncorrectWarning += comp.Name + " does not have a Stiffness OD entered.  The nominal OD will be used instead.\n";

                obj = comp.Parameters["Stiffness ID"].Base;
                t = obj != null ? Convert.ToDouble(obj) : 0;
                if (t > 0)
                    baseComp.ID = t;
                else
                    _output.DataIncorrectWarning += comp.Name + " does not have a Stiffness ID entered.  The nominal ID will be used instead.\n";


                if (baseComp.Param0 <= 0 || baseComp.ID <= 0)
                {
                    _output.DataIncorrectError += comp.Name + " has an invalid Stiffness OD or ID.\n";
                }
            }

            baseComp.Weight = GeoUtils.GetWeight(comp);
            baseComp.Density = GeoUtils.GetDensity(baseComp.Param0, baseComp.ID, baseComp.Weight);
            baseComp.EBStress = GeoUtils.GetSteelEbstress(comp, baseComp.NonMagnetic);
            baseComp.YoungsModulus = MMaterial.EI_Steel;
            return baseComp;
        }

        private static double ComputeGauge(DSComponent comp)
        {
            double gauge = 8.5;
            Object obj = comp.Parameters["Gauge"].Base;
            if (obj != null) gauge = Convert.ToDouble(obj) * FtToInch;
            return gauge;
        }

        private void ComponentToBaseMotorTurbine(MotorString ds, double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            ds.IsTurbine = comp.Class == "Turbine";

            if (comp.Class == "Motor")
            {
                object obj = comp.Parameters["Lobe"].Option;
                if (obj != null) ds.MotorLobe = Convert.ToString(obj);
                obj = comp.Parameters["Flow In Max"].Option;
                if (obj != null) ds.MotorMaxFlow = Convert.ToSingle(obj);
                obj = comp.Parameters["Rev/FU"].Base;
                if (obj != null) ds.MotorRev = Convert.ToDouble(obj);
            }

            baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
            if (!baseComp.IsComplex)
            {
                //BHABaseComponent bhacomp = BHABaseComponent.Copy(baseComp);
                //bhacomp.ComponentType = BhaComponentBaseType.Collar;
                //bhacomp.Position = pos; //pos
                //_components.Add(bhacomp.Position, bhacomp);
                AddBhaToComponents(pos, comp, baseComp);
            }
        }

        private void CreateStabilizerOrBend(double pos, DSComponent comp, double length)
        {
            foreach (DSComponent subcomp in comp.SubComponents)
            {
                if (subcomp.Class == "Stabilizer" && subcomp.Category == "Pad")
                {
                    CreateStabilizer(subcomp, pos, length, "Pad Thickness", "Dist From Btm", "", "Blade Length");
                }
                else if (subcomp.Class == "Stabilizer" || subcomp.Class == "Reamer")
                {
                    CreateStabilizer(subcomp, pos, length, "Gauge", "Dist From Btm", "Num of Blades", "Blade Length");
                }
                else if (subcomp.Class == "Bend")
                {
                    CreateBend(subcomp, pos, "Bend Distance", "Bend Angle");
                }
            }
        }
        //AddComponentByCategory
        private void AddComponentByCategory(double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            if (comp.Class == "Motor" || comp.Class == "Turbine")
            {
                baseComp.ComponentClass = BhaClass.Motor;
            }
            else if (comp.Class == "Rotary Steerable")
            {
                baseComp.ComponentClass = BhaClass.GeoPilot;
            }
            else if (comp.Class == "Reamer")
            {
                baseComp.ComponentClass = BhaClass.Reamer;
            }
            else if (comp.Class == "Jar")
            {
                baseComp.ComponentClass = BhaClass.Jar;
            }
            else
                baseComp.ComponentClass = BhaClass.MWD;

            AddBhaToComponents(pos, comp, baseComp);
        }

        private void ComponentToBaseAllOthersNonBoreholeCoilTubing(double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
            if (!baseComp.IsComplex)      //Add additional stiffness section check, Min 2/6/18
            {
                AddBhaToComponents(pos, comp, baseComp);
            }

            //AddBhaToComponents(pos, comp, baseComp);
        }

        private void AddBhaToComponents(double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            var bhacomp = BHABaseComponent.Copy(baseComp);
            bhacomp.ComponentType = BhaComponentBaseType.Collar;

            if (_components.IndexOfKey(pos) != -1) pos += 0.000001;

            bhacomp.Position = pos; //pos
            //CalculateBhaDensity(comp, baseComp, bhacomp);
            _components.Add(bhacomp.Position, bhacomp);

            foreach (DSComponent sub in comp.SubComponents)
            {
                _output.ComponentNames.Add("    " + sub.Name);
            }
        }

        private void ComponentToBaseVertocalDrilling(VPilotString vs, double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            vs.VPilotGUID = comp.GUID;
            _output.StringType = BHAToolType.VPilot;

            if (comp.Category == "V-Pilot" || comp.Category == "VertiSteer")
            {
                baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
                if (baseComp.IsComplex)
                {
                    int numOfPads = 0;
                    foreach (DSComponent subcomp in comp.SubComponents)
                        if (subcomp.Class == "Stabilizer" && subcomp.Category == "Pad")
                            numOfPads++;

                    if (numOfPads < 2)
                        HardcodeVPilotPads(comp.GUID, pos);
                }
                else
                {
                    baseComp.Length = HardcodeVPilotConfig(comp.Name, comp.GUID, pos, baseComp.EBStress);
                    if (baseComp.Length == 0)
                    {
                        AddBhaToComponents(pos, comp, baseComp);
                    }
                }
            }
        }

        private void ComponentToBaseGXTMotors(double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
            if (!baseComp.IsComplex)
            {
                AddBhaToComponents(pos, comp, baseComp);
            }
        }

        private void ComponentToBaseRegulus(RegulusString rs, double pos, DSComponent comp, BHABaseComponent baseComp)
        {
            _output.StringType = BHAToolType.Regulus;
            baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
            if (!baseComp.IsComplex)
            {
                AddBhaToComponents(pos, comp, baseComp);
            }

            rs.RegulusGUID = comp.GUID;
            rs.RegulusPosition = pos;
        }

        private void ComponentToBaseGeoPilot(GeoPilotString gs, double pos, DSComponent comp, double gauge,
            BHABaseComponent baseComp)
        {
            _output.StringType = BHAToolType.GeoPilot;
            //if (comp.Name.Contains("Regulus"))
            //    _output.StringType = DrillStringType.Regulus;

            baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
            if (baseComp.IsComplex)
            {
                bool foundBend = false;
                foreach (DSComponent subcomp in comp.SubComponents)
                    if (subcomp.Class == "Bend" && subcomp.Category == "Bend")
                        foundBend = true;

                if (foundBend == false)
                    HardcodeGeoPilotBend(comp.GUID, pos);
            }
            if (gs != null)
            {
                gs.GeoPilotGUID = comp.GUID;
                gs.GeoPilotPosition = pos;
                gs.IsEDLOrHybrid = GeoPilotGUID.IsEDL(comp.GUID);
            }
        }

        private void ComponentToBaseEZPilot(EZPilotString ds, double pos, DSComponent comp, double gauge, BHABaseComponent baseComp)
        {
            _output.StringType = BHAToolType.EZPilot;
            double dcLow = 0, dcUp = 0;

            var param = new GenericBHAModel.RSTToolParam();
            param.gauge = gauge;

            Object obj = comp.Parameters["RSTCollar Low"].Base;
            if (obj != null) dcLow = Convert.ToDouble(obj);	//OD

            obj = comp.Parameters["RSTCollar Up"].Base;
            if (obj != null) dcUp = Convert.ToDouble(obj);  //OD

            baseComp.IsComplex = CheckForToolSections(comp, pos, baseComp.Length, baseComp.EBStress);
            if (baseComp.IsComplex)
            {
                int numOfPads = 0;
                foreach (DSComponent subcomp in comp.SubComponents)
                    if (subcomp.Class == "Stabilizer" && subcomp.Category == "Pad")
                        numOfPads++;

                if (numOfPads < 2)
                    HardcodeRSTPads(comp.GUID, pos);
            }
            else
            {
                baseComp.Length = HardcodeRSTConfig(comp.Name, comp.GUID, pos, gauge, dcLow, dcUp, baseComp.EBStress);
                if (baseComp.Length == 0)
                {
                    AddBhaToComponents(pos, comp, baseComp);
                }
            }

            obj = comp.Parameters["CAM Offset Up"].Option;
            string strCamUp = null;
            if (obj != null)
            {
                strCamUp = obj.ToString();
                strCamUp = strCamUp.Substring(0, strCamUp.IndexOf(" mm"));

                param.camSize = double.Parse(strCamUp);	//CAM
            }

            obj = comp.Parameters["CAM Offset Low"].Option;
            string strCamLow = null;
            if (obj != null)
            {
                strCamLow = obj.ToString();
                strCamLow = strCamLow.Substring(0, strCamLow.IndexOf(" mm"));
                param.optCam = double.Parse(strCamLow);	//CAM
            }

            obj = comp.Parameters["Dist From Btm"].Base;
            if (obj != null) param.HPadDisToBtm = Convert.ToDouble(obj) * FtToInch;

            obj = comp.Parameters["LwallToBtm"].Base;
            if (obj != null) param.LwallToBtm = Convert.ToDouble(obj) * FtToInch;

            obj = comp.Parameters["Conv_Limit"].Base;
            if (obj != null) param.CONV_LIMIT = Convert.ToDouble(obj);

            obj = comp.Parameters["LengthChange"].Base;
            if (obj != null) param.LengthChange = Convert.ToDouble(obj) * FtToInch;

            obj = comp.Parameters["Rhous_Maj"].Base;
            if (obj != null) param.Rhous_Maj = Convert.ToDouble(obj) * FtToInch;

            ds.EzPilotParam = param;

            if (comp.GUID == EZPilotGUID.EZ850MK3)
                ds.EPModel = EZPilotModel.Type.EZP850Mk3;
            else if (comp.GUID == EZPilotGUID.EZ850MK4)
                ds.EPModel = EZPilotModel.Type.EZP850Mk3LE;
            else if (comp.GUID == EZPilotGUID.EZ1225MK3)
                ds.EPModel = EZPilotModel.Type.EZP1225Mk3;


        }

        private double HardcodeVPilotConfig(string compName, string guid, double initPos, double E_B_Stress)
        {
            double totLen = 0;

            if (guid == VPilotGUID.V9600) //if (compName.CompareTo("9600 V-Pilot") == 0)
            {
                #region V-Pilot
                BHABaseComponent comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos;
                comp.Param0 = 9.500 / 12;
                comp.ID = 2.970 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.775;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 6.000 / 12;
                comp.ID = 3.922 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.555;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 2.422 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 1.109;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 8.123 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.795;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 10.859 / 12;
                comp.ID = 8.503 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.204;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.462 / 12;
                comp.ID = 2.246 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.923;

                comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Position = initPos + totLen;
                comp.Param0 = (this.HoleSize * 12 - 11.5) / 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);

                totLen += 0.922;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 2.422 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.71;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 9.309 / 12;
                comp.Density = 0.993;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.344;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 9.523 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 4.867;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 8.734 / 12;
                comp.Density = 0.863;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.71;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 8.123 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 2.093;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 8.520 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 1.399;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 10.751 / 12;
                comp.ID = 7.812 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.521;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 10.751 / 12;
                comp.ID = 7.612 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.989;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 10.751 / 12;
                comp.ID = 3.941 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.519;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 7.330 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.694;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 6.828 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.435;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 11.000 / 12;
                comp.ID = 2.422 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.286;

                comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Position = initPos + totLen;
                comp.Param0 = 12.2 / 12.0;
                comp.Pad = false;
                AddComponent(comp);

                totLen += 5.678;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.700 / 12;
                comp.ID = 2.377 / 12;
                comp.Density = 0.581;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.54;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.700 / 12;
                comp.ID = 6.284 / 12;
                comp.Density = 0.560;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.522;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.625 / 12;
                comp.ID = 8.276 / 12;
                comp.Density = 0.355;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.45;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.875 / 12;
                comp.ID = 7.779 / 12;
                comp.Density = 0.443;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.8;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.625 / 12;
                comp.ID = 8.276 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 1.915;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.625 / 12;
                comp.ID = 7.245 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.511;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.625 / 12;
                comp.ID = 6.821 / 12;
                comp.Density = 0.440;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 12.208;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.625 / 12;
                comp.ID = 7.298 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 0.566;

                comp = new BHABaseComponent();
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + totLen;
                comp.Param0 = 9.000 / 12;
                comp.ID = 5.000 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 3.68;

                #endregion
            }
            else if (guid == VPilotGUID.MOTOR_8IN)
            {

            }
            else if (guid == VPilotGUID.MOTOR_9625IN)
            {

            }

            return totLen;
        }
        private void HardcodeVPilotPads(string guid, double initPos)
        {
            double totLen = 0;

            var holeSize = HoleSize * FtToInch;       //In inches
                                                      //     var incl = Incl;

            var vstActivated = Math.Abs(_inclination - 90) > 0.1;       //VertiSteer Activated Condition

            if (guid == VPilotGUID.V9600) //if (compName.CompareTo("9600 V-Pilot") == 0)
            {
                #region V-Pilot

                totLen += 0.775;

                totLen += 0.555;

                totLen += 1.109;

                totLen += 0.795;

                totLen += 0.204;

                totLen += 0.923;

                BHABaseComponent comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Position = initPos + totLen;
                comp.Param0 = (this.HoleSize * 12 - 11.5) / 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);

                totLen += 0.922;

                totLen += 0.71;

                totLen += 0.344;

                totLen += 4.867;

                totLen += 0.71;

                totLen += 2.093;

                totLen += 1.399;

                totLen += 0.521;

                totLen += 0.989;

                totLen += 0.519;

                totLen += 0.694;

                totLen += 0.435;

                totLen += 0.286;

                comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Position = initPos + totLen;
                comp.Param0 = 12.2 / 12.0;
                comp.Pad = false;
                AddComponent(comp);

                #endregion
            }
            else if (guid == VPilotGUID.MOTOR_8IN)
            {

            }
            else if (guid == VPilotGUID.MOTOR_9625IN)
            {

            }
            else if (guid == VertiSteer_SPEC.VST718_GUID)     //7 1/8" VertiSteer
            {
                var comp = new BHABaseComponent()                   //Pad 1
                {
                    ComponentType = 0,
                    Pad = true,
                    Position = initPos + 2.517
                };
                if (vstActivated)
                {
                    comp.Param0 = (holeSize - 7.25);
                }
                else
                {
                    comp.Param0 = (holeSize - 7.25 - 0.43);
                }
                comp.Param0 = comp.Param0 / 12;
                AddComponent(comp);

                comp = new BHABaseComponent()						//stab
                {
                    ComponentType = 0,
                    Position = initPos + 17.917,
                    Param0 = (holeSize - 0.125) / 12.0,
                    Pad = false
                };

                AddComponent(comp);

            }
            else if (guid == VertiSteer_SPEC.VST958_GUID)     //9 5/8" VertiSteer
            {
                var comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Pad = true;
                comp.Position = initPos + 3.242;

                if (vstActivated)
                {
                    comp.Param0 = (holeSize - 9);
                }
                else
                {
                    comp.Param0 = (holeSize - 9 - 0.82);
                }
                comp.Param0 = comp.Param0 / 12;
                AddComponent(comp);

                comp = new BHABaseComponent();						//Stab
                comp.ComponentType = 0;
                comp.Position = initPos + 18.975;
                comp.Param0 = (holeSize - 0.125) / 12.0;
                comp.Pad = false;
                AddComponent(comp);

            }
            else if (guid == VertiSteer_SPEC.VST14_GUID)     //14" VertiSteer
            {
                var comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;

                totLen = holeSize <= 20 ? 3.592 : 3.379;

                comp.Position = initPos + totLen;
                comp.Param0 = this.HoleSize;

                if (vstActivated)
                {
                    comp.Param0 = holeSize - 14;
                }
                else
                {
                    comp.Param0 = holeSize <= 20 ? holeSize - 14 - 1.275 : holeSize - 14 - 1.725;
                }

                comp.Param0 = comp.Param0 / 12;

                comp.Pad = true;
                AddComponent(comp);
            }

        }

        private void AddComponent(BHABaseComponent comp)
        {
            double pos = comp.Position;
            while (_components.IndexOfKey(pos) != -1) pos += 0.00001;
            _components.Add(pos, comp);
        }
        private void HardcodeGeoPilotBend(string guid, double initPos)
        {
            double pos, angle;
            if (GeoPilotGUID.GetHardcodeGeoPilotBend(guid, out pos, out angle))
            {
                var comp = new BHABaseComponent()						//Bend
                {
                    ComponentType = BhaComponentBaseType.Bend,
                    Position = initPos + pos,
                    Param0 = angle,
                };

                AddComponent(comp);
            }
        }
        private void CheckForBends(DSComponent comp, double pos)
        {
            if (comp.Class == "Motor" || comp.Class == "Sub" || comp.Class == "Turbine")
            {
                CreateBend(comp, pos, "Bend Distance", "Bend Angle");
            }

            if (comp.Class == "Motor" || comp.Class == "Turbine")
            {
                CreateBend(comp, pos, "Bend Distance 2", "Bend Angle 2");
            }
        }

        private void CreateBend(DSComponent comp, double pos, string distVar, string angleVar)
        {
            BHABaseComponent c = new BHABaseComponent();
            c.ComponentType = BhaComponentBaseType.Bend;

            double bendDist = 0.0;
            Object obj = comp.Parameters[distVar].Base;
            if (obj != null) bendDist = Convert.ToDouble(obj);

            if (bendDist > 0.0)
            {
                c.Position = pos + bendDist;

                if (comp.Parameters[angleVar] != null)
                {
                    obj = comp.Parameters[angleVar].Base;
                    if (obj != null) c.Param0 = Convert.ToDouble(obj);
                }

                AddComponent(c);
            }
        }

        private void CreateStabilizer(DSComponent comp, double pos, double stabLength,
            string gaugeVar, string distVar, string bladesVar, string lengthVar)
        {
            try
            {                

                Object obj = comp.Parameters[gaugeVar].Base;
                if (obj == null) return;

                double gauge = Convert.ToDouble(obj);

                if (gauge <= 0) return;

                double length = 0.0;

                if (comp.Category != "iCruise")     //override length for iCruise
                {
                    if (comp.Parameters[lengthVar] != null)
                    {
                        obj = comp.Parameters[lengthVar].Base;
                        if (obj != null) length = Convert.ToDouble(obj);
                    }

                    if (length <= 0) length = stabLength;
                }

                var bhacomp = new BHABaseComponent()
                {
                    ComponentType = 0,
                    Pad = gaugeVar == "Pad Thickness",
                    Param0 = gauge,
                    Position = pos,
                    Length = length
                    //IsBitSleeve = bitSleeve
                };


                if (comp.Class == "Stabilizer") bhacomp.Name = comp.Name;

                if (!bhacomp.Pad)
                {
                    obj = comp.Parameters[bladesVar].Base;
                    bhacomp.Blade = (int)GetDouble(obj);//(double)Convert.ToInt32(obj); //Blade
                }

                if (comp.Class == "Bit" && comp.Category != "Hole Opener")
                {
                    _output.BitSize = gauge;
                    _output.BitBladeCount = bhacomp.Blade;
                    _output.ContainsBit = true;

                    AddBoreHole(0, gauge);

                    return;
                }

                double distfrmbtm = 0.0;
                if (distVar.Length > 0)
                {
                    obj = comp.Parameters[distVar].Base;
                    distfrmbtm = GetDouble(obj);
                }

                if (distfrmbtm > 0.0)       // define the location of stabilizer
                    bhacomp.Position = pos + distfrmbtm;
                else
                {
                    if (comp.Class != "Bit")
                    {
                        _output.DataIncorrectWarning += comp.Name + " does not have the \"distance from bottom\" entered and will default to the middle of the component.\n";

                        bhacomp.Position = pos + length / 2;
                    }
                }

                //if (comp.Category == "iCruise" && gaugeVar == "Gauge")     //add hole section for Pad
                //{
                //    //string padDistFrmBtmVar = "Dist From Btm";
                //    //string padBladeLength = "Blade Length";
                //    //string padGaugeVar = "Gauge";
                //    double padDistFrmBtm =0.0;
                //    double padGauge=0.0;
                //    //Gauge
                //    if (comp.Parameters[gaugeVar] != null && comp.Parameters[distVar] != null)
                //    {
                //        obj = comp.Parameters[gaugeVar].Base;
                //        if (obj != null) padGauge = Convert.ToDouble(obj);

                //        obj = comp.Parameters[distVar].Base;
                //        if (obj != null) padDistFrmBtm = Convert.ToDouble(obj);

                //        AddBoreHole(pos + padDistFrmBtm, padGauge);
                //    }
                //    //Dist From Btm
                //    //Blade Length
                //    //Gauge
                //    //if (length <= 0) length = stabLength;
                //}

                if ((comp.Class == "Reamer" && comp.Category != "String Reamer") ||
                        (comp.Class == "Bit" && comp.Category == "Hole Opener"))
                {
                    AddBoreHole(pos, gauge);
                }

                if (distfrmbtm > stabLength)
                {
                    _output.DataIncorrectError += comp.Name + " has incorrect data of distance from bottom.\n";
                }

                if (bhacomp.Position > 0)
                    AddComponent(bhacomp);
            }
            catch (Exception ex)
            {
                _output.ErrorMessage += ex.Message;
            }
        }

        void AddBoreHole(double pos, double gauge)
        {
            var hole = new HoleConfigData
            {
                distance = pos,
                gauge = gauge,
                wob = 10000,
                overgauge = 1
            };

            //if (_output.BoreHoleList.Count > 0)
            //{
            //    // Fix for CS1612: copy, modify, and re-assign the struct
            //    var last = _output.BoreHoleList[_output.BoreHoleList.Count - 1];
            //    last.Length = pos - _output.BoreHoleList.Sum(h => h.Length);
            //    _output.BoreHoleList[_output.BoreHoleList.Count - 1] = last;
            //}
            UpdateHoleSectionLength(_output, pos);
            _output.BoreHoleList.Add(hole);
        }

        private double GetDouble(object obj)
        {
            double d = 0;
            try
            {
                if (obj != null)
                {
                    d = Convert.ToDouble(obj);
                }
            }
            catch
            {
                d = 0;
            }
            return d;
        }

        private void CheckForStabilizers(DSComponent comp, double pos)
        {
            if (IfGetToolSectionsFromJsonConfig(comp.GUID))
                return;
            
            List<StbVarInfo> stabTypes = GeoUtils.GetStabilizerParameters(comp.Class, comp.Category, comp.Parameters["Gauge"].Base);

            double length = 0.0;
            {
                Object obj = comp.Parameters["Length"].Base;
                if (obj != null)
                    length = Convert.ToDouble(obj);
            }
            
            foreach (StbVarInfo stbInfo in stabTypes)
            {
                CreateStabilizer(comp, pos, length, stbInfo.GaugeVar, stbInfo.DistVar, stbInfo.BladesVar, stbInfo.LengthVar);
            }
        }

        #region User parameters

        //private static string GeoPilot7600UserGuid = "2619836f-a215-44c4-a809-ca72862cc72d";//"558afa4b-7187-4e38-81af-b6ac8918cc6e";
        private static string GeoPilot7600UserGuid = "558afa4b-7187-4e38-81af-b6ac8918cc6e";

        private Dictionary<string, string> JsonConfigGuids = new Dictionary<string, string>() {
            { GeoPilot7600UserGuid, "GP7600SectionParametersList.Json" }
        };

        //private Dictionary<int, Tuple<double, double, double, double>> GP7600StabilizerIndicesLengthODInch = new Dictionary<int, Tuple<double, double, double, double>>()
        //{
        //    { 2,  new Tuple<double, double, double, double>(8.593, 8.438, 6904727, 0.100) },
        //    { 30, new Tuple<double, double, double, double>(165.77, 8.25, 11469130, 0.559) }
        //};

        //private void CheckForStabilizersFromConfig(BHABaseComponent bhaBaseComp, int index, double pos)
        //{
        //    if (GP7600StabilizerIndicesLengthODInch.Keys.Contains(index))
        //    {
        //        bhaBaseComp.ComponentType = BhaComponentBaseType.Stabilizer;
        //        bhaBaseComp.Param0 = GP7600StabilizerIndicesLengthODInch[index].Item2 / 12.0;
        //        bhaBaseComp.YoungsModulus= GP7600StabilizerIndicesLengthODInch[index].Item3;
        //        bhaBaseComp.Density = DensityConvertIn3ToFt3(GP7600StabilizerIndicesLengthODInch[index].Item4);                
        //    }
        //}

        private void CheckForStabilizersFromConfig(BHABaseComponent bhaBaseComp, int index, double pos, UserCatalogParameters userCatalog)
        {
            if (userCatalog != null && userCatalog.Stabilizers != null)
            {
                var stab = userCatalog.Stabilizers.FirstOrDefault(s => s.IndexOfToolSections == index);
                if (stab != null)
                {
                    bhaBaseComp.ComponentType = BhaComponentBaseType.Stabilizer;
                    bhaBaseComp.Param0 = stab.OD / 12.0;
                    bhaBaseComp.YoungsModulus = stab.LateralYoungs;
                    bhaBaseComp.Density = DensityConvertIn3ToFt3(stab.LateralDensity);
                }
            }
        }

        private bool IfGetToolSectionsFromJsonConfig(string guid)
        {
            return JsonConfigGuids.ContainsKey(guid);
        }

        private UserCatalogParameters GetUserCatalogFromConfig(DSComponent comp)
        {
            UserCatalogParameters ucp = null;
            if (comp.Category == "Geo-Pilot" && comp.GUID == GeoPilot7600UserGuid)
            {
                GeoPilotStiffnessReader reader = new GeoPilotStiffnessReader();
                var ucps = reader.ReadGeoPilot7600StiffnessParameters();
                if (ucps != null)
                    ucp = ucps.FirstOrDefault(u => u.ToolGUID == comp.GUID);
            }
            return ucp;
        }

        private ArrayList GetToolSectionsFromConfig(DSComponent comp, UserCatalogParameters userCatalog)
        {
            ArrayList al = new ArrayList();
            if (userCatalog != null && userCatalog.ToolSections != null)
            {                
                int index = 0;
                foreach (var para in userCatalog.ToolSections)
                {
                    ToolSection ts = new ToolSection(comp.GUID, index++);
                    ts.AddParameters("Stiffness OD", para.OD.ToString());
                    ts.AddParameters("Stiffness ID", para.ID.ToString());
                    ts.AddParameters("Length", para.Length.ToString());
                    ts.AddParameters("Youngs Modulus", para.LateralYoungs.ToString());
                    ts.AddParameters("Density", para.LateralDensity.ToString());

                    //string material = IsSteel(para.LateralDensity) ? "Steel" : "NonMagnetic";
                    ts.AddParameters("Material Properties", "Steel");
                    al.Add(ts);
                }
            }
            return al;
        }

        private double DensityConvertIn3ToFt3(double densityPerIn3)
        {
            return densityPerIn3 * 12 * 12 * 12;
        }

        //Neither the density or the young’s modulus will actually match, so cannot use to judge
        private bool IsSteel(double densityLbPerIn3)
        {
            return densityLbPerIn3 >= 0.280 && densityLbPerIn3 < 0.291;
        }

        #endregion

        private bool CheckForToolSections(DSComponent comp, double pos, double length, double ebstress)
        {            
            bool fromConfigFile = IfGetToolSectionsFromJsonConfig(comp.GUID);
            var userCatalog = fromConfigFile ? GetUserCatalogFromConfig(comp) : null;
            ArrayList sections = fromConfigFile ? GetToolSectionsFromConfig(comp, userCatalog)
                                    : comp.GetToolSections();

            if (sections == null || sections.Count == 0)
                return false;

            double newLength = 0.0;
            int indexToolSection = -1;
            
            foreach (ToolSection ts in sections)
            {
                try
                {
                    double od = 0.0;
                    try { od = double.Parse(ts.Parameters["Stiffness OD"] as string); }
                    catch { }

                    double id = 0.0;
                    try { id = double.Parse(ts.Parameters["Stiffness ID"] as string); }
                    catch { }

                    double l = 0.0;
                    try { l = double.Parse(ts.Parameters["Length"] as string); }
                    catch { }

                    bool isDensity = false;
                    double dens = 0.0;
                    double w = 0.0;
                    if (ts.Parameters.ContainsKey("Material Weight"))
                    {
                        try { w = double.Parse(ts.Parameters["Material Weight"] as string); }
                        catch { }
                    }
                    else if(ts.Parameters.ContainsKey("Density"))
                    {
                        isDensity = true;
                        double.TryParse(ts.Parameters["Density"] as string, out dens);
                    }
                                        
                    double youngs = MMaterial.EI_Steel;
                    if (ts.Parameters.ContainsKey("Youngs Mod"))
                    {
                        double.TryParse(ts.Parameters["Youngs Mod"] as string, out youngs);
                        youngs = youngs / 144.0;        //convert to psi
                    }

                    string mat = ts.Parameters["Material Properties"] as string;

                    var c = new BHABaseComponent()
                    {
                        ComponentType = BhaComponentBaseType.Collar,
                        Length = l / 12.0,
                        Position = pos,
                        Param0 = od / 12.0,
                        ID = id / 12.0,
                        Density = isDensity ? DensityConvertIn3ToFt3(dens) : w / (3 * Math.PI * (od * od - id * id)),
                        NonMagnetic = mat == "Steel" ? false : true,
                        EBStress = ebstress,
                        YoungsModulus = youngs,
                        IsComplex = true,
                    };

                    pos += l / 12.0;
                    newLength += l / 12;

                    indexToolSection++;

                    if (fromConfigFile)
                    {
                        CheckForStabilizersFromConfig(c, indexToolSection, newLength, userCatalog);
                    }

                    AddComponent(c);
                }
                catch (Exception e)
                {

                }
            }            

            return true;
        }

        private void HardcodeRSTPads(string guid, double initPos)
        {
            if (guid == EZPilotGUID.EZ850MK3 || guid == EZPilotGUID.EZ850MK4)//if (compName.CompareTo("EZ-Pilot 850 MK III") == 0 || compName.CompareTo("EZ-Pilot 850 MK IV") == 0)	//RST 850;
            {
                #region RST 850 Point
                BHABaseComponent comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Position = initPos + 16.864 / 12.0;
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);

                comp = new BHABaseComponent();						//Pad 2
                comp.ComponentType = 0;
                comp.Position = initPos + (16.864 + 110.922) / 12.0;
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);
                #endregion
            }
            else if (guid == EZPilotGUID.EZ1225MK3) //if (compName.CompareTo("EZ-Pilot 1225 MK III") == 0)	//RST 850;
            {
                #region RST 1225 Point
                BHABaseComponent comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = 0;
                comp.Position = initPos + 25.81 / 12.0;
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);

                comp = new BHABaseComponent();						//Pad 2
                comp.ComponentType = 0;
                comp.Position = initPos + (25.81 + 137.505) / 12.0;		//03-09-07 DC
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);
                #endregion
            }
        }

        private double HardcodeRSTConfig(string compName, string guid, double initPos, double gauge, double dcLow, double dcUp, double E_B_Stress)
        {
            double totLen = 0;

            if (guid == EZPilotGUID.EZ850MK3 || guid == EZPilotGUID.EZ850MK4)//if (compName.CompareTo("EZ-Pilot 850 MK III") == 0 || compName.CompareTo("EZ-Pilot 850 MK IV") == 0)	//RST 850;
            {
                #region RST 850 Point
                BHABaseComponent comp = new BHABaseComponent();				//xover1
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos;
                comp.Param0 = 6.5 / 12;
                comp.ID = 2.0 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;      //add magnetic material Type
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                comp = new BHABaseComponent();						//xover2
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + dcLow;
                comp.Param0 = 3.75 / 12;
                comp.ID = 2.0 / 12;
                comp.Density = 0.284;
                comp.NonMagnetic = false;      //add magnetic material Type
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += dcLow;

                comp = new BHABaseComponent();						//xover3
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + dcLow + 117.401 / 12.0;
                comp.Param0 = 6.5 / 12.0;
                comp.ID = 2.0 / 12.0;
                comp.Density = 0.284;
                comp.NonMagnetic = false;      //add magnetic material Type
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 9.783;
                totLen += 1.234;

                comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = BhaComponentBaseType.Stabilizer;
                comp.Position = initPos + 16.864 / 12.0;
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);

                comp = new BHABaseComponent();						//Pad 2
                comp.ComponentType = BhaComponentBaseType.Stabilizer;
                comp.Position = initPos + (16.864 + 110.922) / 12.0;
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);
                #endregion
            }
            else if (guid == EZPilotGUID.EZ1225MK3) //if (compName.CompareTo("EZ-Pilot 1225 MK III") == 0)	//RST 850;
            {
                #region RST 1225 Point

                BHABaseComponent comp = new BHABaseComponent();				//xover1
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos;
                comp.Param0 = 8.0 / 12.0;
                comp.ID = 2.0 / 12.0;
                comp.Density = 0.284;
                comp.NonMagnetic = false;      //add magnetic material Type
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                comp = new BHABaseComponent();						//xover2
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + dcLow;
                comp.Param0 = 5.115 / 12.0;
                comp.ID = 2.0 / 12.0;
                comp.Density = 0.284;
                comp.NonMagnetic = false;      //add magnetic material Type
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += dcLow;

                comp = new BHABaseComponent();						//xover3
                comp.ComponentType = BhaComponentBaseType.Collar;
                comp.Position = initPos + dcLow + 144.562 / 12.0;		//03-09-07 DC
                comp.Param0 = 8.0 / 12.0;
                comp.ID = 2.0 / 12.0;
                comp.Density = 0.284;
                comp.NonMagnetic = false;      //add magnetic material Type
                comp.EBStress = E_B_Stress;
                AddComponent(comp);

                totLen += 144.562 / 12.0;
                totLen += dcUp;

                comp = new BHABaseComponent();						//Pad 1
                comp.ComponentType = BhaComponentBaseType.Stabilizer;
                comp.Position = initPos + 25.81 / 12.0;
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);

                comp = new BHABaseComponent();						//Pad 2
                comp.ComponentType = BhaComponentBaseType.Stabilizer;
                comp.Position = initPos + (25.81 + 137.505) / 12.0;		//03-09-07 DC
                comp.Param0 = 2.0 / 12.0;
                comp.Pad = true;
                AddComponent(comp);
                #endregion
            }
            return totLen;
        }

        private double HoleSize
        {
            get
            {
                var hs = 8.5;

                if (_output.BoreHoleList != null || _output.BoreHoleList.Count > 0)
                {
                    hs = _output.BoreHoleList[0].gauge;
                }
                return hs;
            }
        }
    }
}
