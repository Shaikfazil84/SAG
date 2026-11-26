using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSQueryService : IMxSQueryService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
   
        public MxSQueryService(IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
        }
        
        public ResultObject<DataTable> ExecuteSQLQuery(string accessToken, string sqlQuery, string databaseSource = "main")
        {
            var payload = new { SqlQuery = sqlQuery, DatabaseSource = databaseSource };
            return _dataProviderCommunicator.PostToServer<DataTable>($"{DataProviderRouteConstants.ExecuteSQLQuery}", payload, accessToken);
        }
        
        public bool ValidateQuery(string query)
        {
            query = query.ToLowerInvariant();
            return !verbs.Any(v => query.Contains(v));
        }
        
        private readonly string[] verbs = new string[]
          {"drop","create","insert", "delete", "alter","update", "use", "exec", "restore", "database", "truncate", "into", "sp_rename","sys.objects" };
    }
}
