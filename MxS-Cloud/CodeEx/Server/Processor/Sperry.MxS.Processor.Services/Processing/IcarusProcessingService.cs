using System;
using System.Collections.Generic;
using System.Reflection;
using Cazandra;
using Icarus;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.Icarus;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Processor.Common.Helpers;

namespace Sperry.MxS.Processor.Services.Processing
{
    public class IcarusProcessingService
    {
        #region fields
        private clsIcarus _clsIcarusForSandbox = null;

        private const double DefaultIcaDIYGzMisAng = 0;
        private const double DefaultIcaDIYGzMisDir = 0;
        private const bool DefaultDoGzMisCalcs = false;
        private const string SurveyIndicationFormat = "yyyy-MM-dd HH:mm:ss";
        #endregion

        #region public mehhods

        /// <summary>
        /// Icarus compute.
        /// </summary>
        /// <param name="refSurveys">icarus use the surveys as input to correct the porcessing survey</param>
        /// <param name="correctedSurvey">The survey which need to be corrected by Cazandra solution</param>
        public IList<CorrectedSurveyValues> Calculate(IList<Survey> refSurveys, Survey correctedSurvey)
        {
            ParametersHelper.CheckSurveys(refSurveys, correctedSurvey);
            ParametersHelper.Degree2Radian(refSurveys, correctedSurvey);

            var oIcarus = InitializeIcarus(refSurveys,correctedSurvey);
            var results =  ComputeIcarus(oIcarus, correctedSurvey);

            ParametersHelper.Radian2Degree(results);
            return results;
        }

        /// <summary>
        /// Icarus sandbox compute.
        /// </summary>
        /// <param name="refSurveys">icarus use the surveys as input to correct the porcessing survey</param>
        /// <param name="correctedSurvey">The survey which need to be corrected by Cazandra solution</param>
        public WorkBenchCalculationResult SandboxCalculate(IList<Survey> refSurveys, Survey correctedSurvey)
        {
            ParametersHelper.CheckSurveys(refSurveys, correctedSurvey);
            ParametersHelper.Degree2Radian(refSurveys, correctedSurvey);
            var sandboxCalculationResult = new WorkBenchCalculationResult();
            _clsIcarusForSandbox = InitializeIcarus(refSurveys, correctedSurvey);

            _clsIcarusForSandbox.CentreData.Clear();
            _clsIcarusForSandbox.CalculateCtrValues();
            sandboxCalculationResult.IcarusCentreData = GetCentreData();
            CalculateRawValues(sandboxCalculationResult);
            CalculateTfcValues(sandboxCalculationResult);
            CalculateTxyValues(sandboxCalculationResult);
            CalculateSfeValues(sandboxCalculationResult);
            CalculateDiyValues(sandboxCalculationResult);
            ParametersHelper.Radian2Degree(refSurveys, correctedSurvey);
            sandboxCalculationResult.Radian2Degree();
            return sandboxCalculationResult;
        }

        private void CalculateDiyValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _clsIcarusForSandbox.DiyData.Clear();

            _clsIcarusForSandbox.CalculateDiyValues();
            sandboxCalculationResult.IcarusDiyData = GetDiyData();
            sandboxCalculationResult.IcarusDiyAveData = GetDiyAveData();
            sandboxCalculationResult.IcarusDiyStdData = GetDiyStdData();
            sandboxCalculationResult.IcarusDiyFlag = _clsIcarusForSandbox.Diy.Flag;

        }

