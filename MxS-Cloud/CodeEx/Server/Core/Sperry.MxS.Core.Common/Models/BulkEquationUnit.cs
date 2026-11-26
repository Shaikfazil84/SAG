using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class BulkEquationUnit
    {
        [JsonProperty]
        public string UnitSystem { get; set; }

        [JsonProperty]
        public List<RuleEquation> RuleEquations { get; set; }
    }

    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class RuleEquation
    {
        [JsonProperty]
        public string RuleId { get; set; }

        [JsonProperty]
        public string[] Expressions { get; set; }
    }

    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class RuleConversionResult
    {
        [JsonProperty]
        public string RuleId { get; set; }

        [JsonProperty]
        public string UnitSystem { get; set; }

        [JsonProperty]
        public string PrimaryUnit { get; set; }
    }
}