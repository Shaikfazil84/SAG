using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSBillingReportService
    {
        ResultObject<IEnumerable<BillingReport>> GenernateBillingReport(DateTime startDate, DateTime endDate, bool isDefinitive = false);
    }
}
