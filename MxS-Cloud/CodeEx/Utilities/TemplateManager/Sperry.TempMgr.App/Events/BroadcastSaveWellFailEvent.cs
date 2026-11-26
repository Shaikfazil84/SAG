using System;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Core.Infrastructure.Models;

namespace Sperry.TempMgr.App.Events
{
    public class BroadcastSaveWellFailEvent : CompositePresentationEvent<BroadcastSaveWellFailPayload>
    {
    }
}
