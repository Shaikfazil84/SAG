using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Core.Infrastructure.Models;
using Microsoft.Practices.Prism.Events;

namespace Sperry.TempMgr.App.Events

{
    public class CustomerReportGeneratedEvent : CompositePresentationEvent<Guid>
    {
    }
}
