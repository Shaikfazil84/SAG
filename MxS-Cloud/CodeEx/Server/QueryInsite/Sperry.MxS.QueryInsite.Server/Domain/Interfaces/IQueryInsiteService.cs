using Sperry.MxS.CoordSys.Common.Models;
using System.Collections.Generic;

namespace Sperry.MxS.QueryInsite.Server.Domain.Interfaces
{
    public interface IQueryInsiteService
    {
        List<string> QueryADI();
        Well GetWellSummary( string wellname,  string ipAddress, Well well, string importADIServer);
    }
}