        private void CalculateSfeValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _clsIcarusForSandbox.SfeData.Clear();
            _clsIcarusForSandbox.CalculateSfeValues();
            sandboxCalculationResult.IcarusSfeData = GetSfeData();
            sandboxCalculationResult.IcarusSfeAveData = GetSfeAveData();
            sandboxCalculationResult.IcarusSfeStdData = GetSfeStdData();
            sandboxCalculationResult.IcarusSfeAvexData = GetSfeAvexData();
            sandboxCalculationResult.IcarusSfeStdxData = GetSfeStdxData();
            sandboxCalculationResult.IcarusSfeFlag = _clsIcarusForSandbox.Sfe.Flag;
        }

        private void CalculateTxyValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _clsIcarusForSandbox.TxyData.Clear();
            _clsIcarusForSandbox.CalculateTxyValues();
            sandboxCalculationResult.IcarusTxyData = GetTxyData();
            sandboxCalculationResult.IcarusTxyAveData = GetTxyAveData();
            sandboxCalculationResult.IcarusTxyStdData = GetTxyStdData();
            sandboxCalculationResult.IcarusTxyAvexData = GetTxyAvexData();
            sandboxCalculationResult.IcarusTxyStdxData = GetTxyStdxData();
            sandboxCalculationResult.IcarusTxyFlag = _clsIcarusForSandbox.Txy.Flag;
        }

        private void CalculateTfcValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _clsIcarusForSandbox.TfcData.Clear();
            _clsIcarusForSandbox.CalculateTfcValues();
            sandboxCalculationResult.IcarusTfcData = GetTfcData();
            sandboxCalculationResult.IcarusTfcAveData = GetTfcAveData();
            sandboxCalculationResult.IcarusTfcStdData = GetTfcStdData();
            sandboxCalculationResult.IcarusTfcAvexData = GetTfcAvexData();
            sandboxCalculationResult.IcarusTfcStdxData = GetTfcStdxData();
            sandboxCalculationResult.IcarusTfcFlag = _clsIcarusForSandbox.Tfc.Flag;
        }

        private void CalculateRawValues(WorkBenchCalculationResult sandboxCalculationResult)
        {
            _clsIcarusForSandbox.RawData.Clear();
            _clsIcarusForSandbox.CalculateRawValues();
            sandboxCalculationResult.IcarusRawData = GetRawData();
            sandboxCalculationResult.IcarusRawAveData = GetRawAveData();
            sandboxCalculationResult.IcarusRawStdData = GetRawStdData();
            sandboxCalculationResult.IcarusRawFlag = _clsIcarusForSandbox.Raw.Flag;
        }
        #endregion

        #region private methods
        private clsIcarus InitializeIcarus(IList<Survey> refSurveys, Survey correctedSurvey)
        {
            var oIcarus = new clsIcarus();



            correctedSurvey.IcaVersion = Assembly.GetAssembly(typeof(clsIcarus)).GetName().Version.ToString();
            oIcarus.SilentMode = true;
            oIcarus.MinGzStations = 7;
            oIcarus.RowsForSpread = correctedSurvey.IcaCalcStns;
            oIcarus.Gravity = correctedSurvey.IcaGravity;

            oIcarus.DiydGx = correctedSurvey.IcaDIYdGx;
            oIcarus.DiydGy = correctedSurvey.IcaDIYdGy;
            oIcarus.DiydGz = correctedSurvey.IcaDIYdGz;
            oIcarus.DiysGx = correctedSurvey.IcaDIYsGx;
            oIcarus.DiysGy = correctedSurvey.IcaDIYsGy;
            oIcarus.DiyGzMisAng = DefaultIcaDIYGzMisAng;// correctedSurvey.IcaDIYGzMisAng;
            oIcarus.DiyGzMisDir = DefaultIcaDIYGzMisDir;//correctedSurvey.IcaDIYGzMisAng;
            oIcarus.DoGzMisCalcs = DefaultDoGzMisCalcs;//correctedSurvey.IcaDoGzMisCalcs;  

            var dDateTime = correctedSurvey.DateTime;
            var sExcludedStns = correctedSurvey.IcaExcludedStns;
            var sIgnoredStns = correctedSurvey.IcaIgnoredStns;


            if (refSurveys != null && refSurveys.Count > 2)
            {
                //int nElement = 0;
                //int nElementCounter = 0;

                //----- loop through each survey record looking for the surveys that
                //      are on the same run and shallower than the current survey depth
                //      flag stations that are disabled and flag the surveys that are
                //      listed in the list of excluded surveys
                foreach (var oSurvey in refSurveys)
                {
                    //if (oSurvey.DateTime == correctedSurvey.CorrectedSurvey.DateTime)
                    //    nElement = nElementCounter;

                    //if (oSurvey.DateTime > correctedSurvey.DateTime)
                    //{
                    //    break;
                    //}

                    var nFlag = 1;
                    //modGeneral.BitSet(ref nFlag, 0, oSurvey.Enabled);
                    if (sExcludedStns != null && sExcludedStns.Contains(oSurvey.DateTime.ToString(SurveyIndicationFormat)))
                    {
                        if (oSurvey.DateTime != correctedSurvey.DateTime || oSurvey.Depth.Equals((correctedSurvey.Depth))) //Bug 320406: [Client] main processor > Ica / Caz > excluded survey shows null and solution shows zero (should be processed)
                        {
                            continue;
                        }
                        //According to Ben, even if selected survey should be included in the array list even it is part of the excluded stations. This logic is repeated
                        //for SandboxPrepare and also in IcarusService
                    }
                    if (sIgnoredStns != null && sIgnoredStns.Contains(oSurvey.DateTime.ToString(SurveyIndicationFormat)))                    
                        modGeneral.BitSet(ref nFlag, 0, false);


                    oIcarus.InputData.add(new Icarus.clsInputData(nFlag, oSurvey.DateTime, oSurvey.Depth, oSurvey.Gx, oSurvey.Gy, oSurvey.Gz));
                    //nElementCounter++;
                }
            }
            return oIcarus;
        }

        private IList<CorrectedSurveyValues> ComputeIcarus(clsIcarus oIcarus, Survey correctedSurvey)
        {
                //----- if there are enough surveys to perform the Icarus calculations...
                //if (oIcarus.InputData.Count > correctedSurvey.IcaCalcStns)
            if (oIcarus.InputData.Count > 1)
            {

                if (correctedSurvey.IcaDoGzMisCalcs)
                {
                    oIcarus.CalculateCtrValues();
                }
                //----- perform the Icarus calculations according to the correctedSurvey.IcaSolution
                switch (correctedSurvey.IcaSolution)
                {

                    case MxSIcarusSolution.TFC:
                        return GetTFCCalcResult(correctedSurvey, oIcarus);
                    case MxSIcarusSolution.Trans:
                        return GetTransCalcResult(correctedSurvey, oIcarus);
                    case MxSIcarusSolution.SFE:
                        return GetSFECalcResult(correctedSurvey, oIcarus);
                    case MxSIcarusSolution.OSS:
                        return GetDIYCalcResult(correctedSurvey, oIcarus);
                    default:
                        return GetRAWCalcResult(correctedSurvey, oIcarus);
                }
            }
            return null;
        }

        private IList<CorrectedSurveyValues> GetTFCCalcResult(Survey correctedSurvey, clsIcarus oIcarus)
        {
            oIcarus.CalculateRawValues();
            oIcarus.CalculateTfcValues();
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < oIcarus.TfcData.Count; i++)
            {
                var values = new CorrectedSurveyValues()
                {
                    Gx = oIcarus.TfcData[i].Gx,
                    Gy = oIcarus.TfcData[i].Gy,
                    Gz = oIcarus.TfcData[i].Gz,                
                    CalculationType = MxSCalculationType.Ica
                };
                GetGTotalAndGoxy(values, oIcarus.InputData[i].DateTime, oIcarus.InputData[i].Depth);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetTransCalcResult(Survey correctedSurvey, clsIcarus oIcarus)
        {
            oIcarus.CalculateRawValues();
            oIcarus.CalculateTxyValues();
            //correctedSurvey.IcaGx = oIcarus.TxyData[index].Gx;
            //correctedSurvey.IcaGy = oIcarus.TxyData[index].Gy;
            //correctedSurvey.IcaGz = oIcarus.TxyData[index].Gz;
            //GetGTotalAndGoxy(correctedSurvey);
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < oIcarus.TxyData.Count; i++)
            {
                var values = new CorrectedSurveyValues()
                {
                    Gx = oIcarus.TxyData[i].Gx,
                    Gy = oIcarus.TxyData[i].Gy,
                    Gz = oIcarus.TxyData[i].Gz,
                    CalculationType = MxSCalculationType.Ica
                };
                GetGTotalAndGoxy(values, oIcarus.InputData[i].DateTime, oIcarus.InputData[i].Depth);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetSFECalcResult(Survey correctedSurvey, clsIcarus oIcarus)
        {
            oIcarus.CalculateRawValues();
            oIcarus.CalculateSfeValues();

            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < oIcarus.SfeData.Count; i++)
            {
                var values = new CorrectedSurveyValues()
                {
                    Gx = oIcarus.SfeData[i].Gx,
                    Gy = oIcarus.SfeData[i].Gy,
                    Gz = oIcarus.SfeData[i].Gz,
                    CalculationType = MxSCalculationType.Ica
                };
                GetGTotalAndGoxy(values, oIcarus.InputData[i].DateTime, oIcarus.InputData[i].Depth);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetDIYCalcResult(Survey correctedSurvey, clsIcarus oIcarus)
        {
            oIcarus.CalculateRawValues();
            oIcarus.CalculateDiyValues();     
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < oIcarus.DiyData.Count; i++)
            {
                var values = new CorrectedSurveyValues()
                {
                    Gx = oIcarus.DiyData[i].Gx,
                    Gy = oIcarus.DiyData[i].Gy,
                    Gz = oIcarus.DiyData[i].Gz,
                    CalculationType = MxSCalculationType.Ica
                };
                GetGTotalAndGoxy(values, oIcarus.InputData[i].DateTime, oIcarus.InputData[i].Depth);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private IList<CorrectedSurveyValues> GetRAWCalcResult(Survey correctedSurvey, clsIcarus oIcarus)
        {
            oIcarus.CalculateRawValues();        
            var valuesSet = new List<CorrectedSurveyValues>();
            for (var i = 0; i < oIcarus.RawData.Count; i++)
            {
                var values = new CorrectedSurveyValues()
                {
                    Gx = oIcarus.RawData[i].Gx,
                    Gy = oIcarus.RawData[i].Gy,
                    Gz = oIcarus.RawData[i].Gz,
                    CalculationType =   MxSCalculationType.Ica
                };

                GetGTotalAndGoxy(values, oIcarus.InputData[i].DateTime,oIcarus.InputData[i].Depth);
                valuesSet.Add(values);
            }
            return valuesSet;
        }

        private void GetGTotalAndGoxy(CorrectedSurveyValues correctedSurveyValues, DateTime dateTime,double depth)
        {
            correctedSurveyValues.GTotal = CommonCalculation.CalcGTotal(correctedSurveyValues.Gx.Value, correctedSurveyValues.Gy.Value, correctedSurveyValues.Gz.Value);
            correctedSurveyValues.Goxy = CommonCalculation.CalcGoxy(correctedSurveyValues.Gx.Value, correctedSurveyValues.Gy.Value);
            correctedSurveyValues.GxyzInclination = CommonCalculation.CalcInc(correctedSurveyValues.Gx.Value, correctedSurveyValues.Gy.Value, correctedSurveyValues.Gz.Value);
            correctedSurveyValues.DateTime = dateTime;
            correctedSurveyValues.Depth = depth;
        }

        private TypeTarget ConvertObject<TypeTarget, TypeSource>(TypeSource inputObject)
        {
            var tSource = typeof(TypeSource);
            var tTarget = typeof(TypeTarget);
            var returnObject = Activator.CreateInstance(tTarget);

            foreach (var pi in tSource.GetFields())
            {
                var value = pi.GetValue(inputObject);
                var name = pi.Name;
                if (tTarget.GetProperty(name) != null)
                {
                    tTarget.GetProperty(name).SetValue(returnObject, Convert.ChangeType(value, pi.FieldType), null);
                }
            }
            return (TypeTarget)returnObject;
        }

        private IList<IcarusCentreData> GetCentreData()
        {
            IList<IcarusCentreData> centreData = null;
            if (_clsIcarusForSandbox != null && _clsIcarusForSandbox.CentreData != null && _clsIcarusForSandbox.CentreData.Count > 0)
            {
                centreData = new List<IcarusCentreData>();
                foreach (Icarus.clsCentreData data in _clsIcarusForSandbox.CentreData)
                {
                    centreData.Add(ConvertObject<IcarusCentreData, Icarus.clsCentreData>(data));
                }
            }
            return centreData;
        }

        private IList<IcarusRawData> GetRawData()
        {
            IList<IcarusRawData> rawDatas = null;
            if (_clsIcarusForSandbox != null && _clsIcarusForSandbox.RawData != null && _clsIcarusForSandbox.RawData.Count > 0)
            {
                rawDatas = new List<IcarusRawData>();
                var index = 0;
                foreach (Icarus.clsRawData data in _clsIcarusForSandbox.RawData)
                {
                    var rawData = ConvertObject<IcarusRawData, Icarus.clsRawData>(data);
                    rawData.DateTime = _clsIcarusForSandbox.InputData[index].DateTime;
                    rawDatas.Add(rawData);
                    index += 1;
                }
            }
            return rawDatas;
        }

        private IcarusRawStdData GetRawStdData()
        {
            return new IcarusRawStdData
            {
                GtmStd = _clsIcarusForSandbox.Raw.GtmStd
            };
        }

        private IcarusRawAveData GetRawAveData()
        {
            return new IcarusRawAveData
            {
                GtmAve = _clsIcarusForSandbox.Raw.GtmAve
            };
        }

        private IList<IcarusTfcData> GetTfcData()
        {
            IList<IcarusTfcData> tfcDatas = null;
            if (_clsIcarusForSandbox != null && _clsIcarusForSandbox.TfcData != null && _clsIcarusForSandbox.TfcData.Count > 0)
            {
                tfcDatas = new List<IcarusTfcData>();
                var index = 0;
                foreach (Icarus.clsTfcData data in _clsIcarusForSandbox.TfcData)
                {
                    var tfcData = ConvertObject<IcarusTfcData, Icarus.clsTfcData>(data);
                    tfcData.DateTime = _clsIcarusForSandbox.InputData[index].DateTime;
                    tfcDatas.Add(tfcData);
                    index += 1;
                }
            }
            return tfcDatas;

        }

        private IcarusTfcStdxData GetTfcStdxData()
        {
            return new IcarusTfcStdxData
            {
                dGxStdx = _clsIcarusForSandbox.Tfc.dGxStdx,
                dGyStdx = _clsIcarusForSandbox.Tfc.dGyStdx,
                dGzStdx = _clsIcarusForSandbox.Tfc.dGzStdx
            };
        }

        private IcarusTfcAvexData GetTfcAvexData()
        {
            return new IcarusTfcAvexData
            {
                dGxAvex = _clsIcarusForSandbox.Tfc.dGxAvex,
                dGyAvex = _clsIcarusForSandbox.Tfc.dGyAvex,
                dGzAvex = _clsIcarusForSandbox.Tfc.dGzAvex
            };
        }

        private IcarusTfcStdData GetTfcStdData()
        {
            return new IcarusTfcStdData
            {
                dGxStd = _clsIcarusForSandbox.Tfc.dGxStd,
                dGyStd = _clsIcarusForSandbox.Tfc.dGyStd,
                dGzStd = _clsIcarusForSandbox.Tfc.dGzStd,
                GtStd = _clsIcarusForSandbox.Tfc.GtStd
            };
        }

        private IcarusTfcAveData GetTfcAveData()
        {
            return new IcarusTfcAveData
            {
                dGxAve = _clsIcarusForSandbox.Tfc.dGxAve,
                dGyAve = _clsIcarusForSandbox.Tfc.dGyAve,
                dGzAve = _clsIcarusForSandbox.Tfc.dGzAve,
                GtAve = _clsIcarusForSandbox.Tfc.GtAve
            };
        }

        private IList<IcarusTxyData> GetTxyData()
        {
            IList<IcarusTxyData> txyDatas = null;
            if (_clsIcarusForSandbox != null && _clsIcarusForSandbox.TxyData != null && _clsIcarusForSandbox.TxyData.Count > 0)
            {
                txyDatas = new List<IcarusTxyData>();
                var index = 0;
                foreach (Icarus.clsTxyData data in _clsIcarusForSandbox.TxyData)
                {
                    var txyData = ConvertObject<IcarusTxyData, Icarus.clsTxyData>(data);
                    txyData.DateTime = _clsIcarusForSandbox.InputData[index].DateTime;
                    txyDatas.Add(txyData);
                    index += 1;
                }
            }
            return txyDatas;

        }

        private IcarusTxyStdxData GetTxyStdxData()
        {
            return new IcarusTxyStdxData
            {
                dGxStdx = _clsIcarusForSandbox.Txy.dGxStdx,
                dGyStdx = _clsIcarusForSandbox.Txy.dGyStdx
            };
        }

        private IcarusTxyAvexData GetTxyAvexData()
        {
            return new IcarusTxyAvexData
            {
                dGxAvex = _clsIcarusForSandbox.Txy.dGxAvex,
                dGyAvex = _clsIcarusForSandbox.Txy.dGyAvex
            };
        }

        private IcarusTxyStdData GetTxyStdData()
        {
            return new IcarusTxyStdData
            {
                dGxStd = _clsIcarusForSandbox.Txy.dGxStd,
                dGyStd = _clsIcarusForSandbox.Txy.dGyStd,
                KStd = _clsIcarusForSandbox.Txy.KStd,
                GtStd = _clsIcarusForSandbox.Txy.GtStd
            };
        }

        private IcarusTxyAveData GetTxyAveData()
        {
            return new IcarusTxyAveData
            {
                dGxAve = _clsIcarusForSandbox.Txy.dGxAve,
                dGyAve = _clsIcarusForSandbox.Txy.dGyAve,
                KAve = _clsIcarusForSandbox.Txy.KAve,
                GtAve = _clsIcarusForSandbox.Txy.GtAve
            };
        }

        private IList<IcarusSfeData> GetSfeData()
        {
            IList<IcarusSfeData> sfeDatas = null;
            if (_clsIcarusForSandbox != null && _clsIcarusForSandbox.SfeData != null && _clsIcarusForSandbox.SfeData.Count > 0)
            {
                sfeDatas = new List<IcarusSfeData>();
                var index = 0;
                foreach (Icarus.clsSfeData data in _clsIcarusForSandbox.SfeData)
                {
                    var sfeData = ConvertObject<IcarusSfeData, Icarus.clsSfeData>(data);
                    sfeData.DateTime = _clsIcarusForSandbox.InputData[index].DateTime;
                    sfeDatas.Add(sfeData);
                    index += 1;
                }
            }
            return sfeDatas;

        }

        private IcarusSfeStdxData GetSfeStdxData()
        {
            return new IcarusSfeStdxData
            {
                dGxStdx = _clsIcarusForSandbox.Sfe.dGxStdx,
                dGyStdx = _clsIcarusForSandbox.Sfe.dGyStdx,
                dGzStdx = _clsIcarusForSandbox.Sfe.dGzStdx,
                sGxStdx = _clsIcarusForSandbox.Sfe.sGxStdx,
                sGyStdx = _clsIcarusForSandbox.Sfe.sGyStdx
            };
        }

        private IcarusSfeAvexData GetSfeAvexData()
        {
            return new IcarusSfeAvexData
            {
                dGxAvex = _clsIcarusForSandbox.Sfe.dGxAvex,
                dGyAvex = _clsIcarusForSandbox.Sfe.dGyAvex,
                dGzAvex = _clsIcarusForSandbox.Sfe.dGzAvex,
                sGxAvex = _clsIcarusForSandbox.Sfe.sGxAvex,
                sGyAvex = _clsIcarusForSandbox.Sfe.sGyAvex
            };
        }

        private IcarusSfeStdData GetSfeStdData()
        {
            return new IcarusSfeStdData
            {
                dGxStd = _clsIcarusForSandbox.Sfe.dGxStd,
                dGyStd = _clsIcarusForSandbox.Sfe.dGyStd,
                dGzStd = _clsIcarusForSandbox.Sfe.dGzStd,
                sGxStd = _clsIcarusForSandbox.Sfe.sGxStd,
                sGyStd = _clsIcarusForSandbox.Sfe.sGyStd,
                GtStd = _clsIcarusForSandbox.Sfe.GtStd
            };
        }

        private Core.Common.Models.Workbench.Icarus.IcarusSfeAveData GetSfeAveData()
        {
            return new Core.Common.Models.Workbench.Icarus.IcarusSfeAveData
            {
                dGxAve = _clsIcarusForSandbox.Sfe.dGxAve,
                dGyAve = _clsIcarusForSandbox.Sfe.dGyAve,
                dGzAve = _clsIcarusForSandbox.Sfe.dGzAve,
                sGxAve = _clsIcarusForSandbox.Sfe.sGxAve,
                sGyAve = _clsIcarusForSandbox.Sfe.sGyAve,
                GtAve = _clsIcarusForSandbox.Sfe.GtAve
            };
        }

        private IList<IcarusDiyData> GetDiyData()
        {
            IList<IcarusDiyData> diyDatas = null;
            if (_clsIcarusForSandbox != null && _clsIcarusForSandbox.DiyData != null && _clsIcarusForSandbox.DiyData.Count > 0)
            {
                diyDatas = new List<IcarusDiyData>();
                var index = 0;
                foreach (Icarus.clsDiyData data in _clsIcarusForSandbox.DiyData)
                {
                    var diyData = ConvertObject<IcarusDiyData, Icarus.clsDiyData>(data);
                    diyData.DateTime = _clsIcarusForSandbox.InputData[index].DateTime;
                    diyDatas.Add(diyData);
                    index += 1;
                }
            }
            return diyDatas;
        }

        private IcarusDiyStdData GetDiyStdData()
        {
            return new IcarusDiyStdData
            {
                GtStd = _clsIcarusForSandbox.Diy.GtStd
            };
        }

        private IcarusDiyAveData GetDiyAveData()
        {
            return new IcarusDiyAveData
            {
                GtAve = _clsIcarusForSandbox.Diy.GtAve
            };
        }
        #endregion
    }
}
