using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MaxSurvey.Core.Common.Interfaces;
using MaxSurvey.Core.Common.Model.Template;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;

namespace Sperry.TempMgr.App.Interfaces.Template
{
    public interface IPrvHelperService
    {
        Dictionary<string, string> ColumnHeaderDictionary { get; }

        bool ValidateMandatoryVariableMappings(ref List<string> errors, ImportTemplateConfiguration templateConfig, bool isPreview = false);

        List<string> ValidateDuplicateColumns(ImportTemplateConfiguration templateConfig);

        bool ValidateDateTime(ImportTemplateConfiguration templateConfig, IMessageService messageService);

        List<TemplateKeyValuePair<string, string>> GetMappingVariables();
        DataTable FormatDataTableForPreview(DataTable previewData, ImportTemplateConfiguration selectedTemplate, ref bool isValidationOk);

        Dictionary<AutoCompleteEntry, string> GetSearchPatternRecommendations();

        IList<string> GetNumericVariables();

        string GetFinalExcelNameFromSearchPattern(string inputFolder, string excelFileNamePattern);

    }
}
