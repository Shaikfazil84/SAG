using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class DatabaseMember<T>
    {
        public DatabaseMember() { }

        public DatabaseMember(T value, string unit)
        {
            this.Value = value;
            ValueUnit = unit;
        }

        public DatabaseMember(string unit)
        {
            ValueUnit = unit;
        }

        [JsonProperty]
        public T Value { get; set; }

        [JsonProperty]
        public string ValueUnit { get; set; } = "";
    }
}
