
using MaxSurvey.Core.Infrastructure.Models;
using Microsoft.Practices.Prism.Events;

namespace Sperry.TempMgr.App.Events
{
    public class BradcastAdminSettingsUpdateEvent : CompositePresentationEvent<UpdatePayload>
    {
    }
}
