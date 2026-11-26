using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.MathematicalFunctions;

namespace Sperry.MxS.Processor.Services.Helpers
{
    public static class SurveyProcessingHelper
    {
        public static SurveyProcessingEssentials GetSurveyProcessingEssentials(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> selectedSurveys, IMxSProcessingOptions processingOptions)
        {
            var essentials = new SurveyProcessingEssentials();
            essentials.ProcessingOptions = processingOptions;
            essentials.AssociatedWell = correctedSurvey?.Run?.Well;
            essentials.AssociatedSolution = correctedSurvey?.Solution;
            essentials.SelectedSurveys = selectedSurveys;
            if (essentials.AssociatedSolution != null)
            {
                essentials.AssociatedRun = correctedSurvey?.Run;
                if (essentials.AssociatedRun != null)
                {
                    essentials.ReferenceSurveys = essentials.AssociatedRun?.GetCorrectedSurveys();
                }
            }
            return essentials;
        }


        public static SurveyProcessingEssentials GetSurveyProcessingEssentialsforPlanSurvey(PlanSurvey planSurvey, IList<PlanSurvey> selectedSurveys, IMxSProcessingOptions processingOptions)
        {
            var essentials = new SurveyProcessingEssentials();
            essentials.ProcessingOptions = processingOptions;
            essentials.AssociatedWell = planSurvey.GetWell();
            essentials.AssociatedSolution = planSurvey.Solution;
            essentials.SelectedPlanSurveys = selectedSurveys;
            if (essentials.AssociatedSolution != null)
            {
                essentials.AssociatedRun = planSurvey.GetRun();
                if (essentials.AssociatedRun != null)
                {
                    essentials.ReferencePlanSurveys = essentials.AssociatedSolution.PlanSurveys.ToList();
                }
            }
            return essentials;
        }
        public static double GetInclination(CorrectedSurvey correctedSurvey)
        {
            //var inclination = correctedSurvey.Solution.InclinationSolution == InclinationSolutionType.Raw ? correctedSurvey.GxyzInclination : correctedSurvey.SagInclination;
            //return inclination == null ? correctedSurvey.GxyzInclination : inclination.Value;
            return correctedSurvey.GxyzInclination ?? 0;
        }

        public static double GetReferenceInclination(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> referenceSurveys)
        {
            //var referenceSurvey = GetReferenceSurvey(correctedSurvey, referenceSurveys);
            //if (referenceSurvey == null)
            //    return 0;
            //var inclination = correctedSurvey.Solution.InclinationSolution == InclinationSolutionType.Raw ? correctedSurvey.ReferenceInclination : referenceSurvey.SagInclination;
            //return inclination == null ? correctedSurvey.ReferenceInclination : inclination.Value;
            return correctedSurvey.ReferenceInclination ?? 0;
        }

        public static RawSurvey GetReferenceSurvey(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (CheckReferenceSurveysIsEmpty(processingEssentials.ReferenceSurveys))
                return null;
            var relatedReferenceSurvey = processingEssentials.ReferenceSurveys.FirstOrDefault(survey => survey.Depth >= correctedSurvey.Depth);
            if (relatedReferenceSurvey == null)
                return CreateRawSurvey(processingEssentials.ReferenceSurveys.Last(), processingEssentials);
            return FindReferenceSurveyForSameDepth(correctedSurvey, relatedReferenceSurvey, processingEssentials);
        }

        private static RawSurvey FindReferenceSurveyForSameDepth(CorrectedSurvey correctedSurvey, CorrectedSurvey found, SurveyProcessingEssentials processingEssentials)
        {
            var index = processingEssentials.ReferenceSurveys.IndexOf(found);
            while (index + 1 < processingEssentials.ReferenceSurveys.Count)
            {
                if (!correctedSurvey.Depth.CompareDouble(processingEssentials.ReferenceSurveys[index + 1].Depth)) break;
                if (processingEssentials.ReferenceSurveys[index + 1].DateTime >= correctedSurvey.DateTime) break;
                index++;
            }
            if (index > 0) index--;
            return CreateRawSurvey(processingEssentials.ReferenceSurveys[index], processingEssentials);
        }

