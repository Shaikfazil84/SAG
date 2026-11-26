using DocumentFormat.OpenXml.Drawing.Charts;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.ImportSurveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ImportRawSurveyProcessRequest
    {
        [JsonProperty]
        public bool IsExcelImport { get; set; }

        [JsonProperty]
        public bool AutoProcessSurvey { get; set; }

        [JsonProperty]
        public byte[] CompressedWell { get; set; }

        [JsonProperty]
        public ImportSurveyResult ImportSurveyResult { get; set; }

    }
}
