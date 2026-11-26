using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Enums
{
    public enum SurveyErrorEnum
    {
        NA,
        MandatoryValuesMissing,
        InclinationQCFailure,
        AzimuthQCFailure,
        GtotalFailure,
        BtotalFailure,
        DipFailure,
        GravityRangeFailure,
        GravityReferenceRangeFailure,
        MagneticRangeFailure,
        MagneticReferenceRangeFailure,
        BGGMMagTotalFieldReferenceFailure,
        BGGMMagDipAngleReferenceFailure,
        BGGMMagDeclFailure
    }
}
