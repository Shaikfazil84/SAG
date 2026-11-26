using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.Workbench.Icarus
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class IcarusSfeStdxData
    {
        public double dGxStdx { get; set; }

        public double dGyStdx { get; set; }

        public double dGzStdx { get; set; }

        public double sGxStdx { get; set; }

        public double sGyStdx { get; set; }
    }
}
