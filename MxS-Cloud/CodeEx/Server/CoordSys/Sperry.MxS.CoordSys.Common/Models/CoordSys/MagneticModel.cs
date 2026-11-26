using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.CoordSys
{
    [Serializable]
    public class MagneticModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public byte[] Data { get; set; }

        public string DeletedBy { get; set; }

        public string CreatedBy { get; set; }
    }
}
