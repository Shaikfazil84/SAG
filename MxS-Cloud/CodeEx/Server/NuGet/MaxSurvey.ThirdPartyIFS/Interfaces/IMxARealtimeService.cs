using System;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyIFS.Models;

namespace MaxSurvey.ThirdPartyIFS.Interfaces
{
    public interface IMxARealtimeService : IDisposable
    {
        Task Initialize(ServerConnectionParameters connectionParameters, MaxSurveyIfsServices.NotificationHandlerDelegate notificationHandlerDelegate);

        void Pin(string wellId);

        void Unpin(string wellId);
    }
}
