using MaxSurvey.Agent.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class ServerDetails
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public MxSServerInfo MxSServerInfo { get; set;}

        public string HostAddress { get; set; } 

    }
}
