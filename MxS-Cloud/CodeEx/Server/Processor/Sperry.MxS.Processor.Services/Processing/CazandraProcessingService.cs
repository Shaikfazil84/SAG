using Cazandra;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Processor.Common.Helpers;
using System.Data;

namespace Sperry.MxS.Processor.Services.Processing
{
    public class CazandraProcessingService
    {
        #region Field

        private clsCazandra _cazandraSandBox; 
        private const string SurveyIndicationFormat = "yyyy-MM-dd HH:mm:ss";

        #endregion

        #region Sandbox
        public WorkBenchCalculationResult SandboxCalculate(IList<Survey> refSurveys, Survey correctedSurvey)
        {
            ParametersHelper.CheckSurveys(refSurveys, correctedSurvey);
            ParametersHelper.Degree2Radian(refSurveys, correctedSurvey);
            ConvertBGMisToRadians(correctedSurvey);  //Calculation uses this value Radians.TODO This can go into SurveyAngle method in ExtendHelper. Bug 318580. 

            var sandboxCalculationResult = new WorkBenchCalculationResult();
            _cazandraSandBox = InitializeCazandra(correctedSurvey);
            PrepareCazandraSandbox(refSurveys, correctedSurvey);

            _cazandraSandBox.RawData.Clear();
            _cazandraSandBox.TfcData.Clear();
            _cazandraSandBox.TxyData.Clear();
            _cazandraSandBox.SfeData.Clear();
            _cazandraSandBox.DiyData.Clear();


            if (_cazandraSandBox.DoBzMisCalcs)
            {
                _cazandraSandBox.CalculateCtrValues();
                sandboxCalculationResult.CazandraCentreData = GetCazCentreData();
            }
            CalculateRawValues(sandboxCalculationResult);
            CalculateTfcValues(sandboxCalculationResult);
            CalculateTxyValues(sandboxCalculationResult);
            CalculateSfeValues(sandboxCalculationResult);
            CalculateDiyValues(sandboxCalculationResult);
            CalculatePosition(sandboxCalculationResult);
            SetInputToResult(sandboxCalculationResult);
            ParametersHelper.Radian2Degree(refSurveys, correctedSurvey);
            sandboxCalculationResult.Radian2Degree();
            return sandboxCalculationResult;
        }

        private void ConvertBGMisToRadians(Survey correctedSurvey)
        {
            if (!correctedSurvey.CazApplyBGMisCalcs) return;
            correctedSurvey.CazBGMis = correctedSurvey.CazBGMis * Math.PI/180.0; // Converting to radians
        }

        private void SetInputToResult(WorkBenchCalculationResult sandboxCalculationResult)
        {
            sandboxCalculationResult.CazandraInputData = new List<CazandraInputData>();
            foreach (clsInputData item in _cazandraSandBox.InputData)
            {
                sandboxCalculationResult.CazandraInputData.Add(
                    new CazandraInputData
                    {
                        Bx = item.Bx,
                        By = item.By,
                        Bz = item.Bz,
                        Gx = item.Gx,
                        Gy = item.Gy,
                        Gz = item.Gz,
                        Time = item.DateTime,
                        Depth = item.Depth
                    }
                    );
            }
        }

        private void CalculateDiyValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            if (_cazandraSandBox.DiydBx != 0 || _cazandraSandBox.DiydBy != 0
                || _cazandraSandBox.DiydBz != 0 || _cazandraSandBox.DiySx != 0
                || _cazandraSandBox.DiySy != 0 || _cazandraSandBox.DiyBzMisAng != 0
                || _cazandraSandBox.DiyBzMisDir != 0)
            {
                _cazandraSandBox.CalculateDiyValues();
                sandboxCalculationResult.CazandraDiyData = GetCazDiyData();
                sandboxCalculationResult.CazandraDiyAveData = GetCazDiyAveData();
                sandboxCalculationResult.CazandraDiyStdData = GetCazDiyStdData();
                sandboxCalculationResult.CazandraDiyFlag = _cazandraSandBox.Diy.Flag;
            }
            else
            {
                sandboxCalculationResult.CazandraDiyData = new List<CazandraDiyData>();
                sandboxCalculationResult.CazandraDiyAveData = new CazandraDiyAveData();
                sandboxCalculationResult.CazandraDiyStdData = new CazandraDiyStdData();
            }
        }

