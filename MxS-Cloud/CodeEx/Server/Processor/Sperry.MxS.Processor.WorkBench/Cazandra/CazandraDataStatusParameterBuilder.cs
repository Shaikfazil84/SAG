using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    public class CazandraDataStatusParameterBuilder
    {
        public static GetDataStatusBaseOnCazandraSurveyParameter GetBcParameters(List<object> input, CazandraDataBase item, Well well)
        {
            return new GetDataStatusBaseOnCazandraSurveyParameter
            {
                ValueToCheck = item.Bc,
                Depth = item.Depth,
                DateTime = item.DateTime,
                InputSurveys = input,
                Range = well.BtQcLimit,
                Selector = (a) => a.Be
            };
        }

        public static GetDataStatusBaseOnCazandraSurveyParameter GetDipcParameters(List<object> input, CazandraDataBase item, Well well)
        {
            return new GetDataStatusBaseOnCazandraSurveyParameter
            {
                ValueToCheck = item.Dipc,
                Depth = item.Depth,
                DateTime = item.DateTime,
                InputSurveys = input,
                Range = well.DipQcLimit,
                Selector = (a) => a.Dipe
            };
        }

        public static GetDataStatusBaseOnCazandraSurveyParameter GetBcMavParameters(List<object> input, CazandraDataBase item, Well well)
        {
            return new GetDataStatusBaseOnCazandraSurveyParameter
            {
                ValueToCheck = item.BcMav,
                Depth = item.Depth,
                DateTime = item.DateTime,
                InputSurveys = input,
                Range = well.BtQcLimit,
                Selector = (a) => a.Be
            };
        }

        public static GetDataStatusBaseOnCazandraSurveyParameter GetDipcMavParameters(List<object> input, CazandraDataBase item, Well well)
        {
            return new GetDataStatusBaseOnCazandraSurveyParameter
            {
                ValueToCheck = item.DipcMav,
                Depth = item.Depth,
                DateTime = item.DateTime,
                InputSurveys = input,
                Range = well.DipQcLimit,
                Selector = (a) => a.Dipe
            };
        }
    }
}
