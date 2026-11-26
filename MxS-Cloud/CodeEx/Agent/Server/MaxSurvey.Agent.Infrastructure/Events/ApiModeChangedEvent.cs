using MaxSurvey.Agent.Common.Enums;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Infrastructure.Events
{
    public class ApiModeChangedEvent : CompositePresentationEvent<ApiMode>
    {
    }
}