        private static bool CheckReferenceSurveysIsEmpty(IList<CorrectedSurvey> referenceSurveys)
        {
            return referenceSurveys == null || !referenceSurveys.Any();
        }

        public static RawSurvey CreateRawSurvey(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var rawSurvey = new RawSurvey();
            rawSurvey.DateTime = correctedSurvey.DateTime;
            rawSurvey.Depth = correctedSurvey.Depth;
            rawSurvey.Enabled = correctedSurvey.Enabled;
            rawSurvey.PumpStatus = correctedSurvey.PumpStatus;
            rawSurvey.Gx = correctedSurvey.Gx;
            rawSurvey.Gy = correctedSurvey.Gy;
            rawSurvey.Gz = correctedSurvey.Gz;
            rawSurvey.Bx = correctedSurvey.Bx;
            rawSurvey.By = correctedSurvey.By;
            rawSurvey.Bz = correctedSurvey.Bz;
            rawSurvey.MWDInclination = correctedSurvey.MWDInclination;
            rawSurvey.MWDLongCollar = correctedSurvey.MWDLongCollar;
            rawSurvey.MWDShortCollar = correctedSurvey.MWDShortCollar;
            rawSurvey.SagInclination = correctedSurvey.SagInclination;
            rawSurvey.AzimuthType = correctedSurvey.AzimuthType;
            UpdateGravityForIcarus(correctedSurvey, rawSurvey, processingEssentials);
            return rawSurvey;
        }

