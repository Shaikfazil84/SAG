using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Enums
{
    public enum SurveyStatusEnum
    {
        Unknown,
        AutoApproved,
        PendingReview,
        UserApproved,
        UserRejected,
        RawDataMissing,
    }
}
