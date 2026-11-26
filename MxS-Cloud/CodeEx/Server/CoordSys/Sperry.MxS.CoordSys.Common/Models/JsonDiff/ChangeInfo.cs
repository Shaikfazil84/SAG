using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.JsonDiff
{
    public enum ChangeType
    {
        Add,
        Delete,
        Update
    }

    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class ChangeInfo
    {
        [JsonProperty]
        public string Path { get; set; }

        [JsonProperty]
        public ChangeType ChangeType { get; set; }

        [JsonProperty]
        public string OldValue { get; set; }

        [JsonProperty]
        public string NewValue { get; set; }

        [JsonProperty]
        public Guid Id { get; set; }

        public ChangeInfo(string path, ChangeType changeType, string oldValue, string newValue, Guid id)
        {
            Path = path;
            ChangeType = changeType;
            OldValue = oldValue;
            NewValue = newValue;
            Id = id;
        }
    }
}
