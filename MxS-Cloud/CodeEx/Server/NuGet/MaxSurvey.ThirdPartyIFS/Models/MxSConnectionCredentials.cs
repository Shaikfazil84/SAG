using MaxSurvey.ThirdPartyIFS.Enums;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    public class MxSConnectionCredentials
    {
        public string ClientId { get; set; }

        public string ClientSecret { get; set; }

        public string Scope { get; set; }

        public MxSEnvironmentEnum EnvironmentVariable { get; set; } = MxSEnvironmentEnum.AzureStage;
    }
}
