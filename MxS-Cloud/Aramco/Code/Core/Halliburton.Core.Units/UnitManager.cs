using Halliburton.Core.Units.Models;
using System.Collections.Concurrent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Collections;
using System.IO;
using MeasurementClassTable = System.Collections.Concurrent.ConcurrentDictionary<string, Halliburton.Core.Units.Models.MeasurementClassInformation>;
using UnitTypeMeasurmentClassTable = System.Collections.Concurrent.ConcurrentDictionary<string, string>;
using Halliburton.Core.Units.Helper;
using Halliburton.Core.Units.Interfaces;
using Serilog;
using System.Globalization;

namespace Halliburton.Core.Units
{
    public class UnitManager : IUnitManager
    {
        private const string MeasurementClassTableFile = "UomDB.json";

        private MeasurementClassTable _measurementClassTable;
        private MeasurementClassTable MeasurementClassTable => _measurementClassTable;

        private UnitTypeMeasurmentClassTable _unitTypeMeasurmentClassTable;
        private UnitTypeMeasurmentClassTable UnitTypeMeasurmentClassTable => _unitTypeMeasurmentClassTable;

        private ConcurrentDictionary<string, List<string>> _measurementClassNameByUnitOption;
        private ConcurrentDictionary<string, List<string>> MeasurementClassNameByUnitOption => _measurementClassNameByUnitOption;

        public UnitManager()
        {
            _measurementClassTable = LoadTableFromFile(MeasurementClassTableFile);
            _unitTypeMeasurmentClassTable = CreateUnitTypeMeasurementClassTable(_measurementClassTable);
            _measurementClassNameByUnitOption = new ConcurrentDictionary<string, List<string>>(StringComparer.InvariantCultureIgnoreCase);
            BuildMeasurementClassNameByUnitOption();
        }

        /// <summary>
        /// Gets measurement class names.
        /// </summary>
        /// <returns>Measutement class names.</returns>
        public List<string> GetMeasurementClassNames()
        {
            return MeasurementClassTable.Keys.ToList();
        }

        /// <summary>
        /// Gets unit type names.
        /// </summary>
        /// <returns>Unit type names.</returns>
        public List<string> GetUnitTypeNames()
        {
            return UnitTypeMeasurmentClassTable.Keys.ToList();
        }

        /// <summary>
        /// Get unit types for a given class name.
        /// </summary>
        /// <param name="measurementClassName">Measurement class name.</param>
        /// <returns>List of unit types.</returns>
        public List<string> GetUnitTypeNamesByClass(string measurementClassName)
        {
            var classInfo = GetMeasurementClass(measurementClassName);
            return classInfo?.UnitTypes ?? new List<string>();
        }

        /// <summary>
        /// Gets a unit type information.
        /// </summary>
        /// <param name="unitTypeName">Unit type name.</param>
        /// <returns>Unit type information.</returns>
        public UnitTypeInformation? GetUnitType(string unitTypeName)
        {
            var mc = GetMeasurementClassByUnitType(unitTypeName);
            return mc != null ? new UnitTypeInformation(unitTypeName, mc.UomClassName, mc.UnitItems) : null;
        }

        /// <summary>
        /// Gets a measurement class name given a unit type.
        /// </summary>
        /// <param name="unitType">Unit type name.</param>
        /// <returns>The measurement class name.</returns>
        public string GetMeasurementClassNameByUnitType(string unitType)
        {
            UnitTypeMeasurmentClassTable.TryGetValue(unitType, out var className);
            return className ?? string.Empty;
        }

        /// <summary>
        /// Gets a measurement class object given a name.
        /// </summary>
        /// <param name="measurementClassName">Measurement class name.</param>
        /// <returns>The measurement class object.</returns>
        public MeasurementClassInformation? GetMeasurementClass(string measurementClassName)
        {
            MeasurementClassTable.TryGetValue(measurementClassName, out var mc);
            return mc;
        }

