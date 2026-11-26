using System;
using System.Collections.Generic;
using System.Linq;
using MaxSurvey.Core.Infrastructure.Models;

namespace Sperry.TempMgr.App.TemplateConstants
{
    /// <summary>
    /// Defines the IFS-specific template variables used when designing IFS Import / IFS Export templates.
    /// The export variable keys are kept in sync with the server-side IfsResultGridBuilder column keys
/// (Depth, InclinationFinal, AzimuthFinal, DNorthing, DEasting, DTVD, DHorizontal, DPosition) so an
        /// assigned IFS export template drives the external IFS results grid.
        /// </summary>
        internal static class IfsTemplateColumns
        {
            // Export column keys - MUST match IfsResultGridBuilder keys (matched by Variable key or friendly name).
            public const string DepthKey = "Depth";
            public const string InclinationFinalKey = "InclinationFinal";
            public const string AzimuthFinalKey = "AzimuthFinal";
            public const string DNorthingKey = "DNorthing";
            public const string DEastingKey = "DEasting";
            public const string DTvdKey = "DTVD";
            public const string DDisplacementKey = "DHorizontal";
        public const string DPositionKey = "DPosition";

        /// <summary>
        /// The variable keys that identify an IFS Export template (used for auto-detection on open).
        /// </summary>
        public static readonly string[] ExportVariableKeys =
        {
            DepthKey, InclinationFinalKey, AzimuthFinalKey,
            DNorthingKey, DEastingKey, DTvdKey, DDisplacementKey, DPositionKey
        };

        /// <summary>
        /// Builds the selectable column options shown in the IFS Export template designer.
        /// </summary>
        public static ColumnOptions BuildExportColumnOptions()
        {
            var columns = new List<ColumnItem>
            {
                new ColumnItem { FriendlyName = "Depth", Variable = DepthKey, Visible = true },
                new ColumnItem { FriendlyName = "Inclination Final", Variable = InclinationFinalKey, Visible = true },
                new ColumnItem { FriendlyName = "Azimuth Final", Variable = AzimuthFinalKey, Visible = true },
                new ColumnItem { FriendlyName = "DNorthing", Variable = DNorthingKey, Visible = true },
                new ColumnItem { FriendlyName = "DEasting", Variable = DEastingKey, Visible = true },
                new ColumnItem { FriendlyName = "DTVD", Variable = DTvdKey, Visible = true },
                new ColumnItem { FriendlyName = "DHorizontal", Variable = DDisplacementKey, Visible = true },
                new ColumnItem { FriendlyName = "DPosition", Variable = DPositionKey, Visible = true },
            };
            return new ColumnOptions(columns);
        }

        /// <summary>
        /// Returns true when the supplied export template column variables belong to an IFS export template.
        /// </summary>
        public static bool IsIfsExportContent(IEnumerable<string> variables)
        {
            if (variables == null)
            {
                return false;
            }
            return variables.Any(v => ExportVariableKeys.Contains(v, StringComparer.OrdinalIgnoreCase));
        }
    }
}
