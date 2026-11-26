using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GenericBHAModel.Utils;
using System.Windows.Forms;

namespace GenericBHAModel
{
    public class GeoPilotModel : IModel
    {
        public enum EDLPad_Option
        {
            Both,
            LowPad,
            HighPad
        };

        ComplexModel _cm;

        /// <summary>
        /// The amount of deflection on the Geo-Pilot. (%)
        /// </summary>
        public double Deflection
        {
            get { return _cm._model.Deflection; }
            set { _cm._model.Deflection = value; }
        }
        /// <summary>
        /// The bitDistance of the Geo-Pilot component. (ft)
        /// </summary>
        public double GeoPilotPosition { get; set; }

        /// <summary>
        /// The bitDistance of the Geo-Pilot EDL pad. (ft)
        /// </summary>
        public double EdlPadPosition { get; set; }
        /// <summary>
        /// Indicates if the Geo-Pilot should be run as an EDL variant.
        /// </summary>
        public bool IsEDL { get; set; }
        /// <summary>
        /// The distance from the focal bearing to the end of the housing. (ft)
        /// </summary>
        public double FocalToHousing { get; set; }
        /// <summary>
        /// The default Focal to Housing is the Focal Offset + 2".
        /// </summary>
        public bool UseDefaultFocalToHousing { get; set; }
        /// <summary>
        /// The distance from the focal bearing to the stabilizer center. (ft)
        /// </summary>
        public double GetFocalOffset()
        {
                double gpEnd = double.MaxValue;
                DrillCollar dcEnd = _cm.GetDrillCollar(_cm._model.GeoPilotIndex + 5);
                if (dcEnd != null)
                    gpEnd = dcEnd.bitDistance;

                Stabilizer gpStb = _cm.GetFirstStablizerAt(GeoPilotPosition);
                if (gpStb == null || gpStb.bitDistance > gpEnd)
                    return -1;

                double focalOffset = _cm.GetBend(0).bitDistance - gpStb.bitDistance;

                return focalOffset;
        }
        public double GetDefaultFocalToHousing()
        {
            return GetFocalOffset() + 2.0 / 12.0;
        }

        public GeoPilotModel(ComplexModel bm)
        {
            this._cm = bm;

            IsEDL = false;
            UseDefaultFocalToHousing = true;
            EdlPadPosition = 0;
        }