        /// <summary>
        /// Gets a measurement class object given a unit type.
        /// </summary>
        /// <param name="unitType">Unit type name.</param>
        /// <returns>The measurement class object.</returns>
        public MeasurementClassInformation? GetMeasurementClassByUnitType(string unitType)
        {
            if (UnitTypeMeasurmentClassTable.TryGetValue(unitType, out var className))
            {
                MeasurementClassTable.TryGetValue(className, out var mc);
                return mc;
            }
            return null;
        }

        /// <summary>
        /// Gets unit information list given the measurement class name.
        /// </summary>
        /// <param name="measurementClassName">Measurement class name.</param>
        /// <returns>List of unit information.</returns>
        public List<UnitInformation>? GetUnitInformationListByClassName(string measurementClassName)
        {
            if (MeasurementClassTable.TryGetValue(measurementClassName, out var mc))
            {
                return mc?.UnitItems;
            }
            return null;
        }

        /// <summary>
        /// Gets class names by unit option.
        /// Most unit options exist only in one class.  However, there are some that exist in more than one class.
        /// </summary>
        /// <param name="unitOption">Short unit option.</param>
        /// <returns>List of class names.</returns>
        public List<string> GetMeasurementClassNamesByUnitOption(string unitOption)
        {
            MeasurementClassNameByUnitOption.TryGetValue(unitOption, out var classNames);
            classNames?.Sort();
            return classNames ?? new List<string>();
        }

