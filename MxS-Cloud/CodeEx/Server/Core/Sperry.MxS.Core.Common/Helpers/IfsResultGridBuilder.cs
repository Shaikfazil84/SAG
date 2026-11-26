using System;
using System.Collections.Generic;
using System.Linq;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Utilities;

namespace Sperry.MxS.Core.Common.Helpers
{
    /// <summary>
    /// Builds the 3rd party IFS result grid (Columns/Rows) from the persisted IFS final survey
    /// and MWD reference survey. Produces the delta result columns confirmed for the external view:
    /// Depth, Inclination Final, Azimuth Final, DNorthing, DEasting, DTVD, DHorizontal, DPosition.
    /// Deltas mirror the internal IFS charts (dPosition / Displacement):
    ///   DNorthing = FinalNorth - MwdNorth, DEasting = FinalEast - MwdEast, DTVD = FinalTVD - MwdTVD,
    ///   DHorizontal = sqrt(dN^2 + dE^2), DPosition = sqrt(dN^2 + dE^2 + dTVD^2).
    /// The assigned IFS Export template (when it defines any of these columns) drives which
    /// columns are shown and their order; otherwise all eight columns are returned. Depth is
    /// always placed first regardless of the order defined in the template.
    /// </summary>
    public static class IfsResultGridBuilder
    {
        public const string DepthKey = "Depth";
        public const string IncFinalKey = "InclinationFinal";
        public const string AzFinalKey = "AzimuthFinal";
        public const string DNorthingKey = "DNorthing";
        public const string DEastingKey = "DEasting";
        public const string DTvdKey = "DTVD";
        public const string DDisplacementKey = "DHorizontal";
        public const string DPositionKey = "DPosition";

        private class IfsColumnDef
        {
            public string Key;
            public string FriendlyName;
            public bool IsDistance;
            public bool IsAzimuth;
            public Func<IfsResultRow, double?> Selector;
        }

        private class IfsResultRow
        {
            public double Depth;
            public double IncFinal;
            public double? AzFinal;
            public double? DNorthing;
            public double? DEasting;
            public double? DTvd;
            public double? DDisplacement;
            public double? DPosition;
        }