        CalculationResult IModel.CalculateForce()
        {
            var list = _cm.GetOrigConfig();

            if (IsEDL)
            {
                ConvertToEDL(EDLPad_Option.LowPad);
            }

            var st = _cm._model.CalculateForce();
            var res = _cm.convertResult(st);
            VerifyEDLPad(ref res);

            _cm.SetOrigConfig(list);

            if (res != CalculationResult.Success && IsEDL)
            {
                _cm.RestoreBHAConfig();
                ConvertToEDL(EDLPad_Option.HighPad);
                st = _cm._model.CalculateForce();
                res = _cm.convertResult(st);
                VerifyEDLPad(ref res);
                _cm.SetOrigConfig(list);
            }

            if (res != CalculationResult.Success && IsEDL)
            {
                _cm.RestoreBHAConfig();
                ConvertToEDL(EDLPad_Option.Both);
                st = _cm._model.CalculateForce();
                res = _cm.convertResult(st);
                _cm.SetOrigConfig(list);

            }

            if (res == CalculationResult.Success)
            {
                string errMsg;
                if (!ValidateEDLForceCalc(out errMsg))
                {
                    MessageBox.Show(errMsg, "Dirigo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            return res;
        }

        void VerifyEDLPad(ref CalculationResult res)
        {
            if (res != CalculationResult.Success || !IsEDL) return;

            var defl = _cm.GetDeflection(this.EdlPadPosition);

            if (Math.Abs(defl) > this._edlMaxClearance)
            {
                res = CalculationResult.Error;
                Console.WriteLine("Dirigo model fail on clearance check.");
            }

        }

        CalculationResult IModel.CalculateEqRate()
        {
            var res = CalculateEqRateWithEDLOption(EDLPad_Option.LowPad);

            if (IsEDL && res != CalculationResult.Success)
            {
                _cm.RestoreBHAConfig();
                res = CalculateEqRateWithEDLOption(EDLPad_Option.HighPad);
            }

            if (IsEDL && res != CalculationResult.Success)
            {
                _cm.RestoreBHAConfig();
                res = CalculateEqRateWithEDLOption(EDLPad_Option.Both);
            }

            return res;
        }
        CalculationResult CalculateEqRateWithEDLOption(EDLPad_Option option)
        {
            _cm.SaveBHAConfig();
            var origBHA = _cm.GetOrigConfig();

            if (IsEDL)
            {
                ConvertToEDL(option);
            }

            CalculationStatus st = CalculationStatus.CALC_ERR;
            if (_cm.UseOuijaBoard)
            {
                st = _cm._model.CalculateDogleg();

                _cm.BuildRate = _cm._model.BuildRate;
                _cm.TurnRate = _cm._model.TurnRate;
            }
            else
            {
                st = _cm._model.CalculateEqRate();

                _cm.BuildRate = _cm._model.DoglegSeverity;
                _cm.TurnRate = 0;
            }

            _cm.SetOrigConfig(origBHA);

            var calcStatus = _cm.convertResult(st);
            VerifyEDLPad(ref calcStatus);

            return calcStatus;
        }
        CalculationResult IModel.CalculateFormIndex()
        {
            var list = _cm.GetOrigConfig();

            if (IsEDL)
            {
                ConvertToEDL(EDLPad_Option.LowPad);
            }

            var st = _cm._model.CalculateFormIndex();
            var res = _cm.convertResult(st);

            VerifyEDLPad(ref res);
            _cm.SetOrigConfig(list);

            if (res != CalculationResult.Success && IsEDL)
            {
                _cm.RestoreBHAConfig();
                ConvertToEDL(EDLPad_Option.HighPad);
                st = _cm._model.CalculateFormIndex();
                res = _cm.convertResult(st);
                VerifyEDLPad(ref res);
                _cm.SetOrigConfig(list);
            }

            if (IsEDL && res != CalculationResult.Success)
            {
                _cm.RestoreBHAConfig();
                ConvertToEDL(EDLPad_Option.Both);
                st = _cm._model.CalculateFormIndex();
                res = _cm.convertResult(st);
                _cm.SetOrigConfig(list);
            }

            return res;

        }
        
        public bool ConvertToEDL(EDLPad_Option option = EDLPad_Option.Both)
        {
            _cm.RestoreBHAConfig();

            string errMsg;
            bool res = ValidateEDLConfig(out errMsg);

            if (res)
            {
                convertEdlCollars();
                convertEdlStab(option);
            }

            _cm.SaveBHAConfig();
            

            return res;
        }

        /// <summary>
        /// Checks if the BHA is a valid EDL configuration.  Returns true if valid.
        /// </summary>
        /// <returns></returns>
        public bool ValidateEDLConfig(out string errMsg)
        {
            errMsg = "";

            _cm._model.GeoPilotIndex = _cm.GetDrillCollarIndexAt(GeoPilotPosition);

            if (_cm.NumBend == 0)
            {
                errMsg = "Bend was not found.";
                return false;
            }

            if (_cm.GetDrillCollar(_cm._model.GeoPilotIndex) == null || _cm.GetDrillCollar(_cm._model.GeoPilotIndex + 4) == null)
            {
                errMsg = "Geo-Pilot component not found.";
                return false;
            }

            double focalOffset = GetFocalOffset();

            if (focalOffset < 0.0)
            {
                errMsg = "EDL stabilizer was not found below the bend.";
                return false;
            }

            if (!UseDefaultFocalToHousing && FocalToHousing <= focalOffset)
            {
                errMsg = "Focal to Housing distance must be greater than the Focal to Stabilizer distance.";
                return false;
            }

            double focalToHousing = FocalToHousing;
            if (UseDefaultFocalToHousing)
                focalToHousing = focalOffset + 2.0 / 12;

            if (_cm.GetBend(0).bitDistance - focalToHousing - 0.167 /* length of skinny shaft */ < _cm.GeoPilot.GeoPilotPosition)
            {
                errMsg = "Focal to Housing distance exceeds the GeoPilot's available length.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// ValidateEDLForceCalc
        /// </summary>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        public bool ValidateEDLForceCalc(out string errMsg)
        {
            var resultIsGood = true;
            errMsg = "";

            if (!IsEDL) return resultIsGood;

            var stb = _cm.GetFirstStablizerAt(EdlPadPosition);
            if (Math.Abs(stb.force) > 5000)
            {
                //resultIsGood = false;
                resultIsGood = true;    /// don't show the warning message
                errMsg = "Excessive force at Dirigo stablized seal protector.\nRefer to Dirigo Bit Guidelines for detail.";
            }

            return resultIsGood;
        }

        private double _edlMaxClearance;

        private void convertEdlStab(EDLPad_Option option)
        {
            Stabilizer gpStb = _cm.GetFirstStablizerAt(GeoPilotPosition);
                           
            if (gpStb == null)
                return;

            this._edlMaxClearance = _cm.HoleSize - gpStb.gauge;

            double bendPos = _cm.GetBend(0).bitDistance;
            double bendAngle = _cm.GetBend(0).angle;

            //double stbPos = gpStb.bitDistance;
            EdlPadPosition = gpStb.bitDistance;
            double stbGauge = gpStb.gauge;

            double focalOffset = (bendPos - EdlPadPosition);            
            double displacement = focalOffset * 12 * Math.Sin(bendAngle);
            displacement *= Deflection / 100;

            var od = _cm.GetDrillCollar(_cm._model.GetNextDCIndex(EdlPadPosition)).OD;
            double clearance = (stbGauge - od) / 2 * 12;
            double hiPadSize = clearance - displacement;
            double loPadSize = clearance + displacement;


            int stbIndex = 0;
            for (; stbIndex < _cm.NumStab; stbIndex++)
                if (_cm.GetStablizer(stbIndex).bitDistance >= gpStb.bitDistance)
                    break;
            
            _cm.RemoveStabilizer(stbIndex);

            if (option == EDLPad_Option.Both || option == EDLPad_Option.HighPad ) 
                _cm.AddStablizer(EdlPadPosition + 0.001, hiPadSize / 12, 0, StbType.STAB_HSide);
            if (option == EDLPad_Option.Both || option == EDLPad_Option.LowPad) 
                _cm.AddStablizer(EdlPadPosition, loPadSize / 12, 0, StbType.STAB_LSide);

            _cm.SaveBHAConfig();
        }
        private void convertEdlCollars()
        {
            DrillCollar dc1 = _cm.GetDrillCollar(_cm._model.GeoPilotIndex + 1);
            DrillCollar dc2 = _cm.GetDrillCollar(_cm._model.GeoPilotIndex + 2);
            
            double focalHousing = FocalToHousing;
            if (UseDefaultFocalToHousing)
            {
                int stbIdx = 1;
                for (; stbIdx < _cm.NumStab; stbIdx++)
                    if (_cm.GetStablizer(stbIdx).bitDistance >= _cm.GeoPilot.GeoPilotPosition)
                        break;

                focalHousing = _cm.GetBend(0).bitDistance - _cm.GetStablizer(stbIdx).bitDistance + 2.0 / 12;
            }

            dc1.bitDistance = dc2.bitDistance - focalHousing - 2.0 / 12;
            dc2.bitDistance = dc2.bitDistance - focalHousing;

            dc1.OD = 2.1 / 12;
            dc1.ID = calculateNewID(determineGpModel());
        }

        private double calculateNewID(int model)
        {
            // solve the deflection for the standard GP model
            double[] arr;
            Matrix std = constructStdMatrix(model);
            std.Solve(out arr);
            double stdDefl = Math.Abs(arr[arr.Length - 2]);

            // ID can only be between 0 and OD
            double od = _cm.GetDrillCollar(_cm._model.GeoPilotIndex + 1).OD;
            double minID = 0.0;
            double maxID = od;

            // solve the deflection for the min ID, this will be the lower bound
            Matrix edl = constructEdlMatrix(minID);
            edl.Solve(out arr);
            double minDefl = Math.Abs(arr[arr.Length - 2]);
            if (closeEnough(stdDefl, minDefl))
                return minID;

            // solve the deflection for the min ID, this will be the upper bound
            edl = constructEdlMatrix(maxID);
            edl.Solve(out arr);
            double maxDefl = Math.Abs(arr[arr.Length - 2]);
            if (closeEnough(stdDefl, maxDefl))
                return maxID;

            // return 0.0 if out of bounds
            if (stdDefl < minDefl || stdDefl > maxDefl)
                return 0.0;

            // iterate the ID until the std defl and EDL defl converge
            // assumes that ID and defl are directly related and one-to-one function
            int numIterations = 0;
            double midID = (maxID + minID) / 2;
            while (Math.Abs(maxID - minID) > 0.001 / 12)
            {
                midID = (maxID + minID) / 2;
                edl = constructEdlMatrix(midID);
                edl.Solve(out arr);
                double midDefl = Math.Abs(arr[arr.Length - 2]);

                if (closeEnough(stdDefl, midDefl))
                    break;
                else if (stdDefl < midDefl)
                    maxID = midID;
                else
                    minID = midID;

                numIterations++;
            }

            return midID;
        }
        private Matrix constructStdMatrix(int model)
        {
            // add the standard geopilot config
            List<DrillCollar> collars = getStdCollars(model);
            double theta = getStdBend(model);

            return constructMatrix(collars, theta);
        }
        private Matrix constructEdlMatrix(double id)
        {
            // add the edl geopilot config
            List<DrillCollar> collars = getEdlCollars();
            collars[collars.Count - 3].ID = id;
            double theta = getEdlBend();

            return constructMatrix(collars, theta);
        }
        private Matrix constructMatrix(List<DrillCollar> collars, double theta)
        {
            // 4 columns for each drillcollar, overlapping every 2
            int numRows = 2 * (collars.Count - 1);
            Matrix m = new Matrix(numRows, numRows + 1);
            for (int i = collars.Count - 2; i >= 0; i--)
            {
                int offset = (collars.Count - 2 - i) * 2 - 2;
                Matrix s = getStiffnessMatrix(collars[i], (collars[i + 1].bitDistance - collars[i].bitDistance) * 12); ;
                for (int r = 0; r < s.Rows; r++)
                    for (int c = 0; c < s.Cols; c++)
                        if (offset + r >= 0 && offset + c >= 0)
                            m[offset + r, offset + c] += s[r, c];
            }

            // solve for the last segment before the bend
            Matrix temp = getStiffnessMatrix(collars[collars.Count - 2], (collars[collars.Count - 1].bitDistance - collars[collars.Count - 2].bitDistance) * 12);
            Matrix a = new Matrix(numRows, 2);
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 2; c++)
                    a[r, c] = temp[r + 2, c];
            Matrix b = new Matrix(2, 1);
            b[0, 0] = 0;
            b[1, 0] = theta;
            Matrix tempres = a.Multiply(b);

            // 10 klb WOB
            m[m.Rows - 2, m.Cols - 1] = -10000;

            // subtract bit vector from b
            for (int i = 0; i < tempres.Rows; i++)
                m[i, numRows] = m[i, numRows] - tempres[i, 0];

            return m;
        }
        private Matrix getStiffnessMatrix(DrillCollar dc, double lengthIn)
        {
            Matrix m = new Matrix(4, 4);

            double L = lengthIn;
            double A = Math.PI / 4 * (Math.Pow(dc.OD * 12, 2) - Math.Pow(dc.ID * 12, 2)); // area
            double I = Math.PI / 64 * (Math.Pow(dc.OD * 12, 4) - Math.Pow(dc.ID * 12, 4)); // moment of inertia
            double E = 28400000;

            m[0, 0] = 12 * E * I / Math.Pow(L, 3);
            m[0, 1] = 6 * E * I / Math.Pow(L, 2);
            m[0, 2] = -12 * E * I / Math.Pow(L, 3);
            m[0, 3] = 6 * E * I / Math.Pow(L, 2);
            m[1, 1] = 4 * E * I / L;
            m[1, 2] = -6 * E * I / Math.Pow(L, 2);
            m[1, 3] = 2 * E * I / L;
            m[2, 2] = 12 * E * I / Math.Pow(L, 3);
            m[2, 3] = -6 * E * I / Math.Pow(L, 2);
            m[3, 3] = 4 * E * I / L;

            // the stiffness matrix is mirrored across the diagonal
            for (int r = 1; r < m.Rows; r++)
                for (int c = 0; c < r; c++)
                    m[r, c] = m[c, r];

            return m;
        }
        private List<DrillCollar> getStdCollars(int model)
        {
            double initPos = 0.0;
            List<DrillCollar> list = getBitCollars(ref initPos);

            switch (model)
            {
                case 5200:
                    {
                        DrillCollar comp = new DrillCollar();						//xover1
                        comp.bitDistance = initPos;
                        comp.OD = 4.75 / 12;
                        comp.ID = 1.125 / 12;
                        list.Add(comp);

                        comp = new DrillCollar();				//xover2
                        comp.bitDistance = initPos + 1.438;
                        comp.OD = 1.949 / 12;
                        comp.ID = 1.125 / 12;
                        list.Add(comp);

                        comp = new DrillCollar();
                        comp.bitDistance = initPos + 1.438 + 0.417;
                        list.Add(comp);
                    }
                    break;
                case 7600:
                    {
                        DrillCollar comp = new DrillCollar();						//xover1
                        comp.bitDistance = initPos;
                        comp.OD = 6.75 / 12;
                        comp.ID = 1.625 / 12;
                        list.Add(comp);

                        comp = new DrillCollar();						//xover2
                        comp.bitDistance = initPos + 1.896;
                        comp.OD = 2.773 / 12;
                        comp.ID = 1.625 / 12;
                        list.Add(comp);

                        comp = new DrillCollar();
                        comp.bitDistance = initPos + 1.896 + 0.417;
                        list.Add(comp);
                    }
                    break;
                case 9600:
                    {
                        DrillCollar comp = new DrillCollar();						//xover1
                        comp.bitDistance = initPos;
                        comp.OD = 8.0 / 12;
                        comp.ID = 2.375 / 12;
                        list.Add(comp);

                        comp = new DrillCollar();				//xover2
                        comp.bitDistance = initPos + 2.0;
                        comp.OD = 3.023 / 12;
                        comp.ID = 2.375 / 12;
                        list.Add(comp);

                        comp = new DrillCollar();
                        comp.bitDistance = initPos + 2.0 + 0.333;
                        list.Add(comp);
                    }
                    break;
            }

            return list;
        }
        private List<DrillCollar> getEdlCollars()
        {
            double initPos = 0.0;
            List<DrillCollar> list = getBitCollars(ref initPos);

            if(_cm.NumBend < 1)
                return null;

            int st = _cm.GetDrillCollarIndexAt(GeoPilotPosition);
            int en = _cm.GetDrillCollarIndexAt(_cm.GetBend(0).bitDistance);
            if (_cm.GetBend(0).bitDistance == _cm.GetDrillCollarAt(en).bitDistance)
                en--;
            double bitPosOffset = _cm.GetDrillCollar(st).bitDistance - initPos;
            for (int i = st; i <= en; i++)
            {
                DrillCollar dc = _cm.GetDrillCollar(i).Duplicate() as DrillCollar;
                dc.bitDistance -= bitPosOffset;
                list.Add(dc);
            }

            DrillCollar placeholder = new DrillCollar();
            placeholder.bitDistance = _cm.GetBend(0).bitDistance;
            list.Add(placeholder);

            return list;
        }
        private List<DrillCollar> getBitCollars(ref double initPos)
        {
            List<DrillCollar> list = new List<DrillCollar>();

            // add collars from bit up to geopilot
            for (int i = 0; i < _cm.NumDC; i++)
            {
                DrillCollar dc = _cm.GetDrillCollar(i);
                if (dc.bitDistance >= GeoPilotPosition)
                {
                    initPos = dc.bitDistance;
                    break;
                }

                list.Add(dc.Duplicate() as DrillCollar);
            }

            // if for some reason there is no bit, need to add a fake bit
            if (list.Count == 0)
            {
                list.Add(generateFakeBit());

                initPos = 16.8 / 12;
            }

            return list;
        }
        private double getStdBend(int model)
        {
            double theta = 0.0;

            switch (model)
            {
                case 5200:
                    theta = 0.66;
                    break;
                case 7600:
                    theta = 0.4;
                    break;
                case 9600:
                    theta = 0.57;
                    break;
            }

            theta *= UnitConv.CONV_DR;

            return theta;
        }
        private double getEdlBend()
        {
            double theta = 0.0;

            if (_cm.NumBend > 0)
                theta = _cm.GetBend(0).angle;

            return theta;
        }
        private int determineGpModel()
        {
            int model = 0;

            double od = _cm.GetDrillCollarAt(GeoPilotPosition).OD;
            if (od > 7.5 / 12.0)
                model = 9600;
            else if (od > 6.0 / 12)
                model = 7600;
            else
                model = 5200;

            return model;
        }
        private DrillCollar generateFakeBit()
        {
            DrillCollar comp = new DrillCollar();
            comp.bitDistance = 0.0;
            comp.OD = 8.5 / 12;
            comp.ID = 2 / 12;

            return comp;
        }
        private bool closeEnough(double a, double b)
        {
            if (Math.Abs(a - b) < 0.00001)
                return true;

            return false;
        }
    }
}
