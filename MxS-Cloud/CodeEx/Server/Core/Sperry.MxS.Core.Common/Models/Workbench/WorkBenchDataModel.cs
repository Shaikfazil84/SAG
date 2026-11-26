using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class WorkBenchDataModel : IMxSWorkBenchAzimuthProperties
    {
        [JsonProperty]
        public double? Depth { get; set; }
        [JsonProperty]
        public DateTime DateTime { get; set; }

        //TODO: Suhail - Need to Review this by Kiran Sir
        [JsonProperty]
        public double? Highside { get; set; }
        [JsonProperty]
        public double? Hsd 
        {
            get
            {
                return Highside;
            }
            set
            {
                Highside = value;
            } 
        }
        [JsonProperty]
        public int Flag { get; set; }
        [JsonProperty]
        public MxSMsaState? MsaState { get; set; }
        [JsonProperty]
        public double? AzSc { get; set; }
        [JsonProperty]
        public double? AzLc { get; set; }
        [JsonProperty]
        public double? AzLcMAv { get; set; }
        [JsonProperty]
        public double? AzScTrue { get; set; }
        [JsonProperty]
        public double? AzLcTrue { get; set; }
        [JsonProperty]
        public double? AzLcMavTrue { get; set; }
        [JsonProperty]
        public double TVDSc { get; set; }
        [JsonProperty]
        public double TVDLc { get; set; }
        [JsonProperty]
        public double TVDLcMav { get; set; }
        [JsonProperty]
        public double NorthingSc { get; set; }
        [JsonProperty]
        public double NorthingLc { get; set; }
        [JsonProperty]
        public double NorthingLcMav { get; set; }
        [JsonProperty]
        public double EastingSc { get; set; }
        [JsonProperty]
        public double EastingLc { get; set; }
        [JsonProperty]
        public double EastingLcMav { get; set; }
        [JsonProperty]
        public double DisplacementSc { get; set; }
        [JsonProperty]
        public double DisplacementLc { get; set; }
        [JsonProperty]
        public double DisplacementLcMav { get; set; }
        [JsonProperty]
        public double EastingXSc { get; set; }
        [JsonProperty]
        public double NorthingYSc { get; set; }
        [JsonProperty]
        public double EastingXLc { get; set; }
        [JsonProperty]
        public double NorthingYLc { get; set; }
        [JsonProperty]
        public double EastingXLcMav { get; set; }
        [JsonProperty]
        public double NorthingYLcMav { get; set; }
        [JsonProperty]
        public double? Decle { get; set; }
        [JsonProperty]
        public double? Conve { get; set; }
        [JsonProperty]
        public bool ShowStaticMSAState { get; set; }
        [JsonProperty]
        //todo: from Lijun name standard
        public bool IsMeanAllvalues { get; set; }
        [JsonProperty]
        public string MSAStaticState { get; set; }
        [JsonProperty]
        public string DataGridName { get; set; }
    }
}
