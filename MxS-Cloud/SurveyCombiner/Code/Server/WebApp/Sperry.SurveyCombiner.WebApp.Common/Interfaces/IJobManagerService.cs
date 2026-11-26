using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.WebApp.Common.Interfaces
{
    public interface IJobManagerService
    {
        Task<SurveyCombinerResult<DatabaseWellsInformation>> DatabaseWells(DatabaseServerInfo databaseServerInfo);
    }
}
