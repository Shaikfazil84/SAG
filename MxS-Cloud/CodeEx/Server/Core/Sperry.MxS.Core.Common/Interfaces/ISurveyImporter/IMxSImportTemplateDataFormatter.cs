using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.ISurveyImporter
{
      public interface IMxSImportTemplateDataFormatter
      {
            DataTable GetFormattedDataTableForMapping(DataTable rawExcelDataTable);
      }
}
