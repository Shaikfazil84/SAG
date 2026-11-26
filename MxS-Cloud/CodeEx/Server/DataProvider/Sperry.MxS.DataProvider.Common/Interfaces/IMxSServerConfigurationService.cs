using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Configurations;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSServerConfigurationService
    {
        public ResultObject<List<ApiServerSettings>> GetBackupServers();

        public ResultObject<Guid> AddBackupServer(ApiServerSettings apiServerSettings);

        public ResultObject DeleteBackupServer(Guid id);
    }
}