        /// <summary>
        /// Gets unit information given the unit type name.
        /// </summary>
        /// <param name="unitTypeName">Unit type name.</param>
        /// <returns>List of unit information.</returns>
        public List<UnitInformation>? GetUnitInformationListByUnitType(string unitTypeName)
        {
            if (UnitTypeMeasurmentClassTable.TryGetValue(unitTypeName, out var className))
            {
                if (MeasurementClassTable.TryGetValue(className, out var mc))
                {
                    return mc?.UnitItems;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets unit information by the given unit type and short unit names.
        /// </summary>
        /// <param name="unitTypeName">Unit type name.</param>
        /// <param name="unitShortName">Short unit.</param>
        /// <returns>Unit information.</returns>
        public UnitInformation? GetUnitByShortName(string unitTypeName, string unitShortName)
        {
            var unitTypeInfo = GetUnitType(unitTypeName);

            if (unitTypeInfo == null)
            {
                return null;
            }

            return unitTypeInfo.UnitItems.SingleOrDefault(x => x.ShortName == unitShortName);
        }

        /// <summary>
        /// Get all units.
        /// </summary>
        /// <returns>List of measurement class information.</returns>
        public List<MeasurementClassInformation>? GetMeasurementClasses()
        {
            var items = MeasurementClassTable?.Values.ToList() ?? new List<MeasurementClassInformation>();
            items.Sort((a, b) => a.UomClassName.CompareTo(b.UomClassName));
            return items;
        }

        /// <summary>
        /// Perform unit conversion request.
        /// </summary>
        /// <param name="request">Uom conversion request object.</param>
        /// <param name="errorMessage">Returns error message, if any.</param>
        /// <returns>Converted value.</returns>
        public object? UomConvert(UomConvertRequest request, out string errorMessage)
        {
            MeasurementClassInformation measurementClassInformation = GetMeasurementClass(request.From, request.To);
            errorMessage = string.Empty;
            if (measurementClassInformation == null)
            {
                errorMessage = $"Measurement class for units {request.From} & {request.To} not found.";
                return null;
            }

            UnitInformation? sourceUnit = null, destUnit = null;
            if (request.IsShortUnit)
            {
                sourceUnit = measurementClassInformation.GetUnitByShortName(request.From);
                destUnit = measurementClassInformation.GetUnitByShortName(request.To);
            }
            else
            {
                sourceUnit = measurementClassInformation.GetUnitByLongName(request.From);
                destUnit = measurementClassInformation.GetUnitByLongName(request.To);
            }
            if (sourceUnit == null || destUnit == null)
            {
                errorMessage = $"From or To unit option not found.";
                return null;
            }
            double parsedNumber;
            if (request.Value is JsonElement element)
            {
                if (element.ValueKind == JsonValueKind.Number)
                {
                    double number = sourceUnit.ToBase(element.GetDouble());
                    number = destUnit.FromBase(number);
                    return number;
                }
                else if (element.ValueKind == JsonValueKind.Array)
                {
                    var enumerator = element.EnumerateArray();
                    var values = new List<double>(element.GetArrayLength());
                    foreach (var item in enumerator)
                    {
                        double d = sourceUnit.ToBase(item.GetDouble());
                        values.Add(destUnit.FromBase(d));
                    }
                    return values;
                }
            }
            else if (IsNumeric(request.Value, out parsedNumber))
            {
                double number = sourceUnit.ToBase(parsedNumber);
                number = destUnit.FromBase(number);
                return number;
            }
            errorMessage = "Unsupported data type.";
            return null;
        }

        #region SupportMethods

        public static bool IsNumeric(object expression, out double number)
        {
            if (expression == null)
            {
                number = 0.0;
                return false;
            }
            else
            {
                return Double.TryParse(Convert.ToString(expression, CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Any, NumberFormatInfo.InvariantInfo, out number);
            }
        }

        private void BuildMeasurementClassNameByUnitOption()
        {
            _measurementClassNameByUnitOption = new ConcurrentDictionary<string, List<string>>(StringComparer.InvariantCultureIgnoreCase);

            foreach (var mc in MeasurementClassTable.Values)
            {
                foreach (var unit in mc.UnitItems)
                {
                    if (!MeasurementClassNameByUnitOption.TryGetValue(unit.ShortName, out var classNames))
                    {
                        classNames = new List<string>() { mc.UomClassName };
                        MeasurementClassNameByUnitOption.AddOrUpdate(unit.ShortName, classNames, (k, v) => classNames);
                    }
                    else
                    {
                        classNames.Add(mc.UomClassName);
                    }
                }
            }
        }

        private MeasurementClassTable LoadTableFromFile(string file)
        {
            MeasurementClassTable table = new MeasurementClassTable(StringComparer.InvariantCultureIgnoreCase);
            try
            {
                var mcList = EmbeddedResourceHelper.ReadResource<List<MeasurementClassInformation>>(file) ?? new List<MeasurementClassInformation>();
                mcList.ForEach(mc => Console.WriteLine(mc.UomClassName));
                mcList?.ForEach(mc =>
                {
                    table.AddOrUpdate(mc.UomClassName, mc, (k, v) => mc);
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred while loading the table from the file: {FileName}", file);
            }
            return table;
        }

        private UnitTypeMeasurmentClassTable CreateUnitTypeMeasurementClassTable(MeasurementClassTable classTable)
        {
            var table = new UnitTypeMeasurmentClassTable(StringComparer.InvariantCultureIgnoreCase);

            foreach (var className in classTable.Keys)
            {
                var unitTypes = classTable[className].UnitTypes;
                foreach (var unitType in unitTypes)
                {
                    if (!table.ContainsKey(unitType))
                    {
                        table.AddOrUpdate(unitType, className, (k, v) => className);
                    }
                }
            }
            return table;
        }

        private MeasurementClassInformation? GetMeasurementClass(string sourceUnit, string targetUnit)
        {
            return _measurementClassTable.FirstOrDefault(m => m.Value.UnitItems.Any(u => u.ShortName.Equals(sourceUnit, StringComparison.OrdinalIgnoreCase)) &&
                                                                m.Value.UnitItems.Any(u => u.ShortName.Equals(targetUnit, StringComparison.OrdinalIgnoreCase))).Value;
        }

        #endregion SupportMethods
    }
}