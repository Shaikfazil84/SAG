using System;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    public class TokenInformation
    {
        public string token_type { get; set; }

        public string access_token { get; set; }

        public string id_token { get; set; }

        public string scope { get; set; }

        public string expires_in { get; set; }

        public DateTime ExpirationAt { get; set; } = DateTime.MinValue;
    }
}
