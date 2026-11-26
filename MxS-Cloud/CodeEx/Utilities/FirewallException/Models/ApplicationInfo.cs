using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirewallException.Models
{
    public class ApplicationInfo
    {
        public string AppName { get; set; }
        
        public string ExePath { get; set; }
        
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public bool IsInstalledInInsite { get; set; }
        
        public string TokenGeneratorPath { get; set; }
    }
}
