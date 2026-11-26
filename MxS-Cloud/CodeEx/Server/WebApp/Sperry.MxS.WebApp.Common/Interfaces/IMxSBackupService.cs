using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSBackupService
    {
        public ResultObject<List<ApiServerSettings>> GetBackupServers(string accessToken);

        public ResultObject<Guid> AddBackupServer(string accessToken,ApiServerSettings apiServerSettings);

        public ResultObject DeleteBackupServer(string accessToken,Guid id);
    }
}
