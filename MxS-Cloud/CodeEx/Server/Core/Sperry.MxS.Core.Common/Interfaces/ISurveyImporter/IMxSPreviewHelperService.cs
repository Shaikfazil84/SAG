using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.ISurveyImporter
{
      public interface IMxSPreviewHelperService
      {
            Dictionary<string, string> ColumnHeaderDictionary { get; }

            DataTable FormatDataTableForPreview(DataTable previewData, ImportTemplateConfiguration selectedTemplate, Well currentWell, ref bool isValidationOk);

            DataTable FormatIfsDataTableForPreview(DataTable previewData, ImportTemplateConfiguration selectedTemplate, Well currentWell, ref bool isValidationOk);

            bool ValidateIfsMandatoryColumnData(DataTable previewSurveyDataTable, ref string errorMessage);

      }
}
