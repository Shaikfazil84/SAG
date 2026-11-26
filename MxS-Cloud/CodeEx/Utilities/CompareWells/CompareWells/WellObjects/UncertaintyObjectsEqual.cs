using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class UncertaintyObjectsEqual
    {
        public static bool IsEqual(Uncertainty newUncertainity, Uncertainty oldUncertainity)
        {
            if (newUncertainity.Id.Equals(oldUncertainity.Id)
                && newUncertainity.CorrectedSurveyId.Equals(oldUncertainity.CorrectedSurveyId)
                && Math.Abs((newUncertainity.SigmaN ?? 0) - (oldUncertainity.SigmaN ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SigmaE ?? 0) - (oldUncertainity.SigmaE ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SigmaV ?? 0) - (oldUncertainity.SigmaV ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SigmaL ?? 0) - (oldUncertainity.SigmaL ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SigmaH ?? 0) - (oldUncertainity.SigmaH ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SigmaA ?? 0) - (oldUncertainity.SigmaA ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.BiasN ?? 0) - (oldUncertainity.BiasN ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.BiasE ?? 0) - (oldUncertainity.BiasE ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.BiasV ?? 0) - (oldUncertainity.BiasV ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.BiasH ?? 0) - (oldUncertainity.BiasH ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.BiasL ?? 0) - (oldUncertainity.BiasL ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.BiasA ?? 0) - (oldUncertainity.BiasA ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CorrHL ?? 0) - (oldUncertainity.CorrHL ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CorrHA ?? 0) - (oldUncertainity.CorrHA ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CorrLA ?? 0) - (oldUncertainity.CorrLA ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.HMajSA ?? 0) - (oldUncertainity.HMajSA ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.HMinSA ?? 0) - (oldUncertainity.HMinSA ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.RotAng ?? 0) - (oldUncertainity.RotAng ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SemiAx1 ?? 0) - (oldUncertainity.SemiAx1 ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SemiAx2 ?? 0) - (oldUncertainity.SemiAx2 ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SemiAx2 ?? 0) - (oldUncertainity.SemiAx2 ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.SemiAx3 ?? 0) - (oldUncertainity.SemiAx3 ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CovNN ?? 0) - (oldUncertainity.CovNN ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CovNE ?? 0) - (oldUncertainity.CovNE ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CovNV ?? 0) - (oldUncertainity.CovNV ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CovEE ?? 0) - (oldUncertainity.CovEE ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CovEV ?? 0) - (oldUncertainity.CovEV ?? 0)) <= 0.00001
                && Math.Abs((newUncertainity.CovVV ?? 0) - (oldUncertainity.CovVV ?? 0)) <= 0.00001
                && (newUncertainity.ToolCode ?? "").Equals(oldUncertainity.ToolCode ?? "")
                //&& (newUncertainity.CreatedBy ?? "").Equals(oldUncertainity.CreatedBy ?? "")
                //&& (newUncertainity.LastEditedBy ?? "").Equals(oldUncertainity.LastEditedBy ?? "")
                //&& DateTime.Equals(newUncertainity.CreatedTime, oldUncertainity.CreatedTime)
                //&& DateTime.Equals(newUncertainity.LastEditedTime, oldUncertainity.LastEditedTime)
                )
            {
                return true;
            }
            return false;
        }
    }
}
