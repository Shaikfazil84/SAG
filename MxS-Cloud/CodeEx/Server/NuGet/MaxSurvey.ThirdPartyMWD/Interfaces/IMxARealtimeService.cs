using System;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyMWD.Models;

namespace MaxSurvey.ThirdPartyMWD.Interfaces
{
    public interface IMxARealtimeService : IDisposable
    {
        Task Initialize(ServerConnectionParameters connectionParameters, MaxSurveyServices.NotificationHandlerDelegate notificationHandlerDelegate);
        
        void Pin(string wellId);
        
        void Unpin(string wellId);
    }
}