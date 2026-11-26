using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Raw;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Services.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class RawProcessor
    {
        private RawProcessingService _rawProcessingService = new RawProcessingService();
        private MFMProcessingService _MFMProcessingService = new MFMProcessingService();

        public void ComputeRaw(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                ComputeRawInclination(ref correctedSurvey);
                ComputeReferenceInclination(ref correctedSurvey, processingEssentials);
                ComputeRawMagnetics(correctedSurvey, processingEssentials.AssociatedSolution);
                ComputeRawMFM(correctedSurvey, processingEssentials);
            }
            catch (Exception ex)
            {
                correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                correctedSurvey.ErrorMessage += "Compute raw error: " + ex.Message + Environment.NewLine;
            }
        }

        private void ComputeRawInclination(ref CorrectedSurvey correctedSurvey)
        {
            var inclination = _rawProcessingService.CalculateInclination(correctedSurvey.Gx.Value, correctedSurvey.Gy.Value, correctedSurvey.Gz.Value);
            AssignInclinationValues(correctedSurvey, inclination);
        }

        private void ComputeReferenceInclination(ref CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var referenceSurvey = SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials);
            if (referenceSurvey != null && referenceSurvey.Gx.HasValue && referenceSurvey.Gy.HasValue && referenceSurvey.Gz.HasValue)
            {
                var inclination = _rawProcessingService.CalculateInclination(referenceSurvey.Gx.Value, referenceSurvey.Gy.Value,
                    referenceSurvey.Gz.Value);
                correctedSurvey.ReferenceInclination = inclination.GxyzInclination;
            }
            else
            {
                correctedSurvey.ReferenceInclination = 0;
            }
        }

        private void ComputeRawMagnetics(CorrectedSurvey correctedSurvey, Solution solution)
        {
            var magnetics = _rawProcessingService.CalculateMagnetics(
                correctedSurvey.Gx.Value,
                correctedSurvey.Gy.Value,
                correctedSurvey.Gz.Value,
                correctedSurvey.Bx.Value,
                correctedSurvey.By.Value,
                SurveyProcessingHelper.GetBzForSpecialShortCollar(correctedSurvey, solution));

            AssignMagneticsValues(correctedSurvey, magnetics);
        }

        private void ComputeRawMFM(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var parameter = ProcessingParameterBuilder.BuildRawMFMParameter(correctedSurvey, processingEssentials);

            //Use raw Gx, Gy, Gz for Rig LC and Rig SC for calculations
            parameter.Survey.Gx = correctedSurvey.Gx.Value;
            parameter.Survey.Gy = correctedSurvey.Gy.Value;
            parameter.Survey.Gz = correctedSurvey.Gz.Value;
            var result = _MFMProcessingService.Calculate(parameter);
            correctedSurvey.RigAzimuthLC = result.LongCollarAzimuth;
            correctedSurvey.RigAzimuthSC = result.ShortCollarAzimuth;
        }

        private static void AssignMagneticsValues(CorrectedSurvey correctedSurvey, MagneticsValues magnetics)
        {
            correctedSurvey.BtMeasured = magnetics.BTotalMeasured;
            correctedSurvey.BhMeasured = magnetics.BhMeasured;
            correctedSurvey.DipMeasured = magnetics.DipMeasured;
            correctedSurvey.BvMeasured = magnetics.BvMeasured;
        }

        private void AssignInclinationValues(CorrectedSurvey correctedSurvey, InclinationValues inclination)
        {
            if (!double.IsNaN(inclination.GxyzInclination) && !double.IsInfinity(inclination.GxyzInclination))
                correctedSurvey.RigInclination = inclination.GxyzInclination;
            if (!double.IsNaN(inclination.GxyzInclination) && !double.IsInfinity(inclination.GxyzInclination))
                correctedSurvey.GxyzInclination = inclination.GxyzInclination;
            if (!double.IsNaN(inclination.GxyInclination) && !double.IsInfinity(inclination.GxyInclination))
                correctedSurvey.GxyInclination = inclination.GxyInclination;
            if (!double.IsNaN(inclination.GzInclination) && !double.IsInfinity(inclination.GzInclination))
                correctedSurvey.GzInclination = inclination.GzInclination;
            if (!double.IsNaN(inclination.GTotal) && !double.IsInfinity(inclination.GTotal))
                correctedSurvey.GTotal = inclination.GTotal;
            if (!double.IsNaN(inclination.Goxy) && !double.IsInfinity(inclination.Goxy))
                correctedSurvey.Goxy = inclination.Goxy;
            if (!double.IsNaN(inclination.GravityToolFace) && !double.IsInfinity(inclination.GravityToolFace))
                correctedSurvey.GravityToolFace = inclination.GravityToolFace;
        }

    }
}
