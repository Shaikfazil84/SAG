using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace GenericBHAModel
{
    public class WhirlModel
    {
        private ComplexModel _cm;
        private WhirlCalc calc;
        private WhirlCalcScma _scma;

        /// <summary>
        /// The maximum critical RPM to show. (rev per min)
        /// </summary>
        public double MaxRpm { get; set; }
        /// <summary>
        /// Gets or sets if the Tangent Distance should be overriden.
        /// </summary>
        public bool OverrideTangent { get; set; }
        /// <summary>
        /// The override Tangent Distance. (ft)
        /// </summary>
        public double TangentDistance { get; set; }
        /// <summary>
        /// The maximum flow rate to show. (gal per min)
        /// </summary>
        public double MaxFlow { get; set; }

        public string WhirlDirectory { get { return calc.whirlDir; } }
        public string Inputs { get; private set; }
        public string Output1 { get; private set; }
        public string Output2 { get; private set; }
        public double HoleSize { get { return _cm == null ? 8.5 : _cm.HoleSize; } }
        public int MARSSIndex { get; private set; }

        private List<CriticalRpm> critRpm;

        public WhirlModel(ComplexModel cm)
        {
            this._cm = cm;
            calc = new WhirlCalc();
            critRpm = new List<CriticalRpm>();

            MARSSIndex = -1;
            _scma = new WhirlCalcScma(cm.MatClient);
        }

        public bool CalcCriticalRpms()
        {
            bool res = false;
            if (UseSCMA)
            {
                res = CalcScmaCriticalRpms();
            }
            else
            {
                res = CalcWhirlCriticalRpms();
            }

            return res;
        }
        public bool CalcWhirlCriticalRpms()
        {
            //bhaModel.FormationIndex = 0;	//reset formation index for whirl
            CalculationResult st = CalculationResult.Success;

            if (_cm.ToolType == BHAToolType.Motor)
            {
                for (int i = 0; i < _cm.NumBend; i++)
                    _cm.GetBend(i).angle = 0;  //VI94274
            }

            bool rot = _cm.Motor.RotaryMode;
            _cm.Motor.RotaryMode = false;

            st = _cm.CalcForce();

            _cm.Motor.RotaryMode = rot;

            if (st != CalculationResult.Success)
                return false;

            if (!OverrideTangent)
                TangentDistance = _cm.WellboreTangentDistance;

            calc.DeleteWhirlFiles();

            string strWhirlPath = WhirlCalc.GetWhirlDirectory();
            string strInput = strWhirlPath + @"\" + WhirlCalc.InputFileName;

            Inputs = writeWhirlInput(strInput);

            bool res = calc.CalcWhirlSinglePoint();

            if (res)
            {
                critRpm = calc.GetRpmData();
                Output1 = calc.output1;
                Output2 = calc.output2;
            }
            else
            {
                critRpm = new List<CriticalRpm>();
                Output1 = "";
                Output2 = "";
            }

            return res;
        }

        /// <summary>
        /// Gets the raw critical RPM result data.
        /// </summary>
        /// <returns></returns>
        public List<CriticalRpm> GetCriticalRpmResults()
        {
            List<CriticalRpm> list = new List<CriticalRpm>();
            for (int i = 0; i < critRpm.Count; i++)
            {
                if (critRpm[i].Frequency > MaxRpm)
                    break;

                list.Add(critRpm[i].Clone());
            }

            return list;
        }
        /// <summary>
        /// Gets the critical RPM frequencies for a specific stabilizer.
        /// </summary>
        /// <param name="stbIndex">The stabilizer index</param>
        /// <returns>(rev per min)</returns>
        public List<double> GetCriticalRpmfrequencies(int stbIndex)
        {
            Stabilizer stb = _cm.GetStablizer(stbIndex);
            int numBlades = stb.numBlade;
            List<double> list = new List<double>();

            if (numBlades < 1)
                return list;

            for (int j = 0; j < critRpm.Count; j++)
            {
                CriticalRpm rpm = critRpm[j];
                double freq = rpm.Frequency / numBlades;
                if (freq > MaxRpm)
                    break;

                list.Add(freq);
            }

            return list;
        }
        /// <summary>
        /// Gets the mode shape for a given frequency.
        /// </summary>
        /// <param name="freq"></param>
        /// <returns>List of double[2] of units (foot, inch)</returns>
        public List<double[]> GetModeShape(double freq)
        {
            List<double[]> list = new List<double[]>();

            CriticalRpm rpm = new CriticalRpm();
            foreach(CriticalRpm c in critRpm)
                if(freq == c.Frequency)
                    rpm = c;

            double ratio = 0;
            double maxDifference = 0;
            foreach (WhirlNode node in rpm.Nodes)
            {
                double gauge = _cm.GetHoleSize(node.Depth);
                double od = _cm.GetDrillCollarAt(node.Depth, true).OD;
                double radialClearance = (gauge - od) * 12 / 2;

                if ((Math.Abs(node.YDisplacement) - radialClearance) > maxDifference)
                {
                    ratio = (Math.Abs(node.YDisplacement) / radialClearance);
                    maxDifference = Math.Abs(Math.Abs(node.YDisplacement) - radialClearance);
                }
            }

            if (ratio < 1)
                ratio = 1;

            foreach (WhirlNode node in rpm.Nodes)
                list.Add(new double[2] { node.Depth, node.YDisplacement / ratio });
            
            return list;
        }
        /// <summary>
        /// Gets the mode shape for a given frequency.
        /// </summary>
        /// <param name="rpm"></param>
        /// <returns>List of double[2] of units (foot, inch)</returns>
        public List<double[]> GetModeShape(CriticalRpm rpm)
        {
            List<double[]> list = new List<double[]>();

            double ratio = 0;
            double maxDifference = 0;
            foreach (WhirlNode node in rpm.Nodes)
            {
                double gauge = _cm.GetHoleSize(node.Depth);
                double od = _cm.GetDrillCollarAt(node.Depth, true).OD;
                double radialClearance = (gauge - od) * 12 / 2;

                if ((Math.Abs(node.YDisplacement) - radialClearance) > maxDifference)
                {
                    ratio = (Math.Abs(node.YDisplacement) / radialClearance);
                    maxDifference = Math.Abs(Math.Abs(node.YDisplacement) - radialClearance);
                }
            }

            if (ratio < 1)
                ratio = 1;

            foreach (WhirlNode node in rpm.Nodes)
                list.Add(new double[2] { node.Depth, node.YDisplacement / ratio });

            return list;
        }
        /// <summary>
        /// Gets the critical flow rates for the stator.
        /// </summary>
        /// <returns>(gal per min)</returns>
        public List<double> GetStatorCriticalFlow()
        {
            return getCriticalFlow(_cm.Motor.StatorLobes);
        }
        /// <summary>
        /// Gets the critical flow rates for the rotor.
        /// </summary>
        /// <returns>(gal per min)</returns>
        public List<double> GetRotorCriticalFlow()
        {
            return getCriticalFlow(_cm.Motor.RotorLobes);
        }

        private List<double> getCriticalFlow(double lobes)
        {
            List<double> list = new List<double>();

            if (_cm.ToolType == BHAToolType.Motor &&  _cm.Motor.RevFlow > 0 && _cm.Motor.RotorLobes > 0 && _cm.Motor.StatorLobes > 0)
            {
                for (int i = 0; i < critRpm.Count; i++)
                {
                    CriticalRpm rpm = critRpm[i] as CriticalRpm;
                    if (rpm.Frequency < MaxRpm)
                    {
                        double flowRate = rpm.Frequency / lobes / _cm.Motor.RevFlow;
                        if (flowRate < MaxFlow)
                        {
                            list.Add(flowRate);
                        }
                    }
                }
            }

            return list;
        }

        private string writeWhirlInput(string fileName)
        {
            int maxBlades = 1;

            if (_cm.ToolType == BHAToolType.Motor)
                maxBlades = _cm.Motor.StatorLobes;

            for (int i = 0; i < _cm.NumStab; i++)
            {
                Stabilizer stab = _cm.GetStablizer(i);
                if (stab.numBlade > maxBlades)
                    maxBlades = stab.numBlade;
            }

            double maxRpm = MaxRpm * maxBlades;

            _cm.GeneralModel.WriteWhirlInpout(Path.GetDirectoryName(fileName), fileName, TangentDistance, maxRpm);

            return _cm.GeneralModel.createWhirlInput(TangentDistance, maxRpm);
        }


        #region SCMA

        public bool UseSCMA { get; set; }
        public List<double[]> ScmaRpms { get; set; }
        public ScmaGeometry SCMAGeometry { get; set; }
        public bool CalcScmaCriticalRpms()
        {
            //bhaModel.FormationIndex = 0;	//reset formation index for whirl
            CalculationResult st = CalculationResult.Success;

            if (_cm.ToolType == BHAToolType.Motor)
            {
                for (int i = 0; i < _cm.NumBend; i++)
                    _cm.GetBend(i).angle = 0;  //VI94274
            }

            bool rot = _cm.Motor.RotaryMode;
            _cm.Motor.RotaryMode = false;

            st = _cm.CalcForce();

            _cm.Motor.RotaryMode = rot;

            if (st != CalculationResult.Success)
                return false;

            if (!OverrideTangent)
                TangentDistance = _cm.WellboreTangentDistance;


            var geometry = GetSCMAGeometry();
            geometry.RpmLimit = MaxRpm / 6.0;    //convert from deg/sec to rpm
            MARSSIndex = geometry.CalculateMarssIndex(_cm.Motor.MotorPosition);

            var res = _scma.CalcWhirlCriticalRPMs(geometry);

            
            if (res)
            {
                ScmaRpms = _scma.GetRpmData();
            }
            else
            {
                ScmaRpms = new List<double[]>();
            }

            return res;
        }        
        
        public ScmaGeometry GetSCMAGeometry()
        {

            int numDC = _cm.GeneralModel.OrigDCIdx.Length;
            List<Stabilizer> stabs = new List<Stabilizer>();
            double regulusPadPos = -1;
            if (_cm.Regulus != null)
            {
                var stb = _cm.GetFirstStablizerAt(_cm.Regulus.RegulusPosition + 1.0);
                if (stb != null)
                {
                    regulusPadPos = stb.bitDistance;
                }
            }

            for (int i = 0; i < _cm.NumStab; i++)
            {
                var stb = _cm.GetStablizer(i);
                if (stb.bitDistance == regulusPadPos ||
                    (stb.force != 0 && 
                    stb.stbType != StbType.STAB_Pseudo && 
                    stb.stbType != StbType.STAB_WB && 
                    stb.bitDistance < TangentDistance))

                    stabs.Add(stb);
            }

            var distanceLimit = TangentDistance;

            var pos = 0.0;

            var totalLen = 0.0;

            var dcList = new List<double[]>();
            for (int i = 1; i < numDC; i++)
            {
                var buf = new double[5];

                var dc = _cm.GetDrillCollar(i - 1, true);
                var dc1 = _cm.GetDrillCollar(i, true);

                buf[0] = dc.OD * 12;
                buf[1] = dc.ID * 12;
                buf[2] = i == numDC - 1 ? (distanceLimit - pos) * 12 : (dc1.bitDistance - pos) * 12;
                buf[3] = dc.YoungsModulus;//dc.material == "Steel" ? MMaterial.E_Steel : MMaterial.E_NONMAG;
                buf[4] = dc.Density - _cm.MudWeight * 0.004329004 / 7.48;

                if (dc1.bitDistance > distanceLimit)
                {
                    buf[2] = (distanceLimit - pos) * 12;
                    dcList.Add(buf);
                    break;
                }

                dcList.Add(buf);

                pos = dc1.bitDistance;
                totalLen += buf[2] / 12;
            }

            Console.WriteLine(totalLen.ToString());

            int numContact = stabs.Count + 1;

            var geo = new ScmaGeometry()
            {
                Geometry = new double[dcList.Count, 5],
                Contacts = new double[numContact, 3],
            };

            for (int i =0; i < dcList.Count; i++)
            {
                geo.Geometry[i, 0] = dcList[i][0];
                geo.Geometry[i, 1] = dcList[i][1];
                geo.Geometry[i, 2] = dcList[i][2];
                geo.Geometry[i, 3] = dcList[i][3];
                geo.Geometry[i, 4] = dcList[i][4];
            }


            for (int i = 0; i < numContact; i++)
            {
                if (i == numContact - 1)
                {
                    geo.Contacts[i, 0] = distanceLimit * 12;
                    geo.Contacts[i, 1] = stabs[0].force;
                    geo.Contacts[i, 2] = 1;
                }
                else
                {
                    //var stb = stabs[i];
                    geo.Contacts[i, 0] = stabs[i].bitDistance * 12;
                    geo.Contacts[i, 1] = -stabs[i].force;                       //7/19/18, per DX team req, change force sign, may be changed later
                    geo.Contacts[i, 2] = stabs[i].numBlade == 0 ? 1 : stabs[i].numBlade;
                }
            }            

            return geo;
        }

        public List<double> GetScmaModeShape(int mode)
        {
            return _scma.GetModeShape(mode);
        }

        #endregion

    }
}
