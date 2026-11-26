using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Settings
{
    public class IcarusSettings : WorkBenchSettingsBase
    {
        public double IcarusDGx{ get; set; }
        
        public double IcarusDGy{ get; set; }
        
        public double IcarusDGz{ get; set; }
        
        public double IcarusSFGx{ get; set; }
        
        public double IcarusSFGy { get; set; }
    }
}
