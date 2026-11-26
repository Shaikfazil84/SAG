using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Models.Okta
{
    [Serializable]
    public class UserAccessRequest
    {
        [JsonProperty]
        public int Id { get; set; }

        [JsonProperty]
        public string Email { get; set; } = string.Empty;

        [JsonProperty]
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        [JsonProperty]
        public string Status { get; set; } = "Pending";
    }

    public class AccessRequestPayload
    {
        public string Email { get; set; } = string.Empty;
    }

    public class ApproveRejectPayload
    {
        public int RequestId { get; set; }
    }
}