        public static SurveyGrid<ResultSurveyValue> Build(
            List<IfsFinalSurvey> finalSurvey,
            List<IfsMwdSurvey> mwdSurvey,
            MxSUnitSystemEnum unitSystem,
            ExportTemplateConfiguration exportTemplate)
        {
            var grid = new SurveyGrid<ResultSurveyValue>();
            if (finalSurvey == null || finalSurvey.Count == 0)
            {
                return grid;
            }

            // Index MWD reference positions by depth for delta computation.
            var mwdNorth = new Dictionary<double, double>();
            var mwdEast = new Dictionary<double, double>();
            var mwdTvd = new Dictionary<double, double>();
            if (mwdSurvey != null)
            {
                foreach (IfsMwdSurvey m in mwdSurvey)
                {
                    double key = Math.Round(m.Depth, 4);
                    if (m.North.HasValue) mwdNorth[key] = m.North.Value;
                    if (m.East.HasValue) mwdEast[key] = m.East.Value;
                    if (m.TVD.HasValue) mwdTvd[key] = m.TVD.Value;
                }
            }

            var rows = new List<IfsResultRow>();
            foreach (IfsFinalSurvey f in finalSurvey.OrderBy(x => x.Depth))
            {
                double key = Math.Round(f.Depth, 4);
                var row = new IfsResultRow { Depth = f.Depth, IncFinal = f.IncFinal, AzFinal = f.AzFinal };

                if (f.North.HasValue && mwdNorth.TryGetValue(key, out double mn))
                {
                    row.DNorthing = f.North.Value - mn;
                }
                if (f.East.HasValue && mwdEast.TryGetValue(key, out double me))
                {
                    row.DEasting = f.East.Value - me;
                }
                if (f.TVD.HasValue && mwdTvd.TryGetValue(key, out double mtvd))
                {
                    row.DTvd = f.TVD.Value - mtvd;
                }
                if (row.DNorthing.HasValue && row.DEasting.HasValue)
                {
                    row.DDisplacement = Math.Sqrt(row.DNorthing.Value * row.DNorthing.Value + row.DEasting.Value * row.DEasting.Value);
                }
                if (row.DNorthing.HasValue && row.DEasting.HasValue && f.TVD.HasValue && mwdTvd.TryGetValue(key, out double mt))
                {
                    double dTvd = f.TVD.Value - mt;
                    row.DPosition = Math.Sqrt(row.DNorthing.Value * row.DNorthing.Value + row.DEasting.Value * row.DEasting.Value + dTvd * dTvd);
                }
                rows.Add(row);
            }

            var allColumns = new List<IfsColumnDef>
            {
                new IfsColumnDef { Key = DepthKey, FriendlyName = "Depth", IsDistance = true, Selector = r => r.Depth },
                new IfsColumnDef { Key = IncFinalKey, FriendlyName = "Inclination Final", Selector = r => r.IncFinal },
                new IfsColumnDef { Key = AzFinalKey, FriendlyName = "Azimuth Final", IsAzimuth = true, Selector = r => r.AzFinal },
                new IfsColumnDef { Key = DNorthingKey, FriendlyName = "DNorthing", IsDistance = true, Selector = r => r.DNorthing },
                new IfsColumnDef { Key = DEastingKey, FriendlyName = "DEasting", IsDistance = true, Selector = r => r.DEasting },
                new IfsColumnDef { Key = DTvdKey, FriendlyName = "DTVD", IsDistance = true, Selector = r => r.DTvd },
                new IfsColumnDef { Key = DDisplacementKey, FriendlyName = "DHorizontal", IsDistance = true, Selector = r => r.DDisplacement },
                new IfsColumnDef { Key = DPositionKey, FriendlyName = "DPosition", IsDistance = true, Selector = r => r.DPosition },
            };

            // Template-driven column selection: if the assigned IFS export template defines any of
            // these columns (by variable key or friendly name), filter/order to that subset.
            List<IfsColumnDef> columns = allColumns;
            if (exportTemplate != null && !string.IsNullOrEmpty(exportTemplate.TemplateContent))
            {
                string[] defined = ExportTemplateConfigurationExtension.ConverToList(exportTemplate.TemplateContent);
                if (defined != null && defined.Length > 0)
                {
                    List<IfsColumnDef> matched = defined
                        .Select(d => allColumns.FirstOrDefault(c =>
                            string.Equals(c.Key, d, StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(c.FriendlyName, d, StringComparison.OrdinalIgnoreCase)))
                        .Where(c => c != null)
                        .ToList();
                    if (matched.Count > 0)
                    {
                        columns = matched;
                    }
                }
            }

            columns = columns.OrderBy(c => c.Key == DepthKey ? 0 : 1).ToList();
            int depthPrecision = FormatHelper.GetPrecision(MxSFormatType.MeasuredDepthDistance, unitSystem).Precision;
            string distanceUnit = FormatHelper.GetPrecision(MxSFormatType.MeasuredDepthDistance, unitSystem).UnitName;
            int incPrecision = FormatHelper.GetPrecision(MxSFormatType.Inclination, unitSystem).Precision;
            string incUnit = FormatHelper.GetPrecision(MxSFormatType.Inclination, unitSystem).UnitName;
            int azPrecision = FormatHelper.GetPrecision(MxSFormatType.Azimuth, unitSystem).Precision;
            string azUnit = FormatHelper.GetPrecision(MxSFormatType.Azimuth, unitSystem).UnitName;

            foreach (IfsColumnDef col in columns)
            {
                string unit = col.IsDistance ? distanceUnit : (col.IsAzimuth ? azUnit : incUnit);
                grid.Columns.Add(string.IsNullOrEmpty(unit) ? col.FriendlyName : $"{col.FriendlyName} ({unit})");
            }

            foreach (IfsResultRow r in rows)
            {
                var gridRow = new SurveyRow<ResultSurveyValue>();
                foreach (IfsColumnDef col in columns)
                {
                    double? value = col.Selector(r);
                    object display = null;
                    if (value.HasValue)
                    {
                        double v = value.Value;
                        if (col.IsDistance)
                        {
                            v = UnitConverter.Convert(MxSUnitSystemEnum.English, unitSystem, v, MxSFormatType.MeasuredDepthDistance);
                        }
                        int precision = col.IsDistance ? depthPrecision : (col.IsAzimuth ? azPrecision : incPrecision);
                        display = FormatHelper.GetRoundValueByPrecision(v, precision);
                    }
                    gridRow.Values.Add(new ResultSurveyValue { Value = display, State = MxSImportState.None, ToolTip = "" });
                }
                grid.Rows.Add(gridRow);
            }

            return grid;
        }
    }
}
