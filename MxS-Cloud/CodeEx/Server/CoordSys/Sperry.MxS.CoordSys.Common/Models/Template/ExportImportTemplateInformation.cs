using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.Template
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class ExportImportTemplateInformation : TemplateDisplayInformation
    {
        public ExportImportTemplateInformation()
        { }

        public ExportImportTemplateInformation(TemplateConfigurationBase configuration)
        {
            TemplateName = configuration.TemplateName;
            Description = configuration.Description;
            ImportFileName = configuration.ImportFileName;
            IsDefault = configuration.IsDefault;
            TemplateType = configuration.TemplateType;
            ROC = configuration.ROC;
        }

        [JsonProperty]
        public byte[] Data { get; set; }

    }
}
