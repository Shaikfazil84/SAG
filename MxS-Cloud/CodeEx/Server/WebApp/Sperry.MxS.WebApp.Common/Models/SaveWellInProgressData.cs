using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Models
{
    [Serializable]
    public class SaveWellInProgressData
    {
        public Guid WellId { get; set; }

        public int SemaphoreSlimTotalCount { get; set; }

        public int UpdateTimesTotalCount { get; set; }

        public int SemaphoreSlimAvailableCount { get; set; }

        public DateTime LastUpdatedTime { get; set; }
    }
}
