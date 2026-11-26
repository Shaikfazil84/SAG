using System.Collections.Generic;

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class WellboreListData
    {
        public List<WellboreData> Wellbore { get; set; }
        
        public double QueryTimeInMilliSecs { get; set; }
    }
}
