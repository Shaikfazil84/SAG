using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Template
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ExportImportTemplateInformationReponse
    {
        [JsonProperty]
        public ExportImportTemplateInformation ExportImportTemplateInformation { get; set; }

        [JsonProperty]
        public ExportTemplateConfiguration ExportTemplateConfiguration { get; set; }

        [JsonProperty]
        public ImportTemplateConfiguration ImportTemplateConfiguration { get; set; }
    }
}
