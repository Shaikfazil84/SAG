using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.DynamicQC;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Settings
{
    public class AziErrorSettings : WorkBenchSettingsBase
    {
        public bool IsTotalDeclinationOption { get; set; } = false;

        public bool IsInitialProcess { get; set; } = true;
        private void UpdateErrorParamaters(DynamicQCParameters aziErrorParameters, Solution InputSolution, Well well = null,bool isTotalDeclinationOption = false)
        {
            InputSolution.AziErrorSelectedAziType = aziErrorParameters.AziType;

            if (aziErrorParameters.DBzMod.HasValue)
                InputSolution.AziErrordBz = aziErrorParameters.DBzMod.Value;
            else
                InputSolution.AziErrordBz = 0.0;

            if (aziErrorParameters.DBe.HasValue)
                InputSolution.AziErrordBe = aziErrorParameters.DBe.Value;
            else
                InputSolution.AziErrordBe = 0.0;

            if (aziErrorParameters.DDipe.HasValue)
                InputSolution.AziErrordDipe = aziErrorParameters.DDipe.Value;
            else
                InputSolution.AziErrordDipe = 0.0;

            if (aziErrorParameters.Sxy.HasValue)
                InputSolution.AziErrorSxy = aziErrorParameters.Sxy.Value;
            else
                InputSolution.AziErrorSxy = 0.0;

            if (aziErrorParameters.DEC.HasValue)
                InputSolution.AziErrorDEC = aziErrorParameters.DEC.Value;
            else
                InputSolution.AziErrorDEC = 0.0;

            if (aziErrorParameters.DBH.HasValue)
                InputSolution.AziErrorDBH = aziErrorParameters.DBH.Value;
            else
                InputSolution.AziErrorDBH = 0.0;

            if (aziErrorParameters.BGm.HasValue)
                InputSolution.AziErrorBGm = aziErrorParameters.BGm.Value;
            else
                InputSolution.AziErrorBGm = 0.0;

            if (aziErrorParameters.Sigma.HasValue)
                InputSolution.AziErrorSigma = aziErrorParameters.Sigma;
            else
                InputSolution.AziErrorSigma = 2.0;

            IsTotalDeclinationOption = isTotalDeclinationOption;

            UpdateTotalDeclinationError(InputSolution, well);
        }
        
        public void IPMSettingsSelectionChanged(Solution InputSolution, Well well = null, bool isTotalDeclinationOption = false)
        {
            DynamicQCParameters aziErrorParameters =
               TypeConverter.DynamicMap<DynamicQCParameters>(
                    DynamicQCParameterHelper.GetDynamicQCParamters((MxSMagneticModelType)InputSolution.MagneticReference,
                        (MxSAzimuthTypeEnum)InputSolution.AziErrorSelectedAziType, (MxSMSA)InputSolution.MSA));
            aziErrorParameters.Sigma = InputSolution.AziErrorSigma;
            aziErrorParameters.AziType = InputSolution.AziErrorSelectedAziType;
            UpdateErrorParamaters(aziErrorParameters, InputSolution, well, isTotalDeclinationOption);
        }

        private void UpdateTotalDeclinationError(Solution InputSolution, Well well = null)
        {
            if (!IsTotalDeclinationOption)
            {
                if (InputSolution.UseNominalValuesForAziError)
                {
                    // Use the passed well parameter if available, otherwise fall back to InputSolution.Run.Well
                    Well sourceWell = well ?? InputSolution.Run?.Well;
                    if (sourceWell != null && 
                        InputSolution.AziErrorDBH.HasValue && 
                        InputSolution.AziErrorDEC.HasValue)
                    {
                        InputSolution.AziErrordDecle = GetTotalDeclinationError(sourceWell.BTotal, sourceWell.Dip,
                            InputSolution.AziErrorDBH.Value, InputSolution.AziErrorDEC.Value);
                    }
                }
                else
                {
                    if (InputSolution.AziErrorBe.HasValue && 
                        InputSolution.AziErrorDipe.HasValue &&
                        InputSolution.AziErrorDBH.HasValue && 
                        InputSolution.AziErrorDEC.HasValue)
                    {
                        InputSolution.AziErrordDecle = GetTotalDeclinationError(InputSolution.AziErrorBe.Value,
                            InputSolution.AziErrorDipe.Value, InputSolution.AziErrorDBH.Value,
                            InputSolution.AziErrorDEC.Value);
                    }
                }
            }
        }

        public double GetTotalDeclinationError(double btotal, double dip, double dbh, double dec)
        {
            double ben = btotal * Math.Cos(dip * Math.PI / 180.0);
            if (Math.Abs(ben) > 0.001)
                return Math.Sqrt(Math.Pow((dbh / ben), 2) + Math.Pow(dec, 2));
            else
                return 0.0;
        }
    }
}
