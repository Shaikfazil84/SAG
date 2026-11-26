using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Constants
{
    public static class SurveyError
    {
        public static readonly string DataNotAvailable = "N/A";

        public static readonly string LowLimit = "[Low]";

        public static readonly string HighLimit = "[High]";

        public static readonly string Div0 = "DIV/0";

        public static readonly string SquareRootOfNeg = "Square Root of a Negative";

        public static readonly string DidNotConverge = "Did Not Converge";

        public static readonly string NoResponse = "No Response";

        public static readonly string Unknown = "Unknown";
    }
}
