using Sperry.Survey.QC.Common.Models.Witsml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface IWitsmlRepository
    {
        WitsmlConnectionInfo GetWitsmlConfiguration();

        bool UpdateWitsmlConfiguration(WitsmlConnectionInfo witsmlConnectionInfo);
    }
}
