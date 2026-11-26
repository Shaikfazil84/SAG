using Sperry.MxS.Core.Common.Models.Units;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.UnitsManager.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.MxS.Core.Common.UnitsManager.Services
{
   
    //public class MapInformation : IMxSMapInformation
    //{
    //    public MxSDefaultUnitSystem MetricSystem { get; private set; }
    //    public MxSDefaultUnitSystem EnglishSystem { get; private set; }
    //    public IDictionary<string, string[]> MeasurementWithShortUnits { get; private set; }
    //    public IDictionary<string, string[]> MeasurementWithHeaderDisplayUnits { get; private set; }
    //    public IDictionary<string, string> MeasurementWithVariable { get; private set; }
    //    public IDictionary<string, MxSDetailUnitInformation> MeasurementWithDetailInformation { get; private set; }
    //    public IList<TemplateKeyValuePair<string, string>> AvailableVariables { get; private set; }

    //    public MapInformation()
    //    {
    //        //TODO: Pushpa - Need to add UnitResource ( Resource. )
    //        var measurements = LoadMap<MxSMeasurement>(/*UnitResource.Measurements*/ "");
    //        var relations = LoadMap<UnitVariableRelations>(/*UnitResource.UnitVariableRealtion*/"");
    //        MetricSystem = LoadMap<MxSDefaultUnitSystem>(/*UnitResource.MetricSystem*/"");
    //        EnglishSystem = LoadMap<MxSDefaultUnitSystem>(/*UnitResource.EnglishSystem*/"");

    //        MeasurementWithVariable = relations.Relations.ToDictionary(item => item.Variable.ToLower(),
    //            item => item.Unit);
    //        MeasurementWithShortUnits = measurements.Items.ToDictionary(item => item.Name,
    //            item => item.Items.Select(x => x.Name).ToArray());

    //        MeasurementWithHeaderDisplayUnits = measurements.Items.ToDictionary(item => item.Name,
    //            item => item.Items.Select(x => x.HeaderDisplayValue).ToArray());

    //        AvailableVariables = GetTemplateKeyValuePairList(relations);

    //        var detailQuery =
    //            (from uu in measurements.Items from item in uu.Items select new { Name = uu.Name, Unit = item }).ToList();
    //        MeasurementWithDetailInformation = detailQuery.ToDictionary(item => item.Name + item.Unit.Name,
    //            item => item.Unit);
    //    }

    //    private IList<TemplateKeyValuePair<string, string>> GetTemplateKeyValuePairList(UnitVariableRelations relations)
    //    {
    //        List<TemplateKeyValuePair<string, string>> availableVariables =
    //            new List<TemplateKeyValuePair<string, string>>();
    //        relations.Relations.ToList().ForEach(
    //            item =>
    //            {
    //                TemplateKeyValuePair<string, string> variablekeyValue = new TemplateKeyValuePair<string, string>();
    //                variablekeyValue.Key = item.DisplayName;
    //                variablekeyValue.Value = item.Variable;
    //                availableVariables.Add(variablekeyValue);
    //            }
    //        );
    //        return availableVariables;
    //    }

    //    private T LoadMap<T>(string content) where T : class
    //    {
    //        T result;
    //        using (var reader = new System.IO.StringReader(content))
    //        {
    //            var serializer = new XmlSerializer(typeof(T));
    //            result = serializer.Deserialize(reader) as T;
    //        }
    //        if (result == null) throw new ArgumentException(typeof(T).ToString());
    //        return result;
    //    }
    //}

}
