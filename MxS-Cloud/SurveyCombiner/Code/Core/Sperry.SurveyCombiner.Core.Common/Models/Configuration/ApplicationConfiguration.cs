using System;
using System.Collections.Generic;
using Sperry.SurveyCombiner.Core.Common.Enums;

namespace Sperry.SurveyCombiner.Core.Common.Models.Configuration
{
    [Serializable]
    public class ApplicationConfiguration
    {
        public Dictionary<ServerEnum, string> BaseAddress { get; set; }

        public AuthValues OktaJwtTokenAuth { get; set; } = new AuthValues();
    }
}
