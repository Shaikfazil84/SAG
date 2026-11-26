using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.DynamicQC;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Services.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class DynamicQCProcessor
    {
        private DynamicQCProcessingService _dynamicQCService = new DynamicQCProcessingService();
        public void CalculateQCLimits(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                //TODO: Suhail - Removed TypeConverter
                //var qcInputParameters = TypeConverter.DynamicMap<DynamicQCInputParameters>(processingEssentials.AssociatedSolution);
                var qcInputParameters = processingEssentials.AssociatedSolution.MapSolutionToDQCInputParameters();
                qcInputParameters.NorthReference = (MxSNorthReference)processingEssentials.AssociatedWell.NorthReference;
                DynamicQCSurveyInput survey = correctedSurvey.MapCorrectedSurveyToDQCSurveyInput();

                DynamicQCOutput output = _dynamicQCService.CalculateDynamicQCLimits(survey, qcInputParameters);
                if (output != null)
                {
                    UpdateDynamicQCLimits(ref correctedSurvey, output);
                    UpdateSolutionLimits(ref correctedSurvey, processingEssentials);
                    return;
                }
                else if (processingEssentials.AssociatedSolution.QCType == MxSQCType.Static ||
                            processingEssentials.AssociatedSolution.QCType == MxSQCType.Static_Dynamic)
                {
                    UpdateSolutionLimits(ref correctedSurvey, processingEssentials);
                    return;
                }
            }
            catch (Exception)
            {
                //Log
            }
            ResetDynamicQCValues(ref correctedSurvey);
        }

        private void UpdateDynamicQCLimits(ref CorrectedSurvey correctedSurvey, DynamicQCOutput output)
        {
            correctedSurvey.BtDipRssDynamicLimit = output.BtDipRssDynamicLimit;
            correctedSurvey.BtRssDynamicLimit = output.BtRssDynamicLimit;
            correctedSurvey.DipRssDynamicLimit = output.DipRssDynamicLimit;
            correctedSurvey.AzRssDynamicLimit = output.AzRssDynamicLimit;
        }

        private void ResetDynamicQCValues(ref CorrectedSurvey correctedSurvey)
        {
            if (correctedSurvey == null) 
                return;

            correctedSurvey.BtDipLimit = null;
            correctedSurvey.BtDipRssDynamicLimit = null;
            correctedSurvey.BtLimit = null;
            correctedSurvey.BtRssDynamicLimit = null;
            correctedSurvey.DipLimit = null;
            correctedSurvey.DipRssDynamicLimit = null;
            correctedSurvey.AzRssDynamicLimit = null;
        }

        private void UpdateSolutionLimits(ref CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (correctedSurvey == null) return;
            if (processingEssentials.AssociatedSolution.QCType == MxSQCType.Static_Dynamic)
            {
                UpdateQCLimitsWithStaticDynamicValues(ref correctedSurvey, processingEssentials);
            }
            else if (processingEssentials.AssociatedSolution.QCType == MxSQCType.Static)
            {
                UpdateQCLimitsWithStaticValues(ref correctedSurvey, processingEssentials);
            }
            else
            {
                UpdateQCLimitsWithDynamicValues(ref correctedSurvey);
            }
        }

        private void UpdateQCLimitsWithDynamicValues(ref CorrectedSurvey correctedSurvey)
        {
            if (correctedSurvey.BtDipRssDynamicLimit.HasValue)
            {
                correctedSurvey.BtDipLimit = correctedSurvey.BtDipRssDynamicLimit.Value;
            }
            else
            {
                correctedSurvey.BtDipLimit = null;
            }
            if (correctedSurvey.BtRssDynamicLimit.HasValue)
            {
                correctedSurvey.BtLimit = correctedSurvey.BtRssDynamicLimit.Value;
            }
            else
            {
                correctedSurvey.BtLimit = null;
            }
            if (correctedSurvey.DipRssDynamicLimit.HasValue)
            {
                correctedSurvey.DipLimit = correctedSurvey.DipRssDynamicLimit.Value;
            }
            else
            {
                correctedSurvey.DipLimit = null;
            }
        }

        private void UpdateQCLimitsWithStaticValues(ref CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            correctedSurvey.BtDipLimit = processingEssentials.AssociatedWell.BtDipQcLimit;
            correctedSurvey.BtLimit = processingEssentials.AssociatedWell.BtQcLimit;
            correctedSurvey.DipLimit = processingEssentials.AssociatedWell.DipQcLimit;
        }

        private void UpdateQCLimitsWithStaticDynamicValues(ref CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (correctedSurvey.BtDipRssDynamicLimit.HasValue)
            {
                correctedSurvey.BtDipLimit = Math.Min(correctedSurvey.BtDipRssDynamicLimit.Value, processingEssentials.AssociatedWell.BtDipQcLimit);
            }
            else
            {
                correctedSurvey.BtDipLimit = processingEssentials.AssociatedWell.BtDipQcLimit;
            }

            if (correctedSurvey.BtRssDynamicLimit.HasValue)
            {
                correctedSurvey.BtLimit = Math.Min(correctedSurvey.BtRssDynamicLimit.Value, processingEssentials.AssociatedWell.BtQcLimit);
            }
            else
            {
                correctedSurvey.BtLimit = processingEssentials.AssociatedWell.BtQcLimit;
            }

            if (correctedSurvey.DipRssDynamicLimit.HasValue)
            {
                correctedSurvey.DipLimit = Math.Min(correctedSurvey.DipRssDynamicLimit.Value, processingEssentials.AssociatedWell.DipQcLimit);
            }
            else
            {
                correctedSurvey.DipLimit = processingEssentials.AssociatedWell.DipQcLimit;
            }
        }

    }
}
