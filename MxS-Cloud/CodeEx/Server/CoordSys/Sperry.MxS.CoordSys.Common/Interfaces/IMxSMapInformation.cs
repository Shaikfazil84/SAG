using Sperry.MxS.CoordSys.Common.Models.Template;
using Sperry.MxS.CoordSys.Common.Models.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMxSMapInformation
    {
        MxSDefaultUnitSystem MetricSystem { get; }

        MxSDefaultUnitSystem EnglishSystem { get; }

        IDictionary<string, string[]> MeasurementWithShortUnits { get; }

        IDictionary<string, string> MeasurementWithVariable { get; }

        IDictionary<string, MxSDetailUnitInformation> MeasurementWithDetailInformation { get; }

        IList<TemplateKeyValuePair<string, string>> AvailableVariables { get; }

        IDictionary<string, string[]> MeasurementWithHeaderDisplayUnits { get; }
    }
}
