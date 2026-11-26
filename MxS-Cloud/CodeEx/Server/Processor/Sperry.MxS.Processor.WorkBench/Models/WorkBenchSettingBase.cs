using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.DynamicQC;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Sperry.MxS.Processor.WorkBench.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class WorkBenchSettingBase : IWorkBenchSetting
    {
        public Solution InputSolution { get; set; }

        public Well CurrentWell { get; set; }

        public bool IsDeferProcessing { get; set; }
       
        public bool IsTotalDeclinationOption { get; set; } = false;

        internal double GetTotalDeclinationError(double btotal, double dip, double dbh, double dec)
        {
            double ben = btotal * Math.Cos(dip * Math.PI / 180.0);
            if (Math.Abs(ben) > 0.001)
                return Math.Sqrt(Math.Pow((dbh / ben), 2) + Math.Pow(dec, 2));
            else
                return 0.0;
        }
    }
}
