using MaxSurvey.Core.Infrastructure.Configuration;
using Sperry.TempMgr.App.Interfaces.Services;

using Microsoft.Practices.Prism.Events;


namespace Sperry.TempMgr.App.Events
{
    public class ApiServerSettingsChangedEvent : CompositePresentationEvent<ApiServerSettings>
    {
    }
}
