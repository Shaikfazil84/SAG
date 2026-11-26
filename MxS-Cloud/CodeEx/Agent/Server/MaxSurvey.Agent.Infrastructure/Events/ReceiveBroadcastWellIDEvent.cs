using MaxSurvey.Agent.Common.Models;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Infrastructure.Events
{
    public class ReceiveBroadcastWellIDEvent : CompositePresentationEvent<BroadcastWellPayload>
    {
    }
}
