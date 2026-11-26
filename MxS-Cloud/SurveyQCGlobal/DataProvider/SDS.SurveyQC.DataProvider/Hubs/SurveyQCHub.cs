using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace SDS.SurveyQC.DataProvider.Hubs
{
    /// <summary>
    /// SignalR Hub for real-time SurveyQC result updates
    /// </summary>
    public class SurveyQCHub : Hub
    {
        private readonly ILogger<SurveyQCHub> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SurveyQCHub"/> class.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        public SurveyQCHub(ILogger<SurveyQCHub> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Called when a client connects to the hub
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Called when a client disconnects from the hub
        /// </summary>
        /// <param name="exception">The exception that caused the disconnection, if any</param>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("Client disconnected: {ConnectionId}. Exception: {Exception}",
                Context.ConnectionId,
                exception?.Message ?? "None");
            await base.OnDisconnectedAsync(exception);
        }
    }
}
