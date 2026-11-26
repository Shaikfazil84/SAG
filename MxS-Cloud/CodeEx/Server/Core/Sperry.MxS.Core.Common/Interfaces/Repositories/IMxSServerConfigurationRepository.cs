using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSServerConfigurationRepository
    {
        public List<ApiServerSettings> GetBackupServers();

        public Guid AddBackupServer(ApiServerSettings apiServerSettings);

        public bool DeleteBackupServer(Guid id);
    }

}
