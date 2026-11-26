using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class ApplicationConfiguration
    {
        public Dictionary<ServerEnum, string> BaseAddress { get; set; }

        public string ConnectionString { get; set; }

        public bool IsSimulation { get; set; } = true;
    }
}
