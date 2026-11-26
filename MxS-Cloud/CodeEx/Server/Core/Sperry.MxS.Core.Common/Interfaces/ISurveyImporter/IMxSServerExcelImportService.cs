using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.ImportSurveys;

namespace Sperry.MxS.Core.Common.Interfaces.ISurveyImporter
{
    public interface IMxSServerExcelImportService
    {
        DataSet ReadAllSheetsFromExcel(string fileName);

        DataTable ImportSurveysToDataTable(string fullFilePath, Well importToWell, ImportTemplateConfiguration selectedImportTemplate, ref string errorMessage);

        DataTable ImportIfsSurveysToDataTable(string fullFilePath, Well importToWell, ImportTemplateConfiguration selectedImportTemplate, ref string errorMessage);

        List<string> GetColumns(DataTable formattedPreviewSurveyData);

        IEnumerable<SurveyRow<ResultSurveyValue>> GetRows(DataTable formattedPreviewSurveyData);

        DataSet ReadAllExcelSheetsFromXLS(string fileName);

        DataTable LoadAndFormatData(DataTable excelData, ImportTemplateConfiguration selectedImportTemplate, Well currentWell);
    }
}
