using Newtonsoft.Json;
using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class WellUpdatePayload1
    {
        public WellUpdatePayload1(Guid wellId, MxSUpdateActionType wellUpdateType)
        {
            WellId = wellId;
            WellUpdateType = wellUpdateType;
        }

        public Guid WellId { get; set; }

        public MxSUpdateActionType WellUpdateType { get; set; }
    }
}
