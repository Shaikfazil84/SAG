using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.CoordSys.Common.Models.Workbench.Cazandra.Base;

namespace Sperry.MxS.CoordSys.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraSfeAveData : CazandraAveBase
    {
        public double dBxAve { get; set; }

        public double dByAve { get; set; }

        public double dBzAve { get; set; }

        public double SxAve { get; set; }

        public double SyAve { get; set; }
    }
}
