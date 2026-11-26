using Sperry.MxS.Core.Common.Models.CustomerReport;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Interfaces
{
    public interface IMxSCustomerReportImageProvider
    {
        void ResetImageCacheForWell(Guid wellId);

        IEnumerable<FileInfo> GetAll(Guid storeId, List<CustomerImages> customerImages);
    }
}
