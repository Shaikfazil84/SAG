using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Services.Processing;
using Sperry.MxS.Processor.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Extensions;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class CazProcessor
    {
        private CazandraProcessingService _cazandraService = new CazandraProcessingService();

        public void BuildEmptyCazandraResult(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (correctedSurvey.Values.FirstOrDefault(item => item.CalculationType == MxSCalculationType.Caz && item.State != MxSState.Deleted) == null)
                correctedSurvey.AddCorrectedSurveyValue(SurveyProcessingHelper.BuildDefaultCorrectedSurveyValue(correctedSurvey, MxSCalculationType.Caz));
            if (processingEssentials.AssociatedSolution != null && WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
            {
                correctedSurvey.ErrorMessage += "Can not process corrected survey for Cazandra with no MSA." + Environment.NewLine;
                correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
            }  
        }

        public CorrectedSurveyValues ComputeCaz(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                var CazRefCorrectedSurvey = SurveyProcessingHelper.GetFilteredReferenceSurveys(processingEssentials);
                if (SurveyProcessingHelper.GetSelectedSurveys(processingEssentials.AssociatedRun, processingEssentials.AssociatedSolution, processingEssentials.AssociatedSolution.CazandraExcludedSurveys)
                   .Count(raw => raw.DateTime == correctedSurvey.RawSurvey.DateTime) > 0)
                {
                    //Bug 320406: [Client] main processor > Ica / Caz > excluded survey shows null and solution shows zero (should be processed)
                    //According to Ben, even if selected survey should be included in the array list even it is part of the excluded stations. This logic is repeated
                    //for SandboxPrepare and also in IcarusService
                    CazRefCorrectedSurvey.Add(correctedSurvey);
                }

                //Replaced OrderBy(item => item.Depth).ThenBy(item => item.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
                CazRefCorrectedSurvey = CazRefCorrectedSurvey.OrderBy(item => item, new SurveyComparer()).ToList();
                if (CazRefCorrectedSurvey.Count < processingEssentials.AssociatedSolution.ConsecutiveStation)
                {
                    if (SurveyProcessingHelper.GetSelectedSurveys(processingEssentials.AssociatedRun, processingEssentials.AssociatedSolution, processingEssentials.AssociatedSolution.CazandraExcludedSurveys)
                        .Count(raw => raw.DateTime == correctedSurvey.RawSurvey.DateTime) > 0)
                        return null;
                    if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
                        throw new Exception(ErrorMessageConstants.ErrorMessageCazConsecutiveStation);
                    return null;
                }
                if (!CazRefCorrectedSurvey.Any(survey => survey.DateTime == correctedSurvey.DateTime))
                    return null;

                var refCalcSurveys = ProcessingParameterBuilder.BuildCazandraReferenceParameter(correctedSurvey, CazRefCorrectedSurvey, processingEssentials);
                var correctedCalcSurvey = ProcessingParameterBuilder.BuildCazandraParameter(correctedSurvey, processingEssentials);
                var allCazCorrectedSurveyValues = _cazandraService.Calculate(refCalcSurveys, correctedCalcSurvey);

                if (allCazCorrectedSurveyValues != null)
                {
                    if (!SurveyProcessingHelper.CheckResults(allCazCorrectedSurveyValues))
                        if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
                            throw new Exception(ErrorMessageConstants.ErrorMessageCazBadInput);
                        else
                            return null;
                    SurveyProcessingHelper.UpdateCazIcaValues(correctedSurvey, allCazCorrectedSurveyValues, processingEssentials, MxSCalculationType.Caz);
                    return allCazCorrectedSurveyValues.FirstOrDefault(value => value.DateTime == correctedSurvey.DateTime);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ErrorMessageConstants.ErrorMessageCaz, ex);
            }
        }

        public WorkBenchCalculationResult WorkBenchCalculate(IList<CorrectedSurvey> refSurveys, CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var cazandraSandboxService = new CazandraProcessingService();
            var refCalcSurveys = ProcessingParameterBuilder.BuildCazandraReferenceParameter(correctedSurvey, refSurveys.ToList(), processingEssentials);
            try
            {
                //We have not changed the central processing as its too risky for 4.2.11 release
                foreach (var refSurvey in refSurveys)
                {
                    var referenceCalcSurvey = refCalcSurveys.FirstOrDefault(data => data.Depth.CompareDouble(refSurvey.Depth) && data.DateTime == refSurvey.DateTime);

                    if (referenceCalcSurvey != null)
                    {
                        if (referenceCalcSurvey.IIFRDec == 0.0)
                            referenceCalcSurvey.IIFRDec = refSurvey.NomDeclination.Value;
                        if (referenceCalcSurvey.IIFRDip == 0.0)
                            referenceCalcSurvey.IIFRDip = refSurvey.NomDip.Value;
                        if (referenceCalcSurvey.IIFRBt == 0.0)
                            referenceCalcSurvey.IIFRBt = refSurvey.NomBt.Value;

                        if (referenceCalcSurvey.IFRDec == 0.0)
                            referenceCalcSurvey.IFRDec = refSurvey.NomDeclination.Value;
                        if (referenceCalcSurvey.IFRDip == 0.0)
                            referenceCalcSurvey.IFRDip = refSurvey.NomDip.Value;
                        if (referenceCalcSurvey.IFRBt == 0.0)
                            referenceCalcSurvey.IFRBt = refSurvey.NomBt.Value;

                        if (referenceCalcSurvey.MFMDec == 0.0)
                            referenceCalcSurvey.MFMDec = refSurvey.NomDeclination.Value;
                        if (referenceCalcSurvey.MFMDip == 0.0)
                            referenceCalcSurvey.MFMDip = refSurvey.NomDip.Value;
                        if (referenceCalcSurvey.MFMBt == 0.0)
                            referenceCalcSurvey.MFMBt = refSurvey.NomBt.Value;
                    }

                }
            }
            catch { }

            var correctedCalcSurvey = ProcessingParameterBuilder.BuildCazandraParameter(correctedSurvey, processingEssentials);
            correctedCalcSurvey.UseIcarusGz = processingEssentials.AssociatedSolution.UseIcarusGz;
            var sandboxCalculationResult = cazandraSandboxService.SandboxCalculate(refCalcSurveys, correctedCalcSurvey);
            sandboxCalculationResult = HandleCazandraNullableFields(sandboxCalculationResult, correctedCalcSurvey);
            sandboxCalculationResult.IcarusSolution = processingEssentials.AssociatedSolution.IcarusSolution;
            WorkbenchAzimuthHelper.UpdateAzimuthInto360Limitation(sandboxCalculationResult);
            return sandboxCalculationResult;
        }

        private WorkBenchCalculationResult HandleCazandraNullableFields(WorkBenchCalculationResult sandboxCalculationResult, Survey correctedCalcSurvey)
        {
            var result = sandboxCalculationResult;
            LoadRawData(result, correctedCalcSurvey);
            LoadSfeData(result, correctedCalcSurvey);
            LoadTfcData(result, correctedCalcSurvey);
            LoadTxyData(result, correctedCalcSurvey);
            LoadDiyData(result, correctedCalcSurvey);
            return result;
        }

        private void LoadDiyData(WorkBenchCalculationResult result, Survey correctedCalcSurvey)
        {
            if (result.CazandraDiyData != null)
            {
                foreach (var diyData in result.CazandraDiyData)
                {
                    diyData.dBx = null;
                    diyData.dBy = null;
                    diyData.dBz = null;
                    diyData.Sx = null;
                    diyData.Sy = null;
                    diyData.BzMisAng = null;
                    diyData.BzMisDir = null;
                    if (correctedCalcSurvey.CazIFRData)
                    {
                        if (modGeneral.BitGet(diyData.Flag, 4))
                        {
                            diyData.Sxy = null;
                        }
                        if (modGeneral.BitGet(diyData.Flag, 5))
                        {
                            diyData.BGm = null;
                        }
                        if (modGeneral.BitGet(diyData.Flag, 6))
                        {
                            diyData.BGmMav = null;
                        }
                    }
                    else
                    {
                        diyData.Sxy = double.NaN;
                        diyData.SxyMav = double.NaN;
                        diyData.BGm = double.NaN;
                        diyData.BGmMav = double.NaN;
                    }
                }
            }
        }

        private void LoadTxyData(WorkBenchCalculationResult result, Survey correctedCalcSurvey)
        {
            foreach (var txyData in result.CazandraTxyData)
            {
                if (txyData.dBx == 0 && txyData.dBxAcc == 0)
                {
                    txyData.dBxMax = null;
                    txyData.dBxMin = null;
                }
                if (txyData.dBy == 0 && txyData.dByAcc == 0)
                {
                    txyData.dByMax = null;
                    txyData.dByMin = null;
                }
                if (txyData.dBx + txyData.dBy == 0)
                {
                    txyData.dBx = null;
                    txyData.dBy = null;
                    txyData.K = null;
                    txyData.dBxAcc = null;
                    txyData.dByAcc = null;
                    txyData.KAcc = null;
                }
                if (correctedCalcSurvey.CazIFRData)
                {
                    if (modGeneral.BitGet(txyData.Flag, 4))
                    {
                        txyData.Sxy = null;
                    }
                    if (modGeneral.BitGet(txyData.Flag, 6))
                    {
                        txyData.BGmMav = null;
                    }
                }
                else
                {
                    txyData.Sxy = double.NaN;
                    txyData.SxyMav = double.NaN;
                    txyData.BGmMav = double.NaN;
                }
            }
        }

        private void LoadTfcData(WorkBenchCalculationResult result, Survey correctedCalcSurvey)
        {
            foreach (var tfcData in result.CazandraTfcData)
            {
                if (tfcData.dBx == 0 && tfcData.dBxAcc == 0)
                {
                    tfcData.dBxMax = null;
                    tfcData.dBxMin = null;
                }
                if (tfcData.dBy == 0 && tfcData.dByAcc == 0)
                {
                    tfcData.dByMax = null;
                    tfcData.dByMin = null;
                }
                if (tfcData.dBx + tfcData.dBy + tfcData.dBz == 0)
                {
                    tfcData.dBx = null;
                    tfcData.dBy = null;
                    tfcData.dBz = null;
                    tfcData.dBxAcc = null;
                    tfcData.dByAcc = null;
                    tfcData.dBzAcc = null;
                }
                if (correctedCalcSurvey.CazIFRData)
                {
                    if (modGeneral.BitGet(tfcData.Flag, 4))
                    {
                        tfcData.Sxy = null;
                    }
                    if (modGeneral.BitGet(tfcData.Flag, 5))
                    {
                        tfcData.BGm = null;
                    }
                    if (modGeneral.BitGet(tfcData.Flag, 6))
                    {
                        tfcData.BGmMav = null;
                    }
                }
                else
                {
                    tfcData.Sxy = double.NaN;
                    tfcData.SxyMav = double.NaN;
                    tfcData.BGm = double.NaN;
                    tfcData.BGmMav = double.NaN;
                }
            }
        }

        private void LoadSfeData(WorkBenchCalculationResult result, Survey correctedCalcSurvey)
        {
            foreach (var sfeData in result.CazandraSfeData)
            {
                if (sfeData.dBx == 0 && sfeData.dBxAcc == 0)
                {
                    sfeData.dBxMax = null;
                    sfeData.dBxMin = null;
                }
                if (sfeData.dBy == 0 && sfeData.dByAcc == 0)
                {
                    sfeData.dByMax = null;
                    sfeData.dByMin = null;
                }
                if (sfeData.Sx == 0 && sfeData.SxAcc == 0)
                {
                    sfeData.SxMax = null;
                    sfeData.SxMin = null;
                }
                if (sfeData.Sy == 0 && sfeData.SyAcc == 0)
                {
                    sfeData.SyMax = null;
                    sfeData.SyMin = null;
                }
                if (sfeData.dBx + sfeData.dBy + sfeData.dBz == 0)
                {
                    sfeData.dBx = null;
                    sfeData.dBy = null;
                    sfeData.dBz = null;
                    sfeData.Sx = null;
                    sfeData.Sy = null;
                    sfeData.dBxAcc = null;
                    sfeData.dByAcc = null;
                    sfeData.dBzAcc = null;
                    sfeData.SxAcc = null;
                    sfeData.SyAcc = null;
                }
                if (modGeneral.BitGet(sfeData.Flag, 5))
                {
                    sfeData.BGm = null;
                }
                if (modGeneral.BitGet(sfeData.Flag, 6))
                {
                    sfeData.BGmMav = null;
                }
            }
        }

        private void LoadRawData(WorkBenchCalculationResult result, Survey correctedCalcSurvey)
        {
            foreach (var rawData in result.CazandraRawData)
            {
                if (rawData.HsSpread.Value == 0)
                {
                    rawData.HsSpread = null;
                }
                if (correctedCalcSurvey.CazIFRData)
                {
                    if (modGeneral.BitGet(rawData.Flag, 4))
                    {
                        rawData.Sxy = null;
                    }
                    if (modGeneral.BitGet(rawData.Flag, 6))
                    {
                        rawData.BGmMav = null;
                    }
                }
                else
                {
                    rawData.Sxy = double.NaN;
                    rawData.SxyMav = double.NaN;
                    rawData.BGmMav = double.NaN;
                }
            }
        }
    }
}
