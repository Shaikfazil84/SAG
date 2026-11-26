using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Halliburton.Visualization
{
    public class HalWpfControlsUtils
    {
        public string GetFormatStringForNumber(int numBeforDecimalPoint, int numAfterDecimalPoint)
        {
            string value = "";
            for (int i = 0; i < numBeforDecimalPoint; i++)
                value = value + "0";

            string decimalPlace = "";
            for (int i = 0; i < numAfterDecimalPoint; i++)
                decimalPlace = decimalPlace + "0";

            return value + "." + decimalPlace;
        }
    }
}
