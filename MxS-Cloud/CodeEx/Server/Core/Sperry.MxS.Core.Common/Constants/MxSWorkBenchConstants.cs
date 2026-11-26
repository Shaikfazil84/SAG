using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants
{
    public static class MxSWorkBenchConstants
    {
        public const string IcarusService = "ICARUS";
        public const string CazandraService = "CAZANDRA";
        public const string AziErrorService = "AZIERROR";
        public const string IcarusTitle = "Icarus";
        public const string Cazandra1Title = "Caz1";
        public const string Cazandra2Title = "Caz2";
        public const string AziErrorTitle = "AziError";

        public const string TypeName_IcarusRawData = "IcarusRawData";
        public const string TypeName_IcarusTfcData = "IcarusTfcData";
        public const string TypeName_IcarusTxyData = "IcarusTxyData";
        public const string TypeName_IcarusSfeData = "IcarusSfeData";
        public const string TypeName_IcarusDiyData = "IcarusDiyData";

        public const string TypeName_CazandraRawData = "CazandraRawData";
        public const string TypeName_CazandraTfcData = "CazandraTfcData";
        public const string TypeName_CazandraTxyData = "CazandraTxyData";
        public const string TypeName_CazandraSfeData = "CazandraSfeData";
        public const string TypeName_CazandraDiyData = "CazandraDiyData";

        public const string TypeName_AziErrorLCData = "AziErrorLCData";
        public const string TypeName_AziErrorSCData = "AziErrorSCData";
        public const string TypeName_AziErrorPositionData = "AziErrorPositionData";
        public const string TypeName_AziErrorLCPositionData = "AziErrorLCPositionData";
        public const string TypeName_AziErrorSCPositionData = "AziErrorSCPositionData";

        public const double DefaultStokeThickness = 1;
        public const double BoldStokeThickness = 3;
        public const double HSSpreadLimit = 0.5;

        public const string MSACalculationMessage =
            "The count of the reference surveys is smaller than Consecutive stations count {0}.";

        public const string MessageIfSurveyLessThanFive = "A minimum of {0} surveys are required for MSA calculations";
        public const int MinimumSurveysCount = 5;
        public const string MeanAll = "Mean All";
        public const string SDAll = "SD All";
        public const string MeanAccept = "Mean Accept";
        public const string SDAccept = "SD Accept";
    }
}
