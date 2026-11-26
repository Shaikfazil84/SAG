using Sperry.MxS.Core.Common.Models.CoordSys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSCoordSysRepository
    {
        bool AddMagneticModel(MagneticModel magneticModel, ref string message);

        List<MagneticModel> GetMagneticModels();
    }
}
