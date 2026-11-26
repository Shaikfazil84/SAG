using Sperry.MxS.WebApp.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSWebAppHealthService
    {
        WebAppHealthState GetHealthState(string accessToken);
    }
}
