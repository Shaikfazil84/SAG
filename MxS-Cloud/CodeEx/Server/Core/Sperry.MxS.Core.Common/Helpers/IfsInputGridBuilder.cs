using System;
using System.Collections.Generic;
using System.Linq;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Utilities;

namespace Sperry.MxS.Core.Common.Helpers
{
    /// <summary>
    /// Builds the 3rd party IFS input grid (Columns/Rows) from the persisted IFS inputs of a session.
    /// This is the IFS analog of <c>ThirdPartyWell.UpdateRawSurveyData</c>: the columns are driven by the
    /// well's assigned IFS Import template mapping (a mapped Azimuth column is only shown when the template
    /// maps one), so the inputs the external user sees always match the template they were validated against.
    /// Base columns (Time &amp; Date, Depth, Inclination) are always present; Azimuth is optional.
    /// Depth is unit-converted to the well's unit system; angles (Inclination/Azimuth) are in degrees.
    /// </summary>
    public static class IfsInputGridBuilder
    {
        // Import-template mapping keys (Variable.Key friendly names) that represent an azimuth reading,
        // mirroring the keys checked in ThirdPartyWell.UpdateRawSurveyData.
        private static readonly string[] AzimuthMappingKeys = { "MWD SC", "MWD LC", "Azimuth" };

        private static readonly string[] DateTimeMappingKeys = { "Date&Time", "DateTime", "Date", "Time" };

        public static SurveyGrid<ResultSurveyValue> Build(
            List<IfsInput> inputs,
            ImportTemplateConfiguration importTemplate,
            MxSUnitSystemEnum unitSystem)
        {
            var grid = new SurveyGrid<ResultSurveyValue>();
            if (inputs == null || inputs.Count == 0)
            {
                return grid;
            }

            // Mapped column keys from the assigned IFS Import template drive optional column visibility
            // (same approach as the Raw Surveys grid in Well Details).
            var mappedKeys = new List<string>();
            if (importTemplate?.MappingConfigurations != null)
            {
                foreach (ImportTemplateColumnMapping mapping in importTemplate.MappingConfigurations)
                {
                    if (!string.IsNullOrEmpty(mapping.Variable.Key))
                    {
                        mappedKeys.Add(mapping.Variable.Key);
                    }
                }
            }

            // Show Azimuth when the template maps an azimuth variable, or when the stored inputs carry azimuth.
            bool showAzimuth =
                mappedKeys.Any(k => AzimuthMappingKeys.Any(a => string.Equals(a, k, StringComparison.OrdinalIgnoreCase)))
                || inputs.Any(i => i.Az.HasValue);

            bool showDateTime =
                mappedKeys.Any(k => DateTimeMappingKeys.Any(d => string.Equals(d, k, StringComparison.OrdinalIgnoreCase)))
                || inputs.Any(i => i.DateTime.HasValue);

            int depthPrecision = FormatHelper.GetPrecision(MxSFormatType.MeasuredDepthDistance, unitSystem).Precision;
            string depthUnit = FormatHelper.GetUnitName(MxSFormatType.MeasuredDepthDistance, unitSystem);
            int inclinationPrecision = FormatHelper.GetPrecision(MxSFormatType.Inclination, unitSystem).Precision;
            int azimuthPrecision = FormatHelper.GetPrecision(MxSFormatType.Azimuth, unitSystem).Precision;

            grid.Columns = new List<string>();
            if (showDateTime)
            {
                grid.Columns.Add("Time & Date");
            }
            grid.Columns.Add($"Depth ({depthUnit})");
            grid.Columns.Add("MWD Inc (°)");
            if (showAzimuth)
            {
                grid.Columns.Add("Azimuth (°)");
            }

            foreach (IfsInput input in inputs.OrderBy(x => x.Depth))
            {
                var row = new SurveyRow<ResultSurveyValue>();

                string dateTime = input.DateTime.HasValue
                    ? input.DateTime.Value.ToString(MxSConstants.DefaultDatePattern + " " + MxSConstants.DefaultTimePattern)
                    : string.Empty;
                double displayDepth = FormatHelper.GetRoundValueByPrecision(
                    UnitConverter.Convert(MxSUnitSystemEnum.English, unitSystem, input.Depth, MxSFormatType.MeasuredDepthDistance),
                    depthPrecision);
                double displayInclination = FormatHelper.GetRoundValueByPrecision(input.Inc, inclinationPrecision);

                if (showDateTime)
                {
                    row.Values.Add(new ResultSurveyValue { Value = dateTime, State = MxSImportState.None, ToolTip = "" });
                }
                row.Values.Add(new ResultSurveyValue { Value = displayDepth, State = MxSImportState.None, ToolTip = "" });
                row.Values.Add(new ResultSurveyValue { Value = displayInclination, State = MxSImportState.None, ToolTip = "" });
                if (showAzimuth)
                {
                    object azimuth = input.Az.HasValue
                        ? (object)FormatHelper.GetRoundValueByPrecision(input.Az.Value, azimuthPrecision)
                        : null;
                    row.Values.Add(new ResultSurveyValue { Value = azimuth, State = MxSImportState.None, ToolTip = "" });
                }

                grid.Rows.Add(row);
            }

            return grid;
        }
    }
}
