using Newtonsoft.Json;
using System;

namespace Sperry.MxS.Core.Common.Models.Results
{

    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class ExpressionValidationResult
    {

        [JsonProperty]
        public bool IsValid { get; set; }

        [JsonProperty]
        public string ErrorMessage { get; set; }
    }
}
