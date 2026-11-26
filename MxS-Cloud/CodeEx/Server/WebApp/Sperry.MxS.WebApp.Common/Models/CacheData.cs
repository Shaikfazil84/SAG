using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Models
{
    public class CacheData
    {
        public Well WellData { get; set; }

        public byte[] CompressedWell { get; set; }

        public DateTime LastAccessTime { get; set; }

        public bool WellDataUpdated { get; set; } = false;


        public CacheData()
        {
            
        }
       
        public CacheData(Well wellData)
        {
            WellData = wellData;
            LastAccessTime = DateTime.UtcNow;
            CompressedWell = GZipCompression.SerializeAndCompress(wellData);
            WellDataUpdated = true;
        }
    }
}
