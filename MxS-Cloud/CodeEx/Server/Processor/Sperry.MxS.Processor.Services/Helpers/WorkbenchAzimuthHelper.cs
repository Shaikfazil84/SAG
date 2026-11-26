using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Models.Workbench;

namespace Sperry.MxS.Processor.Services.Helpers
{
    public class WorkbenchAzimuthHelper
    {
        public static void UpdateAzimuthInto360Limitation(WorkBenchCalculationResult result)
        {
            UpdateAzimuthInto360Limitation(result.CazandraCentreData);
            UpdateAzimuthInto360Limitation(result.CazandraDiyData);
            UpdateAzimuthInto360Limitation(result.CazandraRawData);
            UpdateAzimuthInto360Limitation(result.CazandraSfeData);
            UpdateAzimuthInto360Limitation(result.CazandraTfcData);
            UpdateAzimuthInto360Limitation(result.CazandraTxyData);
            UpdateAzimuthInto360Limitation(result.IcarusCentreData);
            UpdateAzimuthInto360Limitation(result.IcarusDiyData);
            UpdateAzimuthInto360Limitation(result.IcarusRawData);
            UpdateAzimuthInto360Limitation(result.IcarusSfeData);
            UpdateAzimuthInto360Limitation(result.IcarusTfcData);
            UpdateAzimuthInto360Limitation(result.IcarusTxyData);
        }

        public static void UpdateAzimuthInto360Limitation<T>(IList<T> source) where T : IMxSWorkBenchAzimuthProperties
        {
            if (source != null)
            {
                foreach (var item in source)
                {
                    item.AzLc = item.AzLc.Limit360();
                    item.AzSc = item.AzSc.Limit360();
                    item.AzLcTrue = item.AzLcTrue.Limit360();
                    item.AzScTrue = item.AzScTrue.Limit360();
                    item.AzLcMAv = item.AzLcMAv.Limit360();
                    item.AzLcMavTrue = item.AzLcMavTrue.Limit360();
                }
            }
        }
    }
}
