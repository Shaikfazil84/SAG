using NCalc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Template;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Sperry.MxS.WebApp.Common.Helpers
{
    /// <summary>
    /// Maps a provider's JSON webhook payload into the survey import grid using an import template
    /// whose ExcelVariable column holds JSON paths (e.g. "survey.md") instead of Excel column letters.
    /// Follows the same conversion order as MxSPreviewHelperService for Excel imports.
    /// </summary>
    public static class WebhookTemplateMapper
    {
        private static readonly string[] DateTimeVariables =
        {
            MxSTemplateConstant.DateTimeVariableName,
            MxSTemplateConstant.DateVariableName,
            MxSTemplateConstant.TimeVariableName
        };

        public static ImportSurveyResult Build(
            JObject payload,
            ImportTemplateConfiguration template,
            IMxSUnitSystem unitSystem,
            out List<string> warnings)
        {
            warnings = new List<string>();
            var columns = new List<string>();
            var values = new List<ResultSurveyValue>();

            foreach (ImportTemplateColumnMapping mapping in template.MappingConfigurations)
            {
                if (mapping == null || !mapping.IsUsableColumn || string.IsNullOrWhiteSpace(mapping.ExcelVariable))
                    continue;

                JToken token = payload.SelectToken(mapping.ExcelVariable);
                if (token == null || token.Type == JTokenType.Null)
                    continue;

                object cellValue = token.ToString();

                if (template.AllowedNullValues != null && template.AllowedNullValues.Contains(cellValue.ToString()))
                    continue;

                string defaultUnit = GetDefaultUnit(mapping, template.UnitSystem, unitSystem);

                bool skipUnitConversion =
                    Array.IndexOf(DateTimeVariables, mapping.Variable.Key) >= 0 ||
                    mapping.Unit == defaultUnit ||
                    string.IsNullOrEmpty(defaultUnit);

                if (!skipUnitConversion)
                    ConvertByUnitSystem(mapping, defaultUnit, unitSystem, ref cellValue, warnings);

                if (mapping.Variable.Key == MxSTemplateConstant.Run)
                    cellValue = FormatRunNumber(cellValue.ToString());

                if (!string.IsNullOrEmpty(mapping.Conversion) &&
                    !mapping.Conversion.Equals(MxSTemplateConstant.DefaultConversion))
                {
                    EvaluateExpression(mapping.Conversion, mapping.Variable.Key, ref cellValue);
                }

                columns.Add(mapping.Variable.Key);
                values.Add(Cell(cellValue));
            }

            AddTemplateDefaults(template, columns, values);

            return new ImportSurveyResult
            {
                ImportId = Guid.NewGuid(),
                ShowPreview = false,
                ImportGridData = new SurveyGrid<ResultSurveyValue>
                {
                    Columns = columns,
                    Rows = new List<SurveyRow<ResultSurveyValue>>
                    {
                        new SurveyRow<ResultSurveyValue> { Values = values }
                    }
                }
            };
        }

        private static string GetDefaultUnit(
            ImportTemplateColumnMapping mapping,
            string templateUnitSystem,
            IMxSUnitSystem unitSystem)
        {
            if (mapping.AvaibleUnits != null && mapping.AvaibleUnits.Count == 1)
                return mapping.AvaibleUnits[0];

            if (string.IsNullOrEmpty(mapping.Variable.Value))
                return string.Empty;

            return unitSystem.GetDefaultUnitByVariable(mapping.Variable.Value, templateUnitSystem, true);
        }

        private static void ConvertByUnitSystem(
            ImportTemplateColumnMapping mapping,
            string defaultUnit,
            IMxSUnitSystem unitSystem,
            ref object cellValue,
            List<string> warnings)
        {
            if (!double.TryParse(cellValue.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double parsed))
                return;

            try
            {
                cellValue = unitSystem.Convert(mapping.Variable.Value, mapping.Unit, parsed, defaultUnit);
            }
            catch (Exception ex)
            {
                warnings.Add($"Unit conversion failed for {mapping.Variable.Key} ({mapping.Unit} to {defaultUnit}): {ex.Message}");
            }
        }

        private static void EvaluateExpression(string expression, string columnHeader, ref object cellValue)
        {
            string original = cellValue.ToString();
            if (!double.TryParse(original, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                return;

            try
            {
                var nCalcExpression = new Expression(expression.Replace(columnHeader, original), EvaluateOptions.IgnoreCase);
                cellValue = nCalcExpression.Evaluate();
            }
            catch
            {
                // Expression validity is enforced by the template editor; keep the pre-expression value.
            }
        }

        private static string FormatRunNumber(string runNumber)
        {
            if (string.IsNullOrWhiteSpace(runNumber) || runNumber.Length >= 4)
                return runNumber;

            return int.TryParse(runNumber, out int parsed) ? string.Format("{0:D4}", parsed) : runNumber;
        }

        /// <summary>
        /// Supplies Run, Enabled, Azimuth Type and Serial Number from the template when the payload omits them.
        /// </summary>
        private static void AddTemplateDefaults(
            ImportTemplateConfiguration template,
            List<string> columns,
            List<ResultSurveyValue> values)
        {
            if (!columns.Contains(MxSTemplateConstant.Run) && !string.IsNullOrWhiteSpace(template.RunNumber))
            {
                columns.Add(MxSTemplateConstant.Run);
                values.Add(Cell(FormatRunNumber(template.RunNumber)));
            }

            if (!columns.Contains(MxSTemplateConstant.Enabled))
            {
                columns.Add(MxSTemplateConstant.Enabled);
                values.Add(Cell(true));
            }

            if (!columns.Contains(MxSTemplateConstant.AzimuthType))
            {
                columns.Add(MxSTemplateConstant.AzimuthType);
                values.Add(Cell(template.AzimuthType.ToString()));
            }

            if (!columns.Contains(MxSTemplateConstant.SerialNumber) && !string.IsNullOrWhiteSpace(template.SerialNumber))
            {
                columns.Add(MxSTemplateConstant.SerialNumber);
                values.Add(Cell(template.SerialNumber));
            }
        }

        private static ResultSurveyValue Cell(object value) => new ResultSurveyValue
        {
            Value = value,
            ToolTip = string.Empty,
            State = MxSImportState.None
        };

        /// <summary>
        /// JsonData is the source of truth; the Data field is a WPF-only BinaryFormatter copy and is not readable here.
        /// </summary>
        public static ImportTemplateConfiguration Deserialize(ExportImportTemplateInformation info)
        {
            if (info?.JsonData == null || info.JsonData.Length == 0)
                return null;

            return GZipCompression.DecompressAndDeserialize<ImportTemplateConfiguration>(info.JsonData);
        }
    }
}
