using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IPersistent
    {
        void PersistentData<T>(T data, string filename);
        T GetData<T>(string filename);
    }
}
