using System.ComponentModel;

namespace MaxSurvey.ThirdPartyMWD.Models
{
    public class TokenInformations
    {
        [DisplayName("token_type")]
        public string TokenType { get; set; }

        [DisplayName("access_token")]
        public string AccessToken { get; set; }

        [DisplayName("id_token")]
        public string IdToken { get; set; }

        [DisplayName("scope")]
        public string Scope { get; set; }

        [DisplayName("expires_in")]
        public string ExpirationIn { get; set; }

        public string ExpirationAt { get; set; }
    }
}
