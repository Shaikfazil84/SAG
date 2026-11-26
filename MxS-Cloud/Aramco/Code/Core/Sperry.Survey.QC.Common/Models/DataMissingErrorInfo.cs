using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class DataMissingErrorInfo
    {
        public DataMissingEnum DataMissing { get; set; }

        public int Count { get; set; } = 0;
    }
}
