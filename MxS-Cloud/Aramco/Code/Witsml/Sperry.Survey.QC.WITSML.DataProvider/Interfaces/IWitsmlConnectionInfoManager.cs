using Sperry.Witsml.Service.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.DataProvider.Interfaces
{
    public interface IWitsmlConnectionInfoManager
    {
        WitsmlConnectionInfo GetWitsmlConnectionInfo();

        bool TestWitsmlConnectionInfo(WitsmlConnectionInfo witsmlConnectionInfo);

        bool UpdateWitsmlConnectionInfo(WitsmlConnectionInfo witsmlConnectionInfo);

        bool IsActiveWitsmlConnectionValid();
    }
}
