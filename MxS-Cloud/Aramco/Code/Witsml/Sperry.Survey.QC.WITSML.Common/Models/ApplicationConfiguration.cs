using Sperry.Survey.QC.Witsml.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Witsml.Common.Models
{
    public class ApplicationConfiguration
    {
        public Dictionary<ServerEnum, string> BaseAddress { get; set; }

        public string ConnectionString { get; set; }
    }
}
