using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    public class CazandraRawDataAnalyzer : CazandraDataAnalyzerBase
    {
        public static MxSWorkBenchSpecialDataStatus GetHSSpreadcStatus(double? HSSpread)
        {
            var returnValue = MxSWorkBenchSpecialDataStatus.Normal;
            if (HSSpread != null)
                returnValue = HSSpread < MxSWorkBenchConstants.HSSpreadLimit
                    ? MxSWorkBenchSpecialDataStatus.OutOfLimitHSSpread
                    : MxSWorkBenchSpecialDataStatus.Normal;
            return returnValue;
        }

        public static MxSWorkBenchSpecialDataStatus GetGtStatus(double? Gt, double? theoreticGravity, double qcLimit)
        {
            var returnValue = MxSWorkBenchSpecialDataStatus.Normal;
            if (Gt != null && theoreticGravity != null)
                returnValue = CazandraRawDataAnalyzer.GetRefStatusByRange(Gt.Value, theoreticGravity.Value, qcLimit);
            return returnValue;
        }
    }
}
