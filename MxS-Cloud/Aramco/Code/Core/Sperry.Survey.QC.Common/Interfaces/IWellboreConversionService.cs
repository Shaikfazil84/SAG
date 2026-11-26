using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public  interface IWellboreConversionService
    {
        bool SaveWellboreToMxSServer(string wellBoreId);

        byte[] GetWellFromMxSServer(Guid wellId);
    }
}