        private static void UpdateGravityForIcarus(CorrectedSurvey correctedSurvey, RawSurvey rawSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution != null &&
                WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IcaFlag) &&
                correctedSurvey.IcarusResult != null)
            {
                var found = FindRelatedIcarusResult(correctedSurvey, correctedSurvey.IcarusResult as IList<CorrectedSurveyValues>);
                if (found != null && !(found.Gx + found.Gy + found.Gz).CompareDouble(0))
                {
                    rawSurvey.Gx = found.Gx;
                    rawSurvey.Gy = found.Gy;
                    rawSurvey.Gz = found.Gz;
                }
            }
        }

        public static CorrectedSurveyValues FindRelatedIcarusResult(CorrectedSurvey correctedSurvey, IList<CorrectedSurveyValues> icarusResult)
        {
            if (correctedSurvey == null || icarusResult == null || !icarusResult.Any())
                return null;
            CorrectedSurveyValues relatedIcarusResult = null;
            if (icarusResult.Count(data => data.Depth.CompareDouble(correctedSurvey.Depth)) > 0)
            {
                relatedIcarusResult = icarusResult.FirstOrDefault(data => data.Depth.CompareDouble(correctedSurvey.Depth) && data.DateTime == correctedSurvey.DateTime);
                //only find the depth if no matched datetime
                if (relatedIcarusResult == null)
                {
                    relatedIcarusResult = icarusResult.FirstOrDefault(data => data.Depth.CompareDouble(correctedSurvey.Depth));
                }
            }
            else
            {
                relatedIcarusResult = icarusResult.FirstOrDefault(data => data.Depth.CompareDouble(correctedSurvey.Depth));
            }
            return relatedIcarusResult;
        }

        public static double GetBzForSpecialShortCollar(CorrectedSurvey survey, Solution solution)
        {
            if (survey == null)
                return double.NaN;
            if (solution != null && solution.SolutionType == MxSSolutionType.ShortCollar && !survey.Bz.HasValue)
                return 0;
            return survey.Bz.Value;
        }

        public static void ResetRigTimeOffset(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (ShouldApplyManualTimeOffset(survey, processingEssentials))
            {
                survey.RigTimeOffset = processingEssentials.AssociatedSolution.RigTimeOffset;
                survey.ManualTimeOffsetFlag = true;
            }
            else
            {
                survey.RigTimeOffset = survey.RawSurvey.RigTimeOffset;
                survey.ManualTimeOffsetFlag = false;
            }
        }

        private static bool ShouldApplyManualTimeOffset(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            var result = false;
            if (processingEssentials.AssociatedSolution != null)
            {
                if (processingEssentials.AssociatedSolution.ForceManualTimeOffset)
                {
                    result = true;
                }
                else
                {
                    if (processingEssentials.AssociatedSolution.RigTimeOffset != null)
                    {
                        result = !IsAutoTimeOffsetExists(survey);
                    }
                }
            }
            return result;
        }

        private static bool IsAutoTimeOffsetExists(CorrectedSurvey survey)
        {
            if (survey.RawSurvey != null)
                return survey.RawSurvey.RigTimeOffset != null;
            return false;
        }

        public static string[] GetSelectedSurveyIdentifications(Solution solution, string selectrawSurveyIdsRecord)
        {
            var rawSurveyIds = selectrawSurveyIdsRecord.Split(',');
            return rawSurveyIds;
        }

        public static IEnumerable<RawSurvey> GetSelectedSurveys( Run run, Solution solution, string selectrawSurveyIdsRecord)
        {
            if (string.IsNullOrEmpty(selectrawSurveyIdsRecord))
                return new List<RawSurvey>();
            var rawSurveyIds = GetSelectedSurveyIdentifications(solution, selectrawSurveyIdsRecord);
            return GetRawSurveysForAnalysis(run).Where(rawSurvey => rawSurveyIds.Contains(rawSurvey.DateTime.ToString(MxSConstants.SurveyIndicationFormat)));
        }

        public static IList<RawSurvey> GetRawSurveysForAnalysis(Run run)
        {
            var rawSurveysForAnalysis = run.GetRawSurveysForAnalysis();
            return rawSurveysForAnalysis;
        }

        public static bool CheckResults(IList<CorrectedSurveyValues> values)
        {
            foreach (var value in values)
            {
                if (!CheckResult(value))
                    return false;
            }
            return true;
        }

        public static bool CheckResult(CorrectedSurveyValues value)
        {
            if (value.Gx.IsNaN() || value.Gy.IsNaN() || value.Gz.IsNaN() || value.Bx.IsNaN() || value.By.IsNaN() || value.Bz.IsNaN() ||
                double.IsNaN(value.GTotal) || double.IsNaN(value.GxyzInclination) || double.IsNaN(value.Goxy) || double.IsNaN(value.Boxy) ||
                double.IsNaN(value.BTotal) || double.IsNaN(value.BTotalDip) || double.IsNaN(value.BTotalCalc) || double.IsNaN(value.BTotalBzCalc) || double.IsNaN(value.BTotalDipBzCalc) || double.IsNaN(value.BTotalDipBzMeasured) ||
                double.IsNaN(value.Bv) || double.IsNaN(value.BvBzCalc) || double.IsNaN(value.BvCalc) ||
                double.IsNaN(value.Bh) || double.IsNaN(value.BhCalc) || double.IsNaN(value.BhBzCalc) || double.IsNaN(value.BzCalc) ||
                double.IsNaN(value.Dip) || double.IsNaN(value.DipCalc) || double.IsNaN(value.DipBzCalc) ||
                double.IsNaN(value.Azimuth) || double.IsNaN(value.LongCollarAzimuth) || double.IsNaN(value.ShortCollarAzimuth) ||
                double.IsNaN(value.NSDeparture) || double.IsNaN(value.EWDeparture) || double.IsNaN(value.TVD) ||
                double.IsNaN(value.HighSide) || double.IsNaN(value.Declination) || double.IsNaN(value.Inclination) || double.IsNaN(value.GridConvergence))
                return false;
            return true;
        }

        public static List<CorrectedSurvey> GetFilteredReferenceSurveys(SurveyProcessingEssentials processingEssentials)
        {
            var surveyIdentifications = GetSelectedSurveyIdentifications(processingEssentials.AssociatedSolution, processingEssentials.AssociatedSolution.IcarusExcludedSurveys);
            var filteredRefSurveys = processingEssentials.ReferenceSurveys.Where(refSurvey =>
            {
                if (surveyIdentifications.Contains(refSurvey.DateTime.ToString(MxSConstants.SurveyIndicationFormat))) return false;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.Processed) return true;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.WaitObs) return false;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver10Minutes) return false;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver20Minutes) return false;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver5Minutes) return false;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.BackCorrected) return true;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.Error) return false;
                if (refSurvey.SurveyStatus == MxSSurveyStatus.New)
                    return processingEssentials.SelectedSurveys.Any(selectedSurvey => refSurvey.Depth.CompareDouble(selectedSurvey.Depth));
                return false;

            });
            return filteredRefSurveys.ToList();
        }

        public static void UpdateCazIcaValues(CorrectedSurvey correctedSurvey, IList<CorrectedSurveyValues> valuesSet, SurveyProcessingEssentials processingEssentials, MxSCalculationType type)
        {
            var run = processingEssentials.AssociatedRun;
            var solution = processingEssentials.AssociatedSolution;

            List<CorrectedSurvey> correctedSurveys = run.GetCorrectedSurveysForSolution(solution);
            //  var correctedSurveys = processingEssentials.AssociatedSolution.GetCorrectedSurveys().Where(survey => survey.State != State.Deleted);
            var csCount = type == MxSCalculationType.Ica ? processingEssentials.AssociatedSolution.IcarusStationsCount : processingEssentials.AssociatedSolution.ConsecutiveStation;
            if (valuesSet.Count == csCount)
            {
                double maxDepth = correctedSurveys.Max(c => c.Depth);
                CorrectedSurvey maxCorrectedSurvey = correctedSurveys.FirstOrDefault(c => c.Depth.CompareDouble(maxDepth));
                //correctedSurveys = correctedSurveys.OrderBy(p => p, new SurveyComparer()).ToList();
                UpdateCazIcaValuesForInsideConsecutiveStation(valuesSet, type, correctedSurveys, maxCorrectedSurvey, processingEssentials);
            }
            else
            {
                var addValues = valuesSet.FirstOrDefault(value => value.DateTime == correctedSurvey.DateTime && value.Depth.CompareDouble(correctedSurvey.Depth));
                if (addValues == null)
                    return;
                AddNewValuesToCorrectedSurvey(type, correctedSurvey, addValues, processingEssentials);
            }
        }

        public static void UpdateCazIcaValuesForInsideConsecutiveStation(IList<CorrectedSurveyValues> valuesSet, MxSCalculationType type,
            IEnumerable<CorrectedSurvey> correctedSurveys, CorrectedSurvey currentSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (currentSurvey != null)
            {
                foreach (var survey in correctedSurveys)
                {
                    if (survey.Depth > currentSurvey.Depth || !survey.Solution.Equals(processingEssentials.AssociatedSolution))
                        continue;
                    var existValuesCount = survey.Values.Count(value => value.CalculationType == type && value.State != MxSState.Deleted);
                    if (existValuesCount > 0)
                        continue;
                    var addValues = valuesSet.FirstOrDefault(value => value.DateTime == survey.DateTime && value.Depth.CompareDouble(survey.Depth));
                    if (addValues == null)
                        continue;
                    AddNewValuesToCorrectedSurvey(type, survey, addValues, processingEssentials);
                }
            }
        }

        private static void AddNewValuesToCorrectedSurvey(MxSCalculationType type, CorrectedSurvey survey, CorrectedSurveyValues addValues, SurveyProcessingEssentials processingEssentials)
        {
            if (type == MxSCalculationType.Caz)
            {
                addValues.Azimuth += GetEffectiveTotalCorrection(survey, processingEssentials);
                addValues.Azimuth = addValues.Azimuth.Limit360();
            }
            if (addValues != null)
            {
                addValues.CorrectedSurvey = survey;
                survey.AddCorrectedSurveyValue(addValues);
                if ((type == MxSCalculationType.Caz || type == MxSCalculationType.Ica) &&
                    survey.ErrorMessage != null)
                {
                    RemoveConsecutiveStationErrorMsg(type, survey);
                    UpdateStatusForInsideConsecutiveStation(type, survey);
                }
            }
            SolutionValuesPicker.PickingSolution(survey, processingEssentials);
        }

        private static void UpdateStatusForInsideConsecutiveStation(MxSCalculationType type, CorrectedSurvey currentSurvey)
        {
            if (currentSurvey.ErrorMessage != null)
            {
                if (currentSurvey.ErrorMessage.Trim() == string.Empty && currentSurvey.SurveyStatus == MxSSurveyStatus.Error)
                {
                    currentSurvey.SurveyStatus = MxSSurveyStatus.Processed;
                    currentSurvey.ErrorMessage = string.Empty;
                }
            }
        }

        private static void RemoveConsecutiveStationErrorMsg(MxSCalculationType type, CorrectedSurvey survey)
        {
            var icaMsg = string.Format("Auto process error! ProcessExceptionType:{0} Message:{1}", "Compute", ErrorMessageConstants.ErrorMessageIcaConsecutiveStation);
            var cazMsg = string.Format("Auto process error! ProcessExceptionType:{0} Message:{1}", "Compute", ErrorMessageConstants.ErrorMessageCazConsecutiveStation);
            if (survey.ErrorMessage.Contains(icaMsg) && type == MxSCalculationType.Ica)
                survey.ErrorMessage = survey.ErrorMessage.Replace(icaMsg, string.Empty);
            if (survey.ErrorMessage.Contains(cazMsg) && type == MxSCalculationType.Caz)
                survey.ErrorMessage = survey.ErrorMessage.Replace(cazMsg, string.Empty);

            if (survey.ErrorMessage.Contains(ErrorMessageConstants.ErrorMessageIca + ErrorMessageConstants.ErrorMessageIcaConsecutiveStation) && type == MxSCalculationType.Ica)
                survey.ErrorMessage = survey.ErrorMessage.Replace(ErrorMessageConstants.ErrorMessageIca + ErrorMessageConstants.ErrorMessageIcaConsecutiveStation, string.Empty);
            if (survey.ErrorMessage.Contains(ErrorMessageConstants.ErrorMessageCaz + ErrorMessageConstants.ErrorMessageCazConsecutiveStation) && type == MxSCalculationType.Caz)
                survey.ErrorMessage = survey.ErrorMessage.Replace(ErrorMessageConstants.ErrorMessageCaz + ErrorMessageConstants.ErrorMessageCazConsecutiveStation, string.Empty);
        }

        private static double GetEffectiveTotalCorrection(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag) ||
                WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
                return GetEffectiveIFRTotalCorrection(correctedSurvey, processingEssentials);
            var wp = GetMFMWaypoint(correctedSurvey, processingEssentials);
            if (wp != null)
                return wp.BGGMTotalCorrection;
            return 0;
        }

        //We used to return wp.Declination before. According to Ben, this should be based on the type of Calculation. Workbench seems to do this correctly
        //- Karthik Bug 319540:[Client] IFR2+Caz > survey tab processing not using correct declination (using IFR1 declination instead of IFR2 declination)
        private static double GetEffectiveIFRTotalCorrection(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var service = processingEssentials.AssociatedSolution.Service;
            if (WellPropertyFinder.CheckFlag(service, MxSConstants.IFR2Flag))
            {
                var correctedSurveyValues = FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IIFR);
                var wp = WellPropertyFinder.GetIFRWaypoint(correctedSurvey, processingEssentials, MxSConstants.IFR2Flag);
                if (wp != null && correctedSurveyValues != null)
                    return CommonCalculation.CalculateTotalCorrection(correctedSurveyValues.Declination, wp.GridConvergence, processingEssentials.AssociatedWell.NorthReference);
            }
            else if (WellPropertyFinder.CheckFlag(service, MxSConstants.IFR1Flag))
            {
                var correctedSurveyValues = FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR);
                var wp = WellPropertyFinder.GetIFRWaypoint(correctedSurvey, processingEssentials, MxSConstants.IFR1Flag);
                if (wp != null)
                    return CommonCalculation.CalculateTotalCorrection(correctedSurveyValues.Declination, wp.GridConvergence, processingEssentials.AssociatedWell.NorthReference);

            }
            return 0;
        }

        public static Waypoint GetMFMWaypoint(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedWell.Waypoints == null)
                throw new Exception("waypoints");
            if (correctedSurvey.Depth <= 0)
            {
                throw new Exception("Depth must greater than zero.");
            }
            var waypoint = WellPropertyFinder.GetRelateWaypoint(correctedSurvey, processingEssentials, MxSWaypointType.MFM);
            if (waypoint == null)
            {
                throw new Exception("Survey cannot be processed as usable MFM waypoint was not found. Add MFM waypoint to process the survey.");
            }
            return waypoint;
        }

        public static CorrectedSurveyValues FindCorrectedSurveyValues(CorrectedSurvey survey, MxSCalculationType type, bool createDefault = true)
        {
            if (survey == null || survey.Values == null)
            {
                return null;
            }
            var value = survey.Values.FirstOrDefault(item => item.CalculationType == type && item.State != MxSState.Deleted);
            if (value == null && createDefault)
            {
                value = new CorrectedSurveyValues();
            }
            return value;
        }

        public static bool CompareResult(CorrectedSurvey correctedSurvey, CorrectedSurvey target)
        {
            return correctedSurvey.RigInclination.CompareDouble(target.RigInclination.Limit360()) &&
                   correctedSurvey.GxyzInclination.CompareDouble(target.GxyzInclination) &&
                   correctedSurvey.GxyInclination.CompareDouble(target.GxyInclination) &&
                   correctedSurvey.GzInclination.CompareDouble(target.GzInclination) &&
                   correctedSurvey.GTotal.CompareDouble(target.GTotal) &&
                   correctedSurvey.Goxy.CompareDouble(target.Goxy) &&
                   correctedSurvey.GravityToolFace.CompareDouble(target.GravityToolFace) &&
                   correctedSurvey.BtMeasured.CompareDouble(target.BtMeasured) &&
                   correctedSurvey.BhMeasured.CompareDouble(target.BhMeasured) &&
                   correctedSurvey.DipMeasured.CompareDouble(target.DipMeasured) &&
                   correctedSurvey.BvMeasured.CompareDouble(target.BvMeasured) &&
                   correctedSurvey.RigAzimuthLC.CompareDouble(target.RigAzimuthLC.Limit360()) &&
                   correctedSurvey.RigAzimuthSC.CompareDouble(target.RigAzimuthSC.Limit360()) &&
                   CompareCorrectedValues(correctedSurvey, target) &&
                   CompareSolutionValues(correctedSurvey, target);
        }

        private static bool CompareCorrectedValues(CorrectedSurvey correctedSurvey, CorrectedSurvey target)
        {
            var values = correctedSurvey.Values.Where(correctedValue => correctedValue.State != MxSState.Deleted);
            if (values == null)
                return false;
            foreach (var value in values)
            {
                var targetValue = target.Values.FirstOrDefault(targetCorrectedValue => targetCorrectedValue.State != MxSState.Deleted && targetCorrectedValue.CalculationType == value.CalculationType);
                if (targetValue == null)
                    return false;
                var compareReslut = CompareResult(value, targetValue);
                if (compareReslut == false)
                    return false;
            }
            return true;
        }

        public static bool CompareResult(CorrectedSurveyValues value, CorrectedSurveyValues target)
        {
            switch (value.CalculationType)
            {
                case MxSCalculationType.Raw:
                    break;
                case MxSCalculationType.MFM:
                case MxSCalculationType.IFR:
                case MxSCalculationType.IIFR:
                    return CompareMfmResluts(value, target);
                case MxSCalculationType.Caz:
                    return CompareCazandraResluts(value, target);
                case MxSCalculationType.Ica:
                    return CompareIcarusResluts(value, target);
                default:
                    break;
            }
            return true;
        }

        private static bool CompareMfmResluts(CorrectedSurveyValues value, CorrectedSurveyValues target)
        {
            return value.BTotal.CompareDouble(target.BTotal) &&
                   value.Dip.CompareDouble(target.Dip) &&
                   value.Declination.CompareDouble(target.Declination) &&
                   value.Bv.CompareDouble(target.Bv) &&
                   value.Bh.CompareDouble(target.Bh) &&
                   value.BTotalBzCalc.CompareDouble(target.BTotalBzCalc) &&
                   value.DipBzCalc.CompareDouble(target.DipBzCalc) &&
                   value.BTotalDipBzCalc.CompareDouble(target.BTotalDipBzCalc) &&
                   value.BTotalDipBzMeasured.CompareDouble(target.BTotalDipBzMeasured) &&
                   value.BvBzCalc.CompareDouble(target.BvBzCalc) &&
                   value.BhBzCalc.CompareDouble(target.BhBzCalc) &&
                   value.BzCalc.CompareDouble(target.BzCalc) &&
                   value.LongCollarAzimuth.CompareDouble(target.LongCollarAzimuth) &&
                   value.ShortCollarAzimuth.CompareDouble(target.ShortCollarAzimuth) &&
                   value.TVD.CompareDouble(target.TVD) &&
                   value.NSDeparture.CompareDouble(target.NSDeparture) &&
                   value.EWDeparture.CompareDouble(target.EWDeparture) &&
                   value.Gx.CompareDouble(target.Gx) &&
                   value.Gy.CompareDouble(target.Gy) &&
                   value.Gz.CompareDouble(target.Gz) &&
                   value.GxyzInclination.CompareDouble(target.GxyzInclination) &&
                   value.GTotal.CompareDouble(target.GTotal) &&
                   value.Goxy.CompareDouble(target.Goxy) &&
                   value.EWDeparture.CompareDouble(target.EWDeparture) &&
                   value.EWDeparture.CompareDouble(target.EWDeparture);
        }

        private static bool CompareIcarusResluts(CorrectedSurveyValues value, CorrectedSurveyValues target)
        {
            return value.Gx.CompareDouble(target.Gx) &&
                   value.Gy.CompareDouble(target.Gy) &&
                   value.Gz.CompareDouble(target.Gz) &&
                   value.GxyzInclination.CompareDouble(target.GxyzInclination) &&
                   value.GTotal.CompareDouble(target.GTotal) &&
                   value.Goxy.CompareDouble(target.Goxy);
        }

        private static bool CompareCazandraResluts(CorrectedSurveyValues value, CorrectedSurveyValues target)
        {
            return value.Gx.CompareDouble(target.Gx) &&
                   value.Gy.CompareDouble(target.Gy) &&
                   value.Gz.CompareDouble(target.Gz) &&
                   value.Inclination.CompareDouble(target.Inclination) &&
                   value.Azimuth.CompareDouble(target.Azimuth) &&
                   value.BTotal.CompareDouble(target.BTotal) &&
                   value.Dip.CompareDouble(target.Dip) &&
                   value.BTotalDip.CompareDouble(target.BTotalDip) &&
                   value.Bv.CompareDouble(target.Bv) &&
                   value.Bh.CompareDouble(target.Bh) &&
                   value.Bx.CompareDouble(target.Bx) &&
                   value.By.CompareDouble(target.By) &&
                   value.Bz.CompareDouble(target.Bz) &&
                   value.Boxy.CompareDouble(target.Boxy) &&
                   value.NSDeparture.CompareDouble(target.NSDeparture) &&
                   value.EWDeparture.CompareDouble(target.EWDeparture) &&
                   value.TVD.CompareDouble(target.TVD);
        }

        private static bool CompareSolutionValues(CorrectedSurvey correctedSurvey, CorrectedSurvey target)
        {
            return correctedSurvey.SolAzm.CompareDouble(target.SolAzm) &&
                   correctedSurvey.SolAzmLc.CompareDouble(target.SolAzmLc) &&
                   correctedSurvey.SolAzmSc.CompareDouble(target.SolAzmSc) &&
                   correctedSurvey.SolBt.CompareDouble(target.SolBt) &&
                   correctedSurvey.SolBtDip.CompareDouble(target.SolBtDip) &&
                   correctedSurvey.SolBz.CompareDouble(target.SolBz) &&
                   correctedSurvey.SolDec.CompareDouble(target.SolDec) &&
                   correctedSurvey.SolDip.CompareDouble(target.SolDip) &&
                   correctedSurvey.SolGridConv.CompareDouble(target.SolGridConv) &&
                   correctedSurvey.SolGt.CompareDouble(target.SolGt) &&
                   correctedSurvey.SolInc.CompareDouble(target.SolInc);
        }


        public static CorrectedSurveyValues BuildDefaultCorrectedSurveyValue(CorrectedSurvey survey, MxSCalculationType type = MxSCalculationType.MFM)
        {
            if (survey == null)
                return null;
            return new CorrectedSurveyValues
            {
                CalculationType = type,
                CorrectedSurvey = survey,
                DateTime = survey.DateTime,
                Depth = survey.Depth,
            };
        }
    }
}
