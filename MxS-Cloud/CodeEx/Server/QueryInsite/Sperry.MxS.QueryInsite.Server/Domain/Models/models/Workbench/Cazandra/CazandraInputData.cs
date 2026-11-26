using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraInputData
    {
        public DateTime Time { get; set; }

        public double Depth { get; set; }

        public double Bx { get; set; }

        public double By { get; set; }

        public double Bz { get; set; }

        public double Gx { get; set; }

        public double Gy { get; set; }

        public double Gz { get; set; }

        public double Dipe { get; set; }

        public double Be { get; set; }

        public double Decle { get; set; }

        public double IcaGx { get; set; }

        public double IcaGy { get; set; }

        public double IcaGz { get; set; }

        public int Flag { get; set; }
    }

}
