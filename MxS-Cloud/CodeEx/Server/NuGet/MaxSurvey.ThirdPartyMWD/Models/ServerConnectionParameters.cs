using System;

namespace MaxSurvey.ThirdPartyMWD.Models
{
    public class ServerConnectionParameters
    {

        public ServerConnectionParameters(dynamic environmentConfig)
        {
            if (environmentConfig != null)
            {
                BaseUri = (string)environmentConfig["BaseUri"];
                SignalrUri = (string)environmentConfig["SignalrUri"];
                HubName = (string)environmentConfig["HubName"];
                TokenIssuer = (string)environmentConfig["TokenIssuer"];
            }
            else
            {
                throw new NullReferenceException("Internal Error!. environmentConfig cannot be NULL. Please try again.");
            }
        }

        public string BaseUri { get; }

        public string SignalrUri { get; }

        public string HubName { get; }

        public string TokenIssuer { get; }


    }
}
