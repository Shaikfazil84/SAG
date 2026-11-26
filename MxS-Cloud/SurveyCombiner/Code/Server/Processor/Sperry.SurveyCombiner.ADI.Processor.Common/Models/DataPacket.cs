using System.Collections.Generic;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Models
{
    public class DataPacket
    {
        public string ServerName { get; set; }

        public string WellID { get; set; }

        public string Key { get; set; }

        public Dictionary<string, object> DataRow { get; set; }
    }
}
