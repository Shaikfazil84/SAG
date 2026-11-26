using System;

namespace Sperry.MxS.Core.Common.Models.Okta
{
    [Serializable]
    public class TokenResult
    {
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public int ext_expires_in { get; set; }
        public string access_token { get; set; }
    }
}
