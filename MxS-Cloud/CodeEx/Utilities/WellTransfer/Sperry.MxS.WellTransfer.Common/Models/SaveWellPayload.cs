using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.Common.Models
{
    [Serializable]
    public class SaveWellPayload
    {
        public Guid WellId { get; set; }

        public string SaveFrom { get; set; } = string.Empty;

        public string InsiteWellId { get; set; }

        public string LockedBy { get; set; }

        public bool MergeRequired { get; set; } = false;

        public byte[] CompressedWell { get; set; }
    }
}