        private void CalculateSfeValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _cazandraSandBox.CalculateSfeValues();
            sandboxCalculationResult.CazandraSfeData = GetCazSfeData();
            sandboxCalculationResult.CazandraSfeAveData = GetCazSfeAveData();
            sandboxCalculationResult.CazandraSfeStdData = GetCazSfeStdData();
            sandboxCalculationResult.CazandraSfeAvexData = GetCazSfeAvexData();
            sandboxCalculationResult.CazandraSfeStdxData = GetCazSfeStdxData();
            sandboxCalculationResult.CazandraSfeFlag = _cazandraSandBox.Sfe.Flag;
        }

        private void CalculateTxyValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _cazandraSandBox.CalculateTxyValues();
            sandboxCalculationResult.CazandraTxyData = GetCazTxyData();
            sandboxCalculationResult.CazandraTxyAveData = GetCazTxyAveData();
            sandboxCalculationResult.CazandraTxyStdData = GetCazTxyStdData();
            sandboxCalculationResult.CazandraTxyAvexData = GetCazTxyAvexData();
            sandboxCalculationResult.CazandraTxyStdxData = GetCazTxyStdxData();
            sandboxCalculationResult.CazandraTxyFlag = _cazandraSandBox.Txy.Flag;
        }

        private void CalculateTfcValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _cazandraSandBox.CalculateTfcValues();
            sandboxCalculationResult.CazandraTfcData = GetCazTfcData();
            sandboxCalculationResult.CazandraTfcAveData = GetCazTfcAveData();
            sandboxCalculationResult.CazandraTfcStdData = GetCazTfcStdData();
            sandboxCalculationResult.CazandraTfcAvexData = GetCazTfcAvexData();
            sandboxCalculationResult.CazandraTfcStdxData = GetCazTfcStdxData();
            sandboxCalculationResult.CazandraTfcFlag = _cazandraSandBox.Tfc.Flag;
        }

        private void CalculateRawValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _cazandraSandBox.CalculateRawValues();
            sandboxCalculationResult.CazandraRawData = GetCazRawData();
            sandboxCalculationResult.CazandraRawAveData = GetCazRawAveData();
            sandboxCalculationResult.CazandraRawStdData = GetCazRawStdData();
            sandboxCalculationResult.CazandraRawFlag = _cazandraSandBox.Raw.Flag;
        }

        private void CalculatePosition(WorkBenchCalculationResult data)
        {
            var inclinations = data.CazandraRawData.OrderBy(item => item.Depth).Select(item => item.Inclination.Value).ToArray();
            CalculatePosition(data.CazandraDiyData, inclinations);
            CalculatePosition(data.CazandraRawData, inclinations);
            CalculatePosition(data.CazandraTfcData, inclinations);
            CalculatePosition(data.CazandraSfeData, inclinations);
            CalculatePosition(data.CazandraTxyData, inclinations);
        }

        private void CalculatePosition(IEnumerable<CazandraDataBase> src, IList<double> inclinations)
        {
            if (src == null || !src.Any())
                return;
            var data = src.OrderBy(item => item.Depth).ToList();
            data[0].NorthingLc = 0;
            data[0].EastingLc = 0;
            data[0].TVDLc = 0;
            data[0].NorthingSc = 0;
            data[0].EastingSc = 0;
            data[0].TVDSc = 0;
            data[0].NorthingLcMav = 0;
            data[0].EastingLcMav = 0;
            data[0].TVDLcMav = 0;
            double northingSc = 0;
            double northingLc = 0;
            double northingLcMav = 0;
            double eastingSc = 0;
            double eastingLc = 0;
            double eastingLcMav = 0;
            double tvdSc = 0;
            double tvdLc = 0;
            double tvdLcMav = 0;
            for (var i = 1; i < data.Count; i++)
            {
                var refPoint = data[i - 1];
                var tarPoint = data[i];
                var positions = CommonCalculation.CalcPositionValues(
                    inclinations[i], inclinations[i - 1],
                    tarPoint.AzLcTrue.Value,
                    refPoint.AzLcTrue.Value,
                    tarPoint.Depth.Value, refPoint.Depth.Value);
                northingLc += positions.NSDeparture;
                eastingLc += positions.EWDeparture;
                tvdLc += positions.TVD;
                tarPoint.NorthingLc = northingLc;
                tarPoint.EastingLc = eastingLc;
                tarPoint.TVDLc = tvdLc;

                positions = CommonCalculation.CalcPositionValues(
                    inclinations[i], inclinations[i - 1],
                    tarPoint.AzScTrue.Value,
                    refPoint.AzScTrue.Value,
                    tarPoint.Depth.Value, refPoint.Depth.Value);
                northingSc += positions.NSDeparture;
                eastingSc += positions.EWDeparture;
                tvdSc += positions.TVD;
                tarPoint.NorthingSc = northingSc;
                tarPoint.EastingSc = eastingSc;
                tarPoint.TVDSc = tvdSc;

                positions = CommonCalculation.CalcPositionValues(
                    inclinations[i], inclinations[i - 1],
                    tarPoint.AzLcMavTrue.Value,
                    refPoint.AzLcMavTrue.Value,
                    tarPoint.Depth.Value, refPoint.Depth.Value);
                northingLcMav += positions.NSDeparture;
                eastingLcMav += positions.EWDeparture;
                tvdLcMav += positions.TVD;
                tarPoint.NorthingLcMav = northingLcMav;
                tarPoint.EastingLcMav = eastingLcMav;
                tarPoint.TVDLcMav = tvdLcMav;
            }

        }

        private List<CazandraCentreData> GetCazCentreData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            var datas = new List<CazandraCentreData>();
            foreach (clsCentreData oElement in _cazandraSandBox.CentreData)
            {
                var data = new CazandraCentreData();
                data.Flag = oElement.Flag;
                data.Depth = oElement.Depth;
                data.Bx = oElement.Bx;
                data.By = oElement.By;
                data.Bz = oElement.Bz;
                data.Tfc = oElement.Tfc;
                data.Inc = oElement.Inc;
                data.Fld = oElement.Fld;
                data.BxCor = oElement.BxCor;
                data.ByCor = oElement.ByCor;
                data.BzCor = oElement.BzCor;
                data.TfcCor = oElement.TfcCor;
                data.IncCor = oElement.IncCor;
                data.FldCor = oElement.FldCor;
                data.dX = oElement.dX;
                data.dY = oElement.dY;
                data.MisAng = oElement.MisAng;
                data.MisDir = oElement.MisDir;

                datas.Add(data);
            }
            return datas;
        }

        private const double GcInfinity = 1E+30;

        private List<CazandraRawData> GetCazRawData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }

            var datas = new List<CazandraRawData>();
            var index = 0;
            foreach (clsRawData oElement in _cazandraSandBox.RawData)
            {
                var data = new CazandraRawData();
                data.Flag = oElement.Flag;

                data.Depth = oElement.Depth;
                data.DateTime = _cazandraSandBox.InputData[index].DateTime;
                data.Gx = oElement.Gx;
                data.Gy = oElement.Gy;
                data.Gz = oElement.Gz;
                data.Bx = oElement.Bx;
                data.By = oElement.By;
                data.Bz = oElement.Bz;
                data.dBzSc = oElement.dBzSc;
                data.dBzMAv = oElement.dBzMAv;
                data.Inclination = oElement.Inclination;
                data.Highside = oElement.Highside;
                data.HsSpread = oElement.HsSpread;
                data.AzSc = oElement.AzSc;
                data.AzLc = oElement.AzLc;
                data.AzLcMAv = oElement.AzLcMAv;
                data.AzScTrue = oElement.AzScTrue;
                data.AzLcTrue = oElement.AzLcTrue;
                data.AzLcMavTrue = oElement.AzLcMavTrue;
                data.Gt = oElement.Gt;
                data.Bc = oElement.Bc;
                data.Dipc = oElement.Dipc;
                data.BcMav = oElement.BcMav;
                data.DipcMav = oElement.DipcMav;
                data.dB = oElement.dB;
                data.dDip = oElement.dDip;
                data.BtDip = oElement.BtDip;
                data.dBMav = oElement.dBMav;
                data.dDipMav = oElement.dDipMav;
                data.BtDipMav = oElement.BtDipMav;
                data.BGmMav = ChangeSpecialValueToNaN(oElement.BGmMav);
                data.Sxy = ChangeSpecialValueToNaN(oElement.Sxy);
                data.SxyMav = ChangeSpecialValueToNaN(oElement.SxyMav);

                datas.Add(data);
                index += 1;
            }
            return datas;
        }

        private CazandraRawStdData GetCazRawStdData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraRawStdData
            {
                GtStd = _cazandraSandBox.Raw.GtStd,
                BcStd = _cazandraSandBox.Raw.BcStd,
                DipcStd = _cazandraSandBox.Raw.DipcStd,
                BcMavStd = _cazandraSandBox.Raw.BcMavStd,
                DipcMavStd = _cazandraSandBox.Raw.DipcMavStd,
                dBStd = _cazandraSandBox.Raw.dBStd,
                dDipStd = _cazandraSandBox.Raw.dDipStd,
                BtDipStd = _cazandraSandBox.Raw.BtDipStd,
                dBMavStd = _cazandraSandBox.Raw.dBMavStd,
                dDipMavStd = _cazandraSandBox.Raw.dDipMavStd,
                BtDipMavStd = _cazandraSandBox.Raw.BtDipMavStd,
                BGmMavStd = _cazandraSandBox.Raw.BGmMavStd,
                SxyStd = _cazandraSandBox.Raw.SxyStd,
                dBzSCStd = GetdBzSCStd(_cazandraSandBox.Raw, _cazandraSandBox),
                dBzMavStd = GetdBzMavStd(_cazandraSandBox.Raw, _cazandraSandBox)
            };
        }

        private CazandraRawAveData GetCazRawAveData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraRawAveData
            {
                GtAve = _cazandraSandBox.Raw.GtAve,
                BcAve = _cazandraSandBox.Raw.BcAve,
                DipcAve = _cazandraSandBox.Raw.DipcAve,
                BcMavAve = _cazandraSandBox.Raw.BcMavAve,
                DipcMavAve = _cazandraSandBox.Raw.DipcMavAve,
                dBAve = _cazandraSandBox.Raw.dBAve,
                dDipAve = _cazandraSandBox.Raw.dDipAve,
                BtDipAve = _cazandraSandBox.Raw.BtDipAve,
                dBMavAve = _cazandraSandBox.Raw.dBMavAve,
                dDipMavAve = _cazandraSandBox.Raw.dDipMavAve,
                BtDipMavAve = _cazandraSandBox.Raw.BtDipMavAve,
                BGmMavAve = _cazandraSandBox.Raw.BGmMavAve,
                SxyAve = _cazandraSandBox.Raw.SxyAve,
                dBzSCAve = GetdBzSCAve(_cazandraSandBox.Raw, _cazandraSandBox),
                dBzMavAve = GetdBzMavAve(_cazandraSandBox.Raw, _cazandraSandBox)
            };
        }

        private double ChangeSpecialValueToNaN(double data)
        {
            return Equals(Math.Abs(data), GcInfinity) ? double.NaN : data;
        }

        private List<CazandraTfcData> GetCazTfcData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            var index = 0;
            var datas = new List<CazandraTfcData>();
            foreach (clsTfcData oElement in _cazandraSandBox.TfcData)
            {
                var data = new CazandraTfcData();
                data.Flag = oElement.Flag;
                data.DateTime = _cazandraSandBox.InputData[index].DateTime;
                data.Depth = oElement.Depth;
                data.dBx = oElement.dBx;
                data.dBy = oElement.dBy;
                data.dBz = oElement.dBz;
                data.dBxAcc = oElement.dBxAcc;
                data.dByAcc = oElement.dByAcc;
                data.dBzAcc = oElement.dBzAcc;
                data.dBzSc = oElement.dBzSc;
                data.dBzMAv = oElement.dBzMAv;
                data.AzSc = oElement.AzSc;
                data.AzLc = oElement.AzLc;
                data.AzLcMAv = oElement.AzLcMAv;
                data.AzScTrue = oElement.AzScTrue;
                data.AzLcTrue = oElement.AzLcTrue;
                data.AzLcMavTrue = oElement.AzLcMavTrue;
                data.Bc = oElement.Bc;
                data.Dipc = oElement.Dipc;
                data.BcMav = oElement.BcMav;
                data.DipcMav = oElement.DipcMav;
                data.dB = oElement.dB;
                data.dDip = oElement.dDip;
                data.BtDip = oElement.BtDip;
                data.dBMav = oElement.dBMav;
                data.dDipMav = oElement.dDipMav;
                data.BtDipMav = oElement.BtDipMav;
                data.BGm = ChangeSpecialValueToNaN(oElement.BGm);
                data.BGmMav = ChangeSpecialValueToNaN(oElement.BGmMav);
                data.Sxy = ChangeSpecialValueToNaN(oElement.Sxy);
                data.SxyMav = ChangeSpecialValueToNaN(oElement.SxyMav);
                data.dBxMax = oElement.dBxMax;
                data.dBxMin = oElement.dBxMin;
                data.dByMax = oElement.dByMax;
                data.dByMin = oElement.dByMin;


                datas.Add(data);
                index += 1;
            }
            return datas;
        }

        private CazandraTfcStdData GetCazTfcStdData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTfcStdData
            {
                dBxStd = _cazandraSandBox.Tfc.dBxStd,
                dByStd = _cazandraSandBox.Tfc.dByStd,
                dBzStd = _cazandraSandBox.Tfc.dBzStd,
                BcStd = _cazandraSandBox.Tfc.BcStd,
                DipcStd = _cazandraSandBox.Tfc.DipcStd,
                BcMavStd = _cazandraSandBox.Tfc.BcMavStd,
                DipcMavStd = _cazandraSandBox.Tfc.DipcMavStd,
                dBStd = _cazandraSandBox.Tfc.dBStd,
                dDipStd = _cazandraSandBox.Tfc.dDipStd,
                BtDipStd = _cazandraSandBox.Tfc.BtDipStd,
                dBMavStd = _cazandraSandBox.Tfc.dBMavStd,
                dDipMavStd = _cazandraSandBox.Tfc.dDipMavStd,
                BtDipMavStd = _cazandraSandBox.Tfc.BtDipMavStd,
                BGmStd = _cazandraSandBox.Tfc.BGmStd,
                BGmMavStd = _cazandraSandBox.Tfc.BGmMavStd,
                SxyStd = _cazandraSandBox.Tfc.SxyStd,
                dBzSCStd = GetdBzSCStd(_cazandraSandBox.Tfc, _cazandraSandBox),
                dBzMavStd = GetdBzMavStd(_cazandraSandBox.Tfc, _cazandraSandBox)
            };
        }

        private Core.Common.Models.Workbench.Cazandra.CazandraTfcAveData GetCazTfcAveData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new Core.Common.Models.Workbench.Cazandra.CazandraTfcAveData
            {
                dBxAve = _cazandraSandBox.Tfc.dBxAve,
                dByAve = _cazandraSandBox.Tfc.dByAve,
                dBzAve = _cazandraSandBox.Tfc.dBzAve,
                BcAve = _cazandraSandBox.Tfc.BcAve,
                DipcAve = _cazandraSandBox.Tfc.DipcAve,
                BcMavAve = _cazandraSandBox.Tfc.BcMavAve,
                DipcMavAve = _cazandraSandBox.Tfc.DipcMavAve,
                dBAve = _cazandraSandBox.Tfc.dBAve,
                dDipAve = _cazandraSandBox.Tfc.dDipAve,
                BtDipAve = _cazandraSandBox.Tfc.BtDipAve,
                dBMavAve = _cazandraSandBox.Tfc.dBMavAve,
                dDipMavAve = _cazandraSandBox.Tfc.dDipMavAve,
                BtDipMavAve = _cazandraSandBox.Tfc.BtDipMavAve,
                BGmAve = _cazandraSandBox.Tfc.BGmAve,
                BGmMavAve = _cazandraSandBox.Tfc.BGmMavAve,
                SxyAve = _cazandraSandBox.Tfc.SxyAve,
                dBzSCAve = GetdBzSCAve(_cazandraSandBox.Tfc, _cazandraSandBox),
                dBzMavAve = GetdBzMavAve(_cazandraSandBox.Tfc, _cazandraSandBox)
            };
        }

        private CazandraTfcStdxData GetCazTfcStdxData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTfcStdxData
            {
                dBxStdx = _cazandraSandBox.Tfc.dBxStdx,
                dByStdx = _cazandraSandBox.Tfc.dByStdx
            };
        }

        private CazandraTfcAvexData GetCazTfcAvexData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTfcAvexData
            {
                dBxAvex = _cazandraSandBox.Tfc.dBxAvex,
                dByAvex = _cazandraSandBox.Tfc.dByAvex
            };
        }

        private List<CazandraTxyData> GetCazTxyData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            var index = 0;
            var datas = new List<CazandraTxyData>();
            foreach (clsTxyData oElement in _cazandraSandBox.TxyData)
            {
                var data = new CazandraTxyData();
                data.Flag = oElement.Flag;
                data.DateTime = _cazandraSandBox.InputData[index].DateTime;

                data.Depth = oElement.Depth;
                data.dBx = oElement.dBx;
                data.dBy = oElement.dBy;
                data.K = oElement.K;
                data.dBxAcc = oElement.dBxAcc;
                data.dByAcc = oElement.dByAcc;
                data.KAcc = oElement.KAcc;
                data.dBzSc = oElement.dBzSc;
                data.dBzMAv = oElement.dBzMAv;
                data.AzSc = oElement.AzSc;
                data.AzLc = oElement.AzLc;
                data.AzLcMAv = oElement.AzLcMAv;
                data.AzScTrue = oElement.AzScTrue;
                data.AzLcTrue = oElement.AzLcTrue;
                data.AzLcMavTrue = oElement.AzLcMavTrue;
                data.Bc = oElement.Bc;
                data.Dipc = oElement.Dipc;
                data.BcMav = oElement.BcMav;
                data.DipcMav = oElement.DipcMav;
                data.dB = oElement.dB;
                data.dDip = oElement.dDip;
                data.BtDip = oElement.BtDip;
                data.dBMav = oElement.dBMav;
                data.dDipMav = oElement.dDipMav;
                data.BtDipMav = oElement.BtDipMav;
                data.BGmMav = ChangeSpecialValueToNaN(oElement.BGmMav);
                data.BGm = ChangeSpecialValueToNaN(oElement.BGm);
                data.Sxy = ChangeSpecialValueToNaN(oElement.Sxy);
                data.SxyMav = ChangeSpecialValueToNaN(oElement.SxyMav);
                data.dBxMax = oElement.dBxMax;
                data.dBxMin = oElement.dBxMin;
                data.dByMax = oElement.dByMax;
                data.dByMin = oElement.dByMin;


                datas.Add(data);
                index += 1;
            }
            return datas;
        }

        private CazandraTxyStdData GetCazTxyStdData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTxyStdData
            {
                dBxStd = _cazandraSandBox.Txy.dBxStd,
                dByStd = _cazandraSandBox.Txy.dByStd,
                KStd = _cazandraSandBox.Txy.KStd,
                BcStd = _cazandraSandBox.Txy.BcStd,
                DipcStd = _cazandraSandBox.Txy.DipcStd,
                BcMavStd = _cazandraSandBox.Txy.BcMavStd,
                DipcMavStd = _cazandraSandBox.Txy.DipcMavStd,
                dBStd = _cazandraSandBox.Txy.dBStd,
                dDipStd = _cazandraSandBox.Txy.dDipStd,
                BtDipStd = _cazandraSandBox.Txy.BtDipStd,
                dBMavStd = _cazandraSandBox.Txy.dBMavStd,
                dDipMavStd = _cazandraSandBox.Txy.dDipMavStd,
                BtDipMavStd = _cazandraSandBox.Txy.BtDipMavStd,
                BGmMavStd = _cazandraSandBox.Txy.BGmMavStd,
                SxyStd = _cazandraSandBox.Txy.SxyStd,
                dBzSCStd = GetdBzSCStd(_cazandraSandBox.Txy, _cazandraSandBox),
                dBzMavStd = GetdBzMavStd(_cazandraSandBox.Txy, _cazandraSandBox)
            };
        }

        private CazandraTxyAveData GetCazTxyAveData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTxyAveData
            {
                dBxAve = _cazandraSandBox.Txy.dBxAve,
                dByAve = _cazandraSandBox.Txy.dByAve,
                KAve = _cazandraSandBox.Txy.KAve,
                BcAve = _cazandraSandBox.Txy.BcAve,
                DipcAve = _cazandraSandBox.Txy.DipcAve,
                BcMavAve = _cazandraSandBox.Txy.BcMavAve,
                DipcMavAve = _cazandraSandBox.Txy.DipcMavAve,
                dBAve = _cazandraSandBox.Txy.dBAve,
                dDipAve = _cazandraSandBox.Txy.dDipAve,
                BtDipAve = _cazandraSandBox.Txy.BtDipAve,
                dBMavAve = _cazandraSandBox.Txy.dBMavAve,
                dDipMavAve = _cazandraSandBox.Txy.dDipMavAve,
                BtDipMavAve = _cazandraSandBox.Txy.BtDipMavAve,
                BGmMavAve = _cazandraSandBox.Txy.BGmMavAve,
                SxyAve = _cazandraSandBox.Txy.SxyAve,
                dBzSCAve = GetdBzSCAve(_cazandraSandBox.Txy, _cazandraSandBox),
                dBzMavAve = GetdBzMavAve(_cazandraSandBox.Txy, _cazandraSandBox)
            };
        }

        private CazandraTxyStdxData GetCazTxyStdxData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTxyStdxData
            {
                dBxStdx = _cazandraSandBox.Txy.dBxStdx,
                dByStdx = _cazandraSandBox.Txy.dByStdx
            };
        }

        private CazandraTxyAvexData GetCazTxyAvexData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraTxyAvexData
            {
                dBxAvex = _cazandraSandBox.Txy.dBxAvex,
                dByAvex = _cazandraSandBox.Txy.dByAvex
            };
        }

        private List<CazandraSfeData> GetCazSfeData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            var datas = new List<CazandraSfeData>();
            var index = 0;
            foreach (clsSfeData oElement in _cazandraSandBox.SfeData)
            {
                var data = new CazandraSfeData();
                data.Flag = oElement.Flag;
                data.DateTime = _cazandraSandBox.InputData[index].DateTime;
                data.Depth = oElement.Depth;
                data.dBx = oElement.dBx;
                data.dBy = oElement.dBy;
                data.dBz = oElement.dBz;
                data.Sx = oElement.Sx;
                data.Sy = oElement.Sy;
                data.dBxAcc = oElement.dBxAcc;
                data.dByAcc = oElement.dByAcc;
                data.dBzAcc = oElement.dBzAcc;
                data.SxAcc = oElement.SxAcc;
                data.SyAcc = oElement.SyAcc;
                data.dBzSc = oElement.dBzSc;
                data.dBzMAv = oElement.dBzMAv;
                data.AzSc = oElement.AzSc;
                data.AzLc = oElement.AzLc;
                data.AzLcMAv = oElement.AzLcMAv;
                data.AzScTrue = oElement.AzScTrue;
                data.AzLcTrue = oElement.AzLcTrue;
                data.AzLcMavTrue = oElement.AzLcMavTrue;
                data.Bc = oElement.Bc;
                data.Dipc = oElement.Dipc;
                data.BcMav = oElement.BcMav;
                data.DipcMav = oElement.DipcMav;
                data.dB = oElement.dB;
                data.dDip = oElement.dDip;
                data.BtDip = oElement.BtDip;
                data.dBMav = oElement.dBMav;
                data.dDipMav = oElement.dDipMav;
                data.BtDipMav = oElement.BtDipMav;
                data.BGm = ChangeSpecialValueToNaN(oElement.BGm);
                data.BGmMav = ChangeSpecialValueToNaN(oElement.BGmMav);
                data.dBxMax = oElement.dBxMax;
                data.dBxMin = oElement.dBxMin;
                data.dByMax = oElement.dByMax;
                data.dByMin = oElement.dByMin;
                data.SxMax = oElement.SxMax;
                data.SxMin = oElement.SxMin;
                data.SyMax = oElement.SyMax;
                data.SyMin = oElement.SyMin;


                datas.Add(data);
                index += 1;

            }
            return datas;
        }

        private CazandraSfeStdData GetCazSfeStdData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraSfeStdData
            {
                dBxStd = _cazandraSandBox.Sfe.dBxStd,
                dByStd = _cazandraSandBox.Sfe.dByStd,
                dBzStd = _cazandraSandBox.Sfe.dBzStd,
                SxStd = _cazandraSandBox.Sfe.SxStd,
                SyStd = _cazandraSandBox.Sfe.SyStd,
                BcStd = _cazandraSandBox.Sfe.BcStd,
                DipcStd = _cazandraSandBox.Sfe.DipcStd,
                BcMavStd = _cazandraSandBox.Sfe.BcMavStd,
                DipcMavStd = _cazandraSandBox.Sfe.DipcMavStd,
                dBStd = _cazandraSandBox.Sfe.dBStd,
                dDipStd = _cazandraSandBox.Sfe.dDipStd,
                BtDipStd = _cazandraSandBox.Sfe.BtDipStd,
                dBMavStd = _cazandraSandBox.Sfe.dBMavStd,
                dDipMavStd = _cazandraSandBox.Sfe.dDipMavStd,
                BtDipMavStd = _cazandraSandBox.Sfe.BtDipMavStd,
                BGmStd = _cazandraSandBox.Sfe.BGmStd,
                BGmMavStd = _cazandraSandBox.Sfe.BGmMavStd,
                dBzSCStd = GetdBzSCStd(_cazandraSandBox.Sfe, _cazandraSandBox),
                dBzMavStd = GetdBzMavStd(_cazandraSandBox.Sfe, _cazandraSandBox)
            };
        }

        private CazandraSfeAveData GetCazSfeAveData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraSfeAveData
            {
                dBxAve = _cazandraSandBox.Sfe.dBxAve,
                dByAve = _cazandraSandBox.Sfe.dByAve,
                dBzAve = _cazandraSandBox.Sfe.dBzAve,
                SxAve = _cazandraSandBox.Sfe.SxAve,
                SyAve = _cazandraSandBox.Sfe.SyAve,
                BcAve = _cazandraSandBox.Sfe.BcAve,
                DipcAve = _cazandraSandBox.Sfe.DipcAve,
                BcMavAve = _cazandraSandBox.Sfe.BcMavAve,
                DipcMavAve = _cazandraSandBox.Sfe.DipcMavAve,
                dBAve = _cazandraSandBox.Sfe.dBAve,
                dDipAve = _cazandraSandBox.Sfe.dDipAve,
                BtDipAve = _cazandraSandBox.Sfe.BtDipAve,
                dBMavAve = _cazandraSandBox.Sfe.dBMavAve,
                dDipMavAve = _cazandraSandBox.Sfe.dDipMavAve,
                BtDipMavAve = _cazandraSandBox.Sfe.BtDipMavAve,
                BGmAve = _cazandraSandBox.Sfe.BGmAve,
                BGmMavAve = _cazandraSandBox.Sfe.BGmMavAve,
                dBzSCAve = GetdBzSCAve(_cazandraSandBox.Sfe, _cazandraSandBox),
                dBzMavAve = GetdBzMavAve(_cazandraSandBox.Sfe, _cazandraSandBox)
            };
        }

        private CazandraSfeStdxData GetCazSfeStdxData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraSfeStdxData
            {
                dBxStdx = _cazandraSandBox.Sfe.dBxStdx,
                dByStdx = _cazandraSandBox.Sfe.dByStdx,
                SxStdx = _cazandraSandBox.Sfe.SxStdx,
                SyStdx = _cazandraSandBox.Sfe.SyStdx
            };
        }

        private CazandraSfeAvexData GetCazSfeAvexData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraSfeAvexData
            {
                dBxAvex = _cazandraSandBox.Sfe.dBxAvex,
                dByAvex = _cazandraSandBox.Sfe.dByAvex,
                SxAvex = _cazandraSandBox.Sfe.SxAvex,
                SyAvex = _cazandraSandBox.Sfe.SyAvex
            };
        }

        private List<CazandraDiyData> GetCazDiyData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            var datas = new List<CazandraDiyData>();
            var index = 0;
            foreach (clsDiyData oElement in _cazandraSandBox.DiyData)
            {
                var data = new CazandraDiyData();
                data.Flag = oElement.Flag;

                data.DateTime = _cazandraSandBox.InputData[index].DateTime;
                data.Depth = oElement.Depth;
                data.Flag = oElement.Flag;
                data.dBx = oElement.dBx;
                data.dBy = oElement.dBy;
                data.dBz = oElement.dBz;
                data.Sx = oElement.Sx;
                data.Sy = oElement.Sy;
                data.BzMisAng = _cazandraSandBox.DiyBzMisAng;
                data.BzMisDir = _cazandraSandBox.DiyBzMisDir;
                data.dBzSc = oElement.dBzSc;
                data.dBzMAv = oElement.dBzMAv;
                data.AzSc = oElement.AzSc;
                data.AzLc = oElement.AzLc;
                data.AzLcMAv = oElement.AzLcMAv;
                data.AzScTrue = oElement.AzScTrue;
                data.AzLcTrue = oElement.AzLcTrue;
                data.AzLcMavTrue = oElement.AzLcMavTrue;
                data.Bc = oElement.Bc;
                data.Dipc = oElement.Dipc;
                data.BcMav = oElement.BcMav;
                data.DipcMav = oElement.DipcMav;
                data.dB = oElement.dB;
                data.dDip = oElement.dDip;
                data.BtDip = oElement.BtDip;
                data.dBMav = oElement.dBMav;
                data.dDipMav = oElement.dDipMav;
                data.BtDipMav = oElement.BtDipMav;
                data.BGm = ChangeSpecialValueToNaN(oElement.BGm);
                data.BGmMav = ChangeSpecialValueToNaN(oElement.BGmMav);
                data.Sxy = ChangeSpecialValueToNaN(oElement.Sxy);
                data.SxyMav = ChangeSpecialValueToNaN(oElement.SxyMav);
                datas.Add(data);
                index += 1;
            }
            return datas;
        }

        private CazandraDiyStdData GetCazDiyStdData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraDiyStdData
            {
                BcStd = _cazandraSandBox.Diy.BcStd,
                DipcStd = _cazandraSandBox.Diy.DipcStd,
                BcMavStd = _cazandraSandBox.Diy.BcMavStd,
                DipcMavStd = _cazandraSandBox.Diy.DipcMavStd,
                dBStd = _cazandraSandBox.Diy.dBStd,
                dDipStd = _cazandraSandBox.Diy.dDipStd,
                BtDipStd = _cazandraSandBox.Diy.BtDipStd,
                dBMavStd = _cazandraSandBox.Diy.dBMavStd,
                dDipMavStd = _cazandraSandBox.Diy.dDipMavStd,
                BtDipMavStd = _cazandraSandBox.Diy.BtDipMavStd,
                BGmStd = _cazandraSandBox.Diy.BGmStd,
                BGmMavStd = _cazandraSandBox.Diy.BGmMavStd,
                SxyStd = _cazandraSandBox.Diy.SxyStd,
                dBzSCStd = GetdBzSCStd(_cazandraSandBox.Diy, _cazandraSandBox),
                dBzMavStd = GetdBzMavStd(_cazandraSandBox.Diy, _cazandraSandBox)
            };
        }

        private CazandraDiyAveData GetCazDiyAveData()
        {
            if (_cazandraSandBox == null)
            {
                return null;
            }
            return new CazandraDiyAveData
            {
                BcAve = _cazandraSandBox.Diy.BcAve,
                DipcAve = _cazandraSandBox.Diy.DipcAve,
                BcMavAve = _cazandraSandBox.Diy.BcMavAve,
                DipcMavAve = _cazandraSandBox.Diy.DipcMavAve,
                dBAve = _cazandraSandBox.Diy.dBAve,
                dDipAve = _cazandraSandBox.Diy.dDipAve,
                BtDipAve = _cazandraSandBox.Diy.BtDipAve,
                dBMavAve = _cazandraSandBox.Diy.dBMavAve,
                dDipMavAve = _cazandraSandBox.Diy.dDipMavAve,
                BtDipMavAve = _cazandraSandBox.Diy.BtDipMavAve,
                BGmAve = _cazandraSandBox.Diy.BGmAve,
                BGmMavAve = _cazandraSandBox.Diy.BGmMavAve,
                SxyAve = _cazandraSandBox.Diy.SxyAve,
                dBzSCAve = GetdBzSCAve(_cazandraSandBox.Diy, _cazandraSandBox),
                dBzMavAve = GetdBzMavAve(_cazandraSandBox.Diy, _cazandraSandBox)
            };
        }

        private void PrepareCazandraSandbox(IList<Survey> refSurveys, Survey correctedSurvey)
        {
            _cazandraSandBox.InputData.Clear();
            _cazandraSandBox.InputData.Clear();
            var sExcludedStns = correctedSurvey.CazExcludedStns;
            var sIgnoredStns = correctedSurvey.CazIgnoredStns;

            foreach (var oSurvey in refSurveys)
            {
                var formatedDateTime = modGeneral.Date2String(oSurvey.DateTime);
                var flag = true;

                if (sExcludedStns != null && sExcludedStns.Contains(oSurvey.DateTime.ToString(SurveyIndicationFormat)))
                {
                    if (oSurvey.DateTime != correctedSurvey.DateTime || oSurvey.Depth.Equals((correctedSurvey.Depth)))//Bug 320406: [Client] main processor > Ica / Caz > excluded survey shows null and solution shows zero (should be processed)
                    {
                        continue;
                    }
                    //According to Ben, even if selected survey should be included in the array list even it is part of the excluded stations. This logic is repeated
                    //for SandboxPrepare and also in IcarusService
                }
                if (sIgnoredStns != null && sIgnoredStns.Contains(oSurvey.DateTime.ToString(SurveyIndicationFormat)))
                {
                    flag = false;
                }
                else
                {
                    if (!oSurvey.IsIIFRValid)
                    {
                        flag = false;
                    }
                }
                var nFlag = 1;
                modGeneral.BitSet(ref nFlag, 0, flag);

                double dDip = 0;
                double dDec = 0;
                double dBt = 0;
                switch (correctedSurvey.CazMagValsType)
                {

                    case MxSCazandraMagneticValsType.IIFR:
                        dDip = oSurvey.IIFRDip;
                        dDec = oSurvey.IIFRDec;
                        dBt = oSurvey.IIFRBt;
                        break;

                    case MxSCazandraMagneticValsType.IFR:
                        dDip = oSurvey.IFRDip;
                        dDec = oSurvey.IFRDec;
                        dBt = oSurvey.IFRBt;
                        break;

                    default:
                        dDip = oSurvey.MFMDip;
                        dDec = oSurvey.MFMDec;
                        dBt = oSurvey.MFMBt;
                        break;
                }

                double dGx = 0;
                double dGy = 0;
                double dGz = 0;
                if (correctedSurvey.CazApplyIcarus && correctedSurvey.RunIcarus && oSurvey.IcaGx + oSurvey.IcaGy + oSurvey.IcaGz != 0)
                {
                    dGx = oSurvey.IcaGx;
                    dGy = oSurvey.IcaGy;
                    dGz = oSurvey.IcaGz;
                }
                else
                {
                    dGx = oSurvey.Gx;
                    dGy = oSurvey.Gy;
                    dGz = oSurvey.Gz;
                }
                dGz = SetIcarusGz(correctedSurvey, oSurvey, dGz);
                _cazandraSandBox.InputData.add(new clsInputData(nFlag, oSurvey.DateTime, oSurvey.Depth, dGx, dGy, dGz, oSurvey.Bx, oSurvey.By, oSurvey.Bz, dDip, dBt, dDec));
            }
        }

        private static double SetIcarusGz(Survey correctedSurvey, Survey oSurvey, double dGz)
        {
            if (!correctedSurvey.UseIcarusGz)
            {
                dGz = oSurvey.Gz;
            }
            return dGz;
        }

        #endregion

        #region Process
        /// <summary>
        /// Cazandra compute.
        /// </summary>
        /// <param name="refSurveys">Cazandra use the surveys as input to correct the porcessing survey</param>
        /// <param name="correctedSurvey">The survey which need to be corrected by Cazandra solution 
        /// Azimuth value return with Magnetic Reference ,needs  convert before use 
        /// Dip Value return with Radian value 
        /// Highside return with Radian value 
        /// </param>
        public IList<CorrectedSurveyValues> Calculate(IList<Survey> refSurveys, Survey correctedSurvey)
        {
            ParametersHelper.CheckSurveys(refSurveys, correctedSurvey);
            ParametersHelper.Degree2Radian(refSurveys, correctedSurvey);
            ConvertBGMisToRadians(correctedSurvey); //Calculation uses this value Radians.TODO This can go into SurveyAngle method in ExtendHelper. Bug 318580. 

            var oCazandra = InitializeCazandra(correctedSurvey);
            var results = ComputeCazandra(oCazandra, refSurveys, correctedSurvey);

            ParametersHelper.Radian2Degree(results);
            return results;
        }

        private Survey FindRelateSurvey(Survey currentSurvey, IList<Survey> relateSurveys)
        {
            var aboveSurveys = relateSurveys.Where(survey => survey.Depth < currentSurvey.Depth);
            if (aboveSurveys != null && aboveSurveys.Any())
            {
                double maxDepth = aboveSurveys.Max(s => s.Depth);
                return aboveSurveys.FirstOrDefault(survey => survey.Depth == maxDepth);
            }
            return null;
        }

        //ToDo Refactor   
        private IList<CorrectedSurveyValues> ComputeCazandra(clsCazandra oCazandra, IList<Survey> surveys, Survey survey)
        {
            var sExcludedStns = survey.CazExcludedStns;
            var sIgnoredStns = survey.CazIgnoredStns;         

            var nElement = 0;
            var nElementCounter = 0;

            //var relateSurvey = FindRelateSurvey(survey,surveys);


            //----- loop through each survey record looking for the surveys that
            //      are on the same run and shallower than the current survey depth
            //      flag stations that are disabled and flag the surveys that are
            //      listed in the list of excluded surveys
            foreach (var oSurvey in surveys)
            {
                if (oSurvey.RunId != survey.RunId)
                    continue;

                if (oSurvey.DateTime == survey.DateTime)
                    nElement = nElementCounter;

                var formatedDateTime = modGeneral.Date2String(oSurvey.DateTime);
                var flag = true;
                if (sExcludedStns != null && sExcludedStns.Contains(oSurvey.DateTime.ToString(SurveyIndicationFormat)))
                {
                    if (oSurvey.DateTime != survey.DateTime) //Bug 320406: [Client] main processor > Ica / Caz > excluded survey shows null and solution shows zero (should be processed)
                    {
                        continue;
                    }
                    //According to Ben, even if selected survey should be included in the array list even it is part of the excluded stations. This logic is repeated
                    //for SandboxPrepare and also in IcarusService
                }
                if (sIgnoredStns != null && sIgnoredStns.Contains(oSurvey.DateTime.ToString(SurveyIndicationFormat)))
                {
                    flag = false;
                }
                else
                {
                    if (!oSurvey.IsIIFRValid)
                    {
                        flag = false;
                    }
                }
                var nFlag = 1;
                modGeneral.BitSet(ref nFlag, 0, flag);

                //----- apply Btotal, Dip and declination to cazandra according to the preference
                double dDip = 0;
                double dDec = 0;
                double dBt = 0;
                double dGx = 0;
                double dGy = 0;
                double dGz = 0;

                switch (oSurvey.CazMagValsType)
                {

                    case MxSCazandraMagneticValsType.IIFR:
                        dDip = oSurvey.IIFRDip;
                        dDec = oSurvey.IIFRDec;
                        dBt = oSurvey.IIFRBt;
                        break;
                    case MxSCazandraMagneticValsType.IFR:
                        dDip = oSurvey.IFRDip;
                        dDec = oSurvey.IFRDec;
                        dBt = oSurvey.IFRBt;
                        break;
                    case MxSCazandraMagneticValsType.BGGM:
                        dDip = oSurvey.MFMDip;
                        dDec = oSurvey.MFMDec;
                        dBt = oSurvey.MFMBt;
                        break;
                }

                if (dDip <= 0.0 && dDec <= 0.0 && dBt <= 0.0)
                {
                    if (oSurvey.CazMagValsType == MxSCazandraMagneticValsType.IFR)
                    {
                        dDip = oSurvey.MFMDip;
                        dDec = oSurvey.MFMDec;
                        dBt = oSurvey.MFMBt;
                    }
                    else if (oSurvey.CazMagValsType == MxSCazandraMagneticValsType.IIFR)
                    {
                        dDip = oSurvey.IFRDip;
                        dDec = oSurvey.IFRDec;
                        dBt = oSurvey.IFRBt;
                        if (dDip <= 0.0 && dDec <= 0.0 && dBt <= 0.0)
                        {
                            dDip = oSurvey.MFMDip;
                            dDec = oSurvey.MFMDec;
                            dBt = oSurvey.MFMBt;
                        }
                    }
                }

                if (survey.CazApplyIcarus && survey.RunIcarus && oSurvey.IcaGx + oSurvey.IcaGy + oSurvey.IcaGz != 0)
                {
                    dGx = oSurvey.IcaGx;
                    dGy = oSurvey.IcaGy;
                    dGz = oSurvey.IcaGz;
                }
                else
                {
                    dGx = oSurvey.Gx;
                    dGy = oSurvey.Gy;
                    dGz = oSurvey.Gz;
                }
                if (!survey.UseIcarusGz)
                    dGz = oSurvey.Gz;

                oCazandra.InputData.add(new clsInputData(nFlag, oSurvey.DateTime, oSurvey.Depth, dGx, dGy, dGz, oSurvey.Bx, oSurvey.By, oSurvey.Bz, dDip, dBt, dDec));
                nElementCounter++;
            }

            //----- if there are enough surveys to perform the Cazandra calculations...
            if (oCazandra.InputData.Count >= survey.CazCalcStns)
            {

                var sSolution = survey.CazSolution;

                if (survey.CazDoBzMisCalcs)
                {
                    oCazandra.CalculateCtrValues();
                }

                switch (survey.CazMagValsType)
                {

                    case MxSCazandraMagneticValsType.IIFR:
                        survey.CazDec = survey.IIFRDec;
                        break;

                    case MxSCazandraMagneticValsType.IFR:
                        survey.CazDec = survey.IFRDec;
                        break;

                    case MxSCazandraMagneticValsType.BGGM:
                        survey.CazDec = survey.MFMDec;
                        break;

                }

                //----- perform the cazandra calculations according to the oCurrentSurvey.CazSolution
                //int nElement = oCazandra.InputData.Count - 1;
                switch (survey.CazSolution)
                {
                    case MxSCazandraSolution.AzimuthLongCollarMavRaw://Az L MAv (RAW)":
                        return GetLongCollarMavRawCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarMavTFC://Az L MAv (TFC)":
                        return GetLongCollarMavTFCCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarMavTrans://"Az L MAv (Trans)":
                        return GetLongCollarMavTransCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarMavSFE://:"Az L MAv (SFE)":
                        return GetLongCollarMavSFECalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarMavOSS://"Az L MAv (DIY)":
                        return GetLongCollarMavDIYCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthShortCollarRaw://"Az S (Raw)":
                        return GetShortCollarRAWCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarRaw://"Az L (Raw)":
                        return GetLongCollarRAWCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthShortCollarTFC://"Az S (TFC)":
                        return GetShortCollarTFCCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarTFC://"Az L (TFC)":
                        return GetLongCollarTFCCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthShortCollarTrans://"Az S (Trans)":
                        return GetShortCollarTransCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarTrans://"Az L (Trans)":
                        return GetLongCollarTransCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthShortCollarSFE://"Az S (SFE)":
                        return GetShortCollarSFECalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarSFE://"Az L (SFE)":
                        return GetLongCollarSFECalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthShortCollarOSS://"Az S (DIY)":
                        return GetShortCollarDIYCalcResult(oCazandra, surveys);
                    case MxSCazandraSolution.AzimuthLongCollarOSS://"Az L (DIY)":
                        return GetLongCollarDIYCalcResult(oCazandra, surveys);
                }
            }
            return null;
        }
        private void GetCommonResult(clsCazandra oCazandra, IList<Survey> surveys, int i, CorrectedSurveyValues values)
        {
            Survey survey;
            Survey relateSurvey;
            GetCurrentSurveyData(oCazandra, surveys, i, out survey, out relateSurvey);
            if (survey == null)
                return;
            values.Gx = survey.Gx;
            values.Gy = survey.Gy;
            values.Gz = survey.Gz;
            values.Inclination = survey.IcaInc;         
            values.Bv = CommonCalculation.CalcBv(values.BTotal, values.Dip);
            values.Bh = CommonCalculation.CalcBh(values.BTotal, values.Dip);         
            values.Boxy = CommonCalculation.CalcBoxy(values.Bx.Value, values.By.Value);
            if (relateSurvey != null)
            {
                var positionValue = CommonCalculation.CalcPositionValues(survey.GxyzInclination, survey.ReferenceInclination,
                    values.Azimuth, relateSurvey.Azimuth, survey.Depth, relateSurvey.Depth);
                values.NSDeparture = positionValue.NSDeparture;
                values.EWDeparture = positionValue.EWDeparture;
                values.TVD = positionValue.TVD;
            }
            values.CalculationType = MxSCalculationType.Caz;
            values.DateTime = survey.DateTime;
            values.Depth = survey.Depth;
        }

        private void GetCurrentSurveyData(clsCazandra oCazandra, IList<Survey> surveys, int i, out Survey currentSurvey, out Survey relateSurvey)
        {
            var depth = oCazandra.InputData[i].Depth;
            var datetime = oCazandra.InputData[i].DateTime;
            currentSurvey = surveys.FirstOrDefault(survey => Math.Abs(survey.Depth - depth) < 0.000001 && survey.DateTime == datetime);
            relateSurvey = FindRelateSurvey(currentSurvey, surveys);
        }
        private IList<CorrectedSurveyValues> GetLongCollarMavRawCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i)
                    continue;                    
                var values = new CorrectedSurveyValues();              
                values.BTotal = oCazandra.RawData[i].BcMav;
                values.Dip = oCazandra.RawData[i].DipcMav;
                values.Azimuth = oCazandra.RawData[i].AzLcMAv;
                values.BTotalDip = oCazandra.RawData[i].BtDipMav;
                values.Bx = oCazandra.RawData[i].Bx;
                values.By = oCazandra.RawData[i].By;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.RawData[i].dBzMAv;

                GetCommonResult(oCazandra, surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetLongCollarMavTFCCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateTfcValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.TfcData.Count <= i)
                    continue;           
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.TfcData[i].BcMav;
                values.Dip = oCazandra.TfcData[i].DipcMav;
                values.Azimuth = oCazandra.TfcData[i].AzLcMAv;
                values.BTotalDip = oCazandra.TfcData[i].BtDipMav;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.TfcData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.TfcData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.TfcData[i].dBzMAv;           
                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;        
        }

        private IList<CorrectedSurveyValues> GetLongCollarMavTransCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateTxyValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.TxyData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.TxyData[i].BcMav;
                values.Dip = oCazandra.TxyData[i].DipcMav;
                values.Azimuth = oCazandra.TxyData[i].AzLcMAv;
                values.BTotalDip = oCazandra.TxyData[i].BtDipMav;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.TxyData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.TxyData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.TxyData[i].dBzMAv;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetLongCollarMavSFECalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateSfeValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            CheckIFRForSfe(oCazandra);
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.SfeData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.SfeData[i].BcMav;
                values.Dip = oCazandra.SfeData[i].DipcMav;
                values.Azimuth = oCazandra.SfeData[i].AzLcMAv;
                values.BTotalDip = oCazandra.SfeData[i].BtDipMav;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.SfeData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.SfeData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.SfeData[i].dBzMAv;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private static void CheckIFRForSfe(clsCazandra oCazandra)
        {
            if (oCazandra.SfeData.Count == 0 && oCazandra.IFRData == false)
                throw new Exception("No IFR, so can not get SFE Reslut");
        }

        private IList<CorrectedSurveyValues> GetLongCollarMavDIYCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateDiyValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.DiyData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.DiyData[i].BcMav;
                values.Dip = oCazandra.DiyData[i].DipcMav;
                values.Azimuth = oCazandra.DiyData[i].AzLcMAv;
                values.BTotalDip = oCazandra.DiyData[i].BtDipMav;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.DiyData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.DiyData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.DiyData[i].dBzMAv;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet; 
        }

        private IList<CorrectedSurveyValues> GetShortCollarRAWCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.RawData[i].Bc;
                values.Dip = oCazandra.RawData[i].Dipc;
                values.Azimuth = oCazandra.RawData[i].AzSc;
                values.BTotalDip = oCazandra.RawData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx;
                values.By = oCazandra.RawData[i].By;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.RawData[i].dBzSc;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;       
        }

        private IList<CorrectedSurveyValues> GetLongCollarRAWCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.RawData[i].Bc;
                values.Dip = oCazandra.RawData[i].Dipc;
                values.Azimuth = oCazandra.RawData[i].AzLc;
                values.BTotalDip = oCazandra.RawData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx;
                values.By = oCazandra.RawData[i].By;
                values.Bz = oCazandra.RawData[i].Bz; 

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;        
        }

        private IList<CorrectedSurveyValues> GetShortCollarTFCCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateTfcValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.TfcData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.TfcData[i].Bc;
                values.Dip = oCazandra.TfcData[i].Dipc;
                values.Azimuth = oCazandra.TfcData[i].AzSc;
                values.BTotalDip = oCazandra.TfcData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.TfcData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.TfcData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.TfcData[i].dBzSc;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;    
        }

        private IList<CorrectedSurveyValues> GetLongCollarTFCCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateTfcValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.TfcData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.TfcData[i].Bc;
                values.Dip = oCazandra.TfcData[i].Dipc;
                values.Azimuth = oCazandra.TfcData[i].AzLc;
                values.BTotalDip = oCazandra.TfcData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.TfcData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.TfcData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.TfcData[i].dBz;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;     
        }

        private IList<CorrectedSurveyValues> GetShortCollarTransCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateTxyValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.TxyData.Count <= i)
                    continue;       
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.TxyData[i].Bc;
                values.Dip = oCazandra.TxyData[i].Dipc;
                values.Azimuth = oCazandra.TxyData[i].AzSc;
                values.BTotalDip = oCazandra.TxyData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.TxyData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.TxyData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.TxyData[i].dBzSc;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;           
        }

        private IList<CorrectedSurveyValues> GetLongCollarTransCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateTxyValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.TxyData.Count <= i)
                    continue;    
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.TxyData[i].Bc;
                values.Dip = oCazandra.TxyData[i].Dipc;
                values.Azimuth = oCazandra.TxyData[i].AzLc;
                values.BTotalDip = oCazandra.TxyData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.TxyData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.TxyData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetShortCollarSFECalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateSfeValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            CheckIFRForSfe(oCazandra);
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.SfeData.Count <= i)
                    continue;    
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.SfeData[i].Bc;
                values.Dip = oCazandra.SfeData[i].Dipc;
                values.Azimuth = oCazandra.SfeData[i].AzSc;
                values.BTotalDip = oCazandra.SfeData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.SfeData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.SfeData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.SfeData[i].dBzSc;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetLongCollarSFECalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateSfeValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            CheckIFRForSfe(oCazandra);
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.SfeData.Count <= i)
                    continue;    
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.SfeData[i].Bc;
                values.Dip = oCazandra.SfeData[i].Dipc;
                values.Azimuth = oCazandra.SfeData[i].AzLc;
                values.BTotalDip = oCazandra.SfeData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.SfeData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.SfeData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.SfeData[i].dBz;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetShortCollarDIYCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateDiyValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.DiyData.Count <= i)
                    continue;    
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.DiyData[i].Bc;
                values.Dip = oCazandra.DiyData[i].Dipc;
                values.Azimuth = oCazandra.DiyData[i].AzSc;
                values.BTotalDip = oCazandra.DiyData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.DiyData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.DiyData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.DiyData[i].dBzSc;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetLongCollarDIYCalcResult(clsCazandra oCazandra, IList<Survey> surveys)
        {
            oCazandra.CalculateRawValues();
            oCazandra.CalculateDiyValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < surveys.Count; i++)
            {
                if (oCazandra.RawData.Count <= i || oCazandra.DiyData.Count <= i)
                    continue;    
                var values = new CorrectedSurveyValues();
                values.BTotal = oCazandra.DiyData[i].Bc;
                values.Dip = oCazandra.DiyData[i].Dipc;
                values.Azimuth = oCazandra.DiyData[i].AzLc;
                values.BTotalDip = oCazandra.DiyData[i].BtDip;
                values.Bx = oCazandra.RawData[i].Bx + oCazandra.DiyData[i].dBx;
                values.By = oCazandra.RawData[i].By + oCazandra.DiyData[i].dBy;
                values.Bz = oCazandra.RawData[i].Bz + oCazandra.DiyData[i].dBz;

                GetCommonResult(oCazandra,surveys, i, values);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        #endregion

        #region Common Function

        private clsCazandra InitializeCazandra(Survey survey)
        {
            var oCazandra = new clsCazandra();
            //survey.CazVersion = System.Reflection.Assembly.GetAssembly(typeof(Cazandra.clsCazandra)).GetName().Version.ToString();
            oCazandra.SilentMode = true;            
            //oCurrentSurvey.MinBzStations
            oCazandra.MinBzStations = 7;
            oCazandra.RowsForSpread = survey.CazCalcStns < 1 ? 7 : survey.CazCalcStns; //Zhiqin, set RowsForSpread default to 7, and should never be less than 1;  
            oCazandra.DiydBx = survey.CazDIYdBx;
            oCazandra.DiydBy = survey.CazDIYdBy;
            oCazandra.DiydBz = survey.CazDIYdBz;
            oCazandra.DiySx = survey.CazDIYsBx;
            oCazandra.DiySy = survey.CazDIYsBy;
            oCazandra.DiyBzMisAng = survey.CazDIYBzMisAng;
            oCazandra.DiyBzMisDir = survey.CazDIYBzMisDir;
            oCazandra.IFRData = survey.CazIFRData;
            //oCurrentSurvey.CazApplyBGMisCalcs
            oCazandra.DoBGMisCalcs = true;
            oCazandra.DoBzMisCalcs = survey.CazDoBzMisCalcs;
            oCazandra.BGMis = survey.CazApplyBGMisCalcs ? survey.CazBGMis : 0;
            oCazandra.BzOffset = survey.CazBzOffset;

            SetQuadrant(survey.CazRawQuad, ref oCazandra.Raw.Flag);
            SetQuadrant(survey.CazTfcQuad, ref oCazandra.Tfc.Flag);
            SetQuadrant(survey.CazRawQuad, ref oCazandra.Txy.Flag);
            SetQuadrant(survey.CazRawQuad, ref oCazandra.Sfe.Flag);
            SetQuadrant(survey.CazRawQuad, ref oCazandra.Diy.Flag);

            //----- Test data for Cazandra Calculations
            oCazandra.GtMin = 1 - 0.005;
            oCazandra.GtMax = 1 + 0.005;

            oCazandra.NorthRef = Convert.ToInt32(survey.NorthRef);
            oCazandra.Convergence = survey.GridConvergence;

            return oCazandra;
        }

        private void SetQuadrant(MxSQuadrant quad, ref int flag)
        {
            switch (quad)
            {
                case MxSQuadrant.North:
                    modGeneral.BitSet(ref flag, 12, true);
                    break;
                case MxSQuadrant.South:

                    modGeneral.BitSet(ref flag, 13, true);
                    break;
                case MxSQuadrant.Minimum:

                    modGeneral.BitSet(ref flag, 11, true);
                    break;
                default: modGeneral.BitSet(ref flag, 10, true);
                    break;
            }
        }


        private static double GetdBzSCAve(clsRaw value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.RawData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.RawData[i].Flag, 0))
                    inputs.Add(clsCazandra.RawData[i].dBzSc);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzMavAve(clsRaw value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.RawData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.RawData[i].Flag, 0))
                    inputs.Add(clsCazandra.RawData[i].dBzMAv);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzSCStd(clsRaw value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.RawData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.RawData[i].Flag, 0))
                    inputs.Add(clsCazandra.RawData[i].dBzSc);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }

        private static double GetdBzMavStd(clsRaw value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.RawData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.RawData[i].Flag, 0))
                    inputs.Add(clsCazandra.RawData[i].dBzMAv);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }


        private static double GetdBzSCAve(clsTfc value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TfcData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TfcData[i].Flag, 0))
                    inputs.Add(clsCazandra.TfcData[i].dBzSc);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzMavAve(clsTfc value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TfcData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TfcData[i].Flag, 0))
                    inputs.Add(clsCazandra.TfcData[i].dBzMAv);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzSCStd(clsTfc value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TfcData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TfcData[i].Flag, 0))
                    inputs.Add(clsCazandra.TfcData[i].dBzSc);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }

        private static double GetdBzMavStd(clsTfc value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TfcData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TfcData[i].Flag, 0))
                    inputs.Add(clsCazandra.TfcData[i].dBzMAv);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }


        private static double GetdBzSCAve(clsTxy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TxyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TxyData[i].Flag, 0))
                    inputs.Add(clsCazandra.TxyData[i].dBzSc);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzMavAve(clsTxy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TxyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TxyData[i].Flag, 0))
                    inputs.Add(clsCazandra.TxyData[i].dBzMAv);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzSCStd(clsTxy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TxyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TxyData[i].Flag, 0))
                    inputs.Add(clsCazandra.TxyData[i].dBzSc);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }

        private static double GetdBzMavStd(clsTxy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.TxyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.TxyData[i].Flag, 0))
                    inputs.Add(clsCazandra.TxyData[i].dBzMAv);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }


        private static double GetdBzSCAve(clsSfe value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.SfeData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.SfeData[i].Flag, 0))
                    inputs.Add(clsCazandra.SfeData[i].dBzSc);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzMavAve(clsSfe value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.SfeData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.SfeData[i].Flag, 0))
                    inputs.Add(clsCazandra.SfeData[i].dBzMAv);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzSCStd(clsSfe value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.SfeData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.SfeData[i].Flag, 0))
                    inputs.Add(clsCazandra.SfeData[i].dBzSc);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }

        private static double GetdBzMavStd(clsSfe value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.SfeData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.SfeData[i].Flag, 0))
                    inputs.Add(clsCazandra.SfeData[i].dBzMAv);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }


        private static double GetdBzSCAve(clsDiy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.DiyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.DiyData[i].Flag, 0))
                    inputs.Add(clsCazandra.DiyData[i].dBzSc);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzMavAve(clsDiy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.DiyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.DiyData[i].Flag, 0))
                    inputs.Add(clsCazandra.DiyData[i].dBzMAv);
            }
            return CommonCalculation.CalculationAve(inputs.ToArray());
        }

        private static double GetdBzSCStd(clsDiy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.DiyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.DiyData[i].Flag, 0))
                    inputs.Add(clsCazandra.DiyData[i].dBzSc);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }

        private static double GetdBzMavStd(clsDiy value, clsCazandra clsCazandra)
        {
            var inputs = new List<double>();
            for (var i = 0; i < clsCazandra.DiyData.Count; i++)
            {
                if (modGeneral.BitGet(clsCazandra.DiyData[i].Flag, 0))
                    inputs.Add(clsCazandra.DiyData[i].dBzMAv);
            }
            return CommonCalculation.CalculationStd(inputs.ToArray());
        }

        #endregion
    }
}
