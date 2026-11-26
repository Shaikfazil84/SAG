using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSCoordSysService
    {
        ResultObject<bool> AddMagneticModel(MagneticModel magneticModel);

        ResultObject<List<MagneticModel>> GetMagneticModels();

        ResultObject<Dictionary<string, string>> GetMagneticModelsInfo();

    }
}
