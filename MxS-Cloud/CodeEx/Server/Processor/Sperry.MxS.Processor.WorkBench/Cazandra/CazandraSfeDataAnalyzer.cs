using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    public class CazandraSfeDataAnalyzer : CazandraDataAnalyzerBase
    {
        private const short SxOutOfLimitFlagBit = 3;
        private const short SyOutOfLimitFlagBit = 4;

        public static MxSWorkBenchSpecialDataStatus GetSxStatus(int flag)
        {
            return GetGeneralStatusByBitGet(flag, SxOutOfLimitFlagBit);
        }

        public static MxSWorkBenchSpecialDataStatus GetSyStatus(int flag)
        {
            return GetGeneralStatusByBitGet(flag, SyOutOfLimitFlagBit);
        }
    }
}
