using System;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    /// <summary>
    /// A single run/session option the external (3rd party) user can pick for IFS.
    /// </summary>
    public class ThirdPartyIfsRunOption
    {
        public Guid RunId { get; set; }

        public string RunNumber { get; set; }

        public string SerialNumber { get; set; }

        public Guid SessionId { get; set; }
    }
}
