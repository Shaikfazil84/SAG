using Newtonsoft.Json;
using Sperry.MxS.CoordSys.Common.Models.Workbench.Cazandra.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraTfcStdxData : CazandraStdxBase
    {

    }
}
