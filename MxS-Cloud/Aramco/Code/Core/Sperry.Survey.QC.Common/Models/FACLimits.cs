using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class FACLimits
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public ThresholdCheckInfo AzimuthQCLimits { get; set; } = new ThresholdCheckInfo(true, 0.1f, "dega");

        public ThresholdCheckInfo InclinationQCLimits { get; set; } = new ThresholdCheckInfo(true, 0.1f, "dega");

        public ThresholdCheckInfo BTotalQCLimits { get; set; } = new ThresholdCheckInfo(true, 300.0f, "nT");

        public ThresholdCheckInfo GTotalQCLimits { get; set; } = new ThresholdCheckInfo(true, 0.003f, "g");

        public ThresholdCheckInfo DipQCLimits { get; set; } = new ThresholdCheckInfo(true, 0.3f, "dega");
    }
}
