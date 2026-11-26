using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMxSMagneticModelService
    {
        ResultObject GenerateMagneticModelFiles();

        ResultObject<bool> AddMagneticModel(MagneticModel magneticModel);
    }
}
