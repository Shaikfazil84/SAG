using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Sperry.SurveyCombiner.WebApp.Services
{
    public class BroadcastHub : Hub
    {
        public readonly ILogger _logger;

        public BroadcastHub(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<BroadcastHub>();
        }
    }
}
