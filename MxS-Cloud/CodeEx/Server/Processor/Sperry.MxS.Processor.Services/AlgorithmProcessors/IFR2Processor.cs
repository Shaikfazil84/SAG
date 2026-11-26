using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Services.Processing;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class IFR2Processor
    {
        private MFMProcessingService _MFMProcessingService = new MFMProcessingService();
        public CorrectedSurveyValues ComputeIFR2(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var surveyValue = new CorrectedSurveyValues();
            surveyValue.CalculationType = MxSCalculationType.IIFR;
            try
            {
                Waypoint waypoint;
                if (!WellPropertyFinder.TryGetIFRWaypoint(correctedSurvey, processingEssentials, out waypoint, MxSConstants.IFR2Flag))
                    return null;
                var observatory = GetObservatoryReading(correctedSurvey, processingEssentials);
                if (observatory == null) 
                    return null;
                AssignObservatoryValues(correctedSurvey, observatory);
                var parameter = ProcessingParameterBuilder.BuildIFR2Parameter(correctedSurvey, processingEssentials, waypoint, observatory);
                surveyValue = _MFMProcessingService.Calculate(parameter);
                surveyValue.CalculationType = MxSCalculationType.IIFR;
                surveyValue.CorrectedSurvey = correctedSurvey;
                correctedSurvey.AddCorrectedSurveyValue(surveyValue);
            }
            catch (Exception ex)
            {
                throw new Exception("Compute IFR2 error: ", ex);
            }
            return surveyValue;
        }

        private void AssignObservatoryValues(CorrectedSurvey correctedSurvey, ObservatoryReading observatory)
        {
            correctedSurvey.ObservatoryBTRaw = observatory.BTotal;
            correctedSurvey.ObservatoryDecRaw = observatory.Declination;
            correctedSurvey.ObservatoryDipRaw = observatory.Dip;
            correctedSurvey.ObservatoryDateTimeRaw = observatory.DateTime;
        }

        private ObservatoryReading GetObservatoryReading(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution.ObservatoryStation == null)
            {
                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
                    throw new Exception("Can not find observatory station within solution.");
                return null;
            }


            if (!correctedSurvey.IsAtomicTimeCalculationPossible())
            {
                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
                {
                    throw new Exception("Survey time offset is null.");
                }
                return null;
            }

            var atomicRigTime = correctedSurvey.GetAtomicRigTime();
            if (atomicRigTime.HasValue)
            {
                atomicRigTime = atomicRigTime.Value.ToLocalTime();
            }

            var localTime = atomicRigTime.Value.ToUniversalTime();
            var utcTime = new DateTime(localTime.Year, localTime.Month, localTime.Day, localTime.Hour, localTime.Minute, localTime.Second, DateTimeKind.Utc);
            if (utcTime == DateTime.MinValue || utcTime == DateTime.MaxValue)
                throw new Exception("Invalid survey datetime.");
            //just read from memory
            var observatorys = GetObservatoryData(correctedSurvey, utcTime, processingEssentials);
            if (!observatorys.Any())
            {
                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
                    //throw new Exception("Can not find observatory data.");
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.WaitObs;
                return null;
            }
            return GetClosestObservatory(utcTime, observatorys);
        }

        private ObservatoryReading GetClosestObservatory(DateTime datetime, IList<ObservatoryReading> observatorys)
        {
            //old logic is to find min observatory
            return observatorys.OrderBy(item => Math.Abs((item.DateTime - datetime).TotalSeconds)).FirstOrDefault();
            //var min = (from o in observatorys select Math.Abs((o.DateTime - datetime).TotalSeconds)).Min();
            //return observatorys.FirstOrDefault(o => Math.Abs((o.DateTime - datetime).TotalSeconds) == min);
        }

        private IList<ObservatoryReading> GetObservatoryData(CorrectedSurvey survey, DateTime time, SurveyProcessingEssentials processingEssentials)
        {
            if (survey != null && processingEssentials.AssociatedWell.Observatories != null)
            {
                if (processingEssentials.AssociatedWell.Observatories.ContainsKey(processingEssentials.AssociatedSolution.ObservatoryStation.Id))
                {
                    var min = time.AddSeconds(-ObservatoryConstant.ObservatoryReadingRange);
                    var max = time.AddSeconds(ObservatoryConstant.ObservatoryReadingRange);
                    return processingEssentials.AssociatedWell.Observatories[processingEssentials.AssociatedSolution.ObservatoryStation.Id].Where(item => item.DateTime >= min
                        && item.DateTime <= max).ToList();
                }
            }
            return new List<ObservatoryReading>();
        }
    }
}
