using Sperry.Witsml.Service.CustomDataModels;
using System.Collections.Generic;

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class WellListData
    {
        public WellListData()
        {
            Well = new List<WellData>();
        }
        public List<WellData> Well { get; private set; }
    }
}
