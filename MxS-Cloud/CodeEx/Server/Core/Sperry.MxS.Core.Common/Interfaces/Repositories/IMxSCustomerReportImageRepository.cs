using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSCustomerReportImageRepository
    {
        IEnumerable<FileInfo> GetAll();
        bool Initialize(string storeId, string storePath = null);
        void Clear(Guid storeId);
    }

}
