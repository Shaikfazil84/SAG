using Microsoft.Extensions.Diagnostics.HealthChecks;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Models
{
    public class WebAppHealthState
    {
        public MxSHealthStatusEnum Status { get; set; } = MxSHealthStatusEnum.Pass;

        public List<string> Message { get; set; } = new List<string>();

        public List<HealthState> HealthStates { get; set; } = new List<HealthState>();
    }
}
