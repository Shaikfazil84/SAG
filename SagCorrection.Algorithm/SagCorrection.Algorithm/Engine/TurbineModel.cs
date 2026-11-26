using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    public class Turbine : IModel
    {
        ComplexModel bm;

        /// <summary>
        /// Indicates if the Motor is being run in Rotary mode.
        /// </summary>
        public bool RotaryMode { get; set; }

        /// <summary>
        /// Indicates if the Turbine uses an eccentric stabilizer.
        /// </summary>
        public bool EccentricStabilizer { get; set; }
        /// <summary>
        /// The difference in length of the eccentric stabilizer blade.
        /// </summary>
        public double EccentricStabilizerOffset { get; set; }


        internal Turbine(ComplexModel bm)
        {
            this.bm = bm;

            RotaryMode = false;
        }

        CalculationResult IModel.CalculateForce()
        {
            if (RotaryMode)
            {
                return CalculationResult.Error;
            }
            else
            {
                return bm.convertResult(bm.CalculateForce());
            }
        }
        CalculationResult IModel.CalculateEqRate()
        {
            if (RotaryMode)
            {
                double buildhi, buildlo, turn;

                CalculationStatus st = bm.CalculateEqRateRotary(out buildhi, out buildlo, out turn);

                return bm.convertResult(st);
            }
            else
            {
                CalculationStatus st = CalculationStatus.CALC_ERR;
                if (bm.UseOuijaBoard)
                {
                    st = bm._model.CalculateDogleg();

                    bm.BuildRate = bm._model.BuildRate;
                    bm.TurnRate = bm._model.TurnRate;
                }
                else
                {
                    st = bm._model.CalculateEqRate();

                    bm.BuildRate = bm._model.DoglegSeverity;
                    bm.TurnRate = 0;
                }

                return bm.convertResult(st);
            }
        }
        CalculationResult IModel.CalculateFormIndex()
        {
            return bm.convertResult(bm.CalculateFormIndex(RotaryMode));
        }
    }
}
