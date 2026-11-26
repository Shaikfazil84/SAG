using Halliburton.INSITE.ClassAdi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.AdiServices.Constants
{
    public static class AdiConstants
    {
        public const AdiRecord.OpenMode AdiOpenMode = AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared;
        public const int ReadLastRowCount = 3;
        public const int ADI_CHANGE_START_VALUE = 10;
    }
}
