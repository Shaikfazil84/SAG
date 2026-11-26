using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.SymbolStore;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class ProcessConfiguration
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public bool AutoRejectSurveys { get; set; } = true;
        public bool AllowAllWellbores { get;set; } = true;

        // When false, surveys missing the raw G/B values are left Unknown instead of AutoRejected.
        public bool RejectSurveysMissingRawGB { get; set; } = false;

        public ThresholdCheckInfo UsedDeclinationReference { get; set; } = new ThresholdCheckInfo(true, 0.1f, "dega");

        public ThresholdCheckInfo UsedMagneticReference { get; set; } = new ThresholdCheckInfo(true, 50.0f, "nT");

        public ThresholdCheckInfo UsedDipReference { get; set; } = new ThresholdCheckInfo(true, 0.1f, "dega");

        public ThresholdCheckInfo SurveyResolutionDepth { get; set; } = new ThresholdCheckInfo(true, 100.0f, "ft");

        public RangeCheckInfo CheckGravityRange { get; set; } = new RangeCheckInfo(true, -1.005f, 1.005f, "g");

        public RangeCheckInfo CheckGravityReferenceRange { get; set; } = new RangeCheckInfo(true, 0.995f, 1.005f, "g");

        public RangeCheckInfo CheckMagneticRange { get; set; } = new RangeCheckInfo(true, -70000.0f, 70000.0f, "nT");

        public RangeCheckInfo CheckMagneticReferenceRange { get; set; } = new RangeCheckInfo(true, 20000.0f, 50000.0f, "nT");

    }
}
