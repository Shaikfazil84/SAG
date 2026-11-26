using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Models.Chart.DTO
{
    public class ChartsData
    {
        public ChartProperties ChartProperties { get; set; }

        public DataSet MainDataSet { get; set; }
    }
}
