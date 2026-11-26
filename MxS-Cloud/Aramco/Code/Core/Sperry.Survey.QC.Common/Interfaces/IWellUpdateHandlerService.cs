using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public  interface IWellUpdateHandlerService
    {
        void HandleWellUpdated(Guid wellId);
    }
}
