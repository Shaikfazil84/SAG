using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models.Raw;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Helper;

namespace Sperry.MxS.Processor.Services.Processing
{
    public class RawProcessingService
    {
        public InclinationValues CalculateInclination(double rawGx, double rawGy, double rawGz)
        {
            var Gxyz = CommonCalculation.CalcInc(rawGx, rawGy, rawGz);
            var Gxy = CommonCalculation.CalcXYInc(rawGx, rawGy);
            var Gz = CommonCalculation.CalcZInc(rawGz);

            var Gtotal = CommonCalculation.CalcGTotal(rawGx, rawGy, rawGz);
            var Goxy = CommonCalculation.CalcGoxy(rawGx, rawGy);

            var highSideToolface = CommonCalculation.CalculateHighSideToolface(rawGx, rawGy, rawGz);
            var gravityToolFace = CommonCalculation.CalculateGravityToolface(highSideToolface);
            gravityToolFace = Conversions.DiameterToRadians(gravityToolFace);

            return new InclinationValues()
            {
                GxyzInclination = Gxyz.Radian2Degree(),
                GxyInclination = Gxy.Radian2Degree(),
                GzInclination = Gz.Radian2Degree(),
                GTotal = Gtotal,
                Goxy = Goxy,
                GravityToolFace = gravityToolFace.Radian2Degree()
            };

        }

        public MagneticsValues CalculateMagnetics(double rawGx, double rawGy, double rawGz, double rawBx, double rawBy, double rawBz)
        {
            var btMeasured = CommonCalculation.CalcBTotal(rawBx, rawBy, rawBz);
            var dipMeasured = CommonCalculation.CalcDip(rawGx, rawGy, rawGz, rawBx, rawBy, rawBz);
            var bvMeasured = CommonCalculation.CalcBv(btMeasured, dipMeasured);
            var bhMeasured = CommonCalculation.CalcBh(btMeasured, dipMeasured);
            return new MagneticsValues()
            {
                BTotalMeasured = btMeasured,
                DipMeasured = dipMeasured.Radian2Degree(),
                BvMeasured = bvMeasured,
                BhMeasured = bhMeasured
            };
        }
    }
}
