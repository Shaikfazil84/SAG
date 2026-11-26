using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class SurveyDataSchema
    {
        public string Key { get; set; }
        public SurveyDataType DataType { get; set; }
        public string ToolName { get; set; }
        public string DateTimeVarName { get; set; }
        public string DepthVarName { get; set; }
        public string TDActivityVarName { get; set; }
        public string AzimuthVarName { get; set; }
        public string BtotalVarName { get; set; }
        public string GxVarName { get; set; }
        public string GyVarName { get; set; }
        public string GzVarName { get; set; }
        public string BxVarName { get; set; }
        public string ByVarName { get; set; }
        public string BzVarName { get; set; }
        public string DipVarName { get; set; }
        public string EnabledVarName { get; set; }
        public string GTotalVarName { get; set; }
        public string PumpStatusVarName { get; set; }
        public string SourceVarName { get; set; }
        public string TemperatureVarName { get; set; }
        public string Triac1VarName { get; set; }
        public string Triac2VarName { get; set; }
        public string Triac3VarName { get; set; }
        public string AzimuthTypeVarName { get; set; }
        public string MWDLongCollarVarName { get; set; }
        public string MWDShortCollarVarName { get; set; }
        public string MWDInclinationVarName { get; set; }
        public string InclinationVarName { get; set; }
        public string SurveyShortFullVarName { get; set; }
        public string AzimuthAmb1VarName { get; set; }
        public string AzimuthAmb2VarName { get; set; }
    }
}
