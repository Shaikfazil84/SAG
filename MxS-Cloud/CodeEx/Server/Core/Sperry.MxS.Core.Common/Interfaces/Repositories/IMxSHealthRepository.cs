using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSHealthRepository
    {
        bool IsConnected(ref string errorMessage);

        bool IsConnectedToArchive(ref string errorMessage);
    }
}
