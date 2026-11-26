using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Reporting.Common.Models;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.Reporting.Common.Interfaces
{
    public interface IMxSCustomerReportDataProvider
    {
        //string GetMetaData(Well well);

        bool CreateReportDataFile(Well well, string outputFilePath, ReportParameters reportParameters, List<CustomerImages> customerImages, IfsResultsResponse ifsResults = null);

        void ResetImageCacheForWell(Guid wellId);
    }
}
