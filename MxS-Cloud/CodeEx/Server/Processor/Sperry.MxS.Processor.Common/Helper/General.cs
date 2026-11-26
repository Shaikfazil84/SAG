using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Sperry.MxS.Processor.Common.Helpers
{
    //this is class of Maxsurvey 3.0 , temperally we put here \
    //TODO: needs to refactor these code 
    public class modGeneral
    {
        public static void BitSet(ref int nFlag, int nBit, bool bSet)
        {

            if (bSet)
            {
                nFlag = nFlag | (1 << nBit);
            }
            else
            {
                //nFlag = nFlag & !Convert.ToBoolean((1 << nBit));
                nFlag = nFlag & ~(1 << nBit);
            }

        }

        public static bool BitGet(int nFlag, int nBit)
        {
            return Convert.ToBoolean(nFlag & (1 << nBit));
        }


        public static string Date2String(DateTime dDateTime)
        {

            return dDateTime.ToString();

        }
    }
}
