using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSQueryService
    {
        ResultObject<DataTable> ExecuteSQLQuery(string accessToken, string sqlQuery, string databaseSource = "main");

        bool ValidateQuery(string query);
    }
}
