using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    public class VPilotModel : IModel
    {
        private ComplexModel bm;
        
        /// <summary>
        /// The position of the V-Pilot retractable pad. (ft)
        /// </summary>
        public double PadPosition { get; set; }
        /// <summary>
        /// The max extension allowed for the pad. (in)
        /// </summary>
        public double MaxPadExtension { get; set; }
        /// <summary>
        /// The max side force allowed on the pad. (lb)
        /// </summary>
        public double MaxPadForce { get; set; }
        /// <summary>
        /// Gets the actual pad extension after running a calculation. (in)
        /// </summary>
        public double ActualPadExtension { get; internal set; }

        internal VPilotModel(ComplexModel bm)
        {
            this.bm = bm;

            PadPosition = ComplexModel.INVALID;
            MaxPadExtension = 0.74;
            MaxPadForce = 8000;
            ActualPadExtension = ComplexModel.INVALID;
        }

        CalculationResult IModel.CalculateForce()
        {
            if (GetVPilotPad() == null)
            {
                return CalculationResult.Error;
            }

            CalculationStatus st = CalculationStatus.CALC_ERR;

            double od = bm.GetDrillCollarAt(PadPosition).OD * 12;
            double hs = bm.GetHoleSize(PadPosition) * 12;

            double origMax = MaxPadExtension;
            if (MaxPadExtension + od > hs)
                MaxPadExtension = hs - od;

            double original_pad = GetVPilotPad().gauge * 12;
            double step = (MaxPadExtension - original_pad) / 10;
            double dls_temp = bm.DoglegSeverity;
            int count = 1;
            st = CalcVPilotForce();

            while (st == CalculationStatus.CALC_ERR)
            {
                bm.RestoreBHAConfig();
                GetVPilotPad().gauge = (original_pad + step * count) / 12.0;
                bm.DoglegSeverity = dls_temp;
                bm.SaveBHAConfig();
                st = CalcVPilotForce();
                count++;
                if (count == 11)
                    break;
            }

            MaxPadExtension = origMax;

            return bm.convertResult(st);
        }
        CalculationResult IModel.CalculateEqRate()
        {
            double od = bm.GetDrillCollar(bm.GetDrillCollarIndexAt(PadPosition)).OD * 12;
            double hs = bm.GetHoleSize(PadPosition) * 12;

            double origMax = MaxPadExtension;
            if (MaxPadExtension + od > hs)
                MaxPadExtension = hs - od;

            CalculationStatus st = CalculationStatus.CALC_ERR;

            if (bm.NumStab > 1)
            {
                bm.RestoreBHAConfig();
                st = CalcVPilotEqRate_Easy(false);
            }

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                bm.RestoreBHAConfig();

                st = CalcVPilotEqRate_Easy(true);

                if (bm.UseWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    bm.RestoreBHAConfig();
                    bm.SimplifyUpperCollars();
                    st = CalcVPilotEqRate_Easy(true);
                }
            }

            MaxPadExtension = origMax;

            return bm.convertResult(st);
        }
        CalculationResult IModel.CalculateFormIndex()
        {
            double od = bm.GetDrillCollar(bm.GetDrillCollarIndexAt(PadPosition)).OD * 12;
            double hs = bm.GetHoleSize(PadPosition) * 12;

            double origMax = MaxPadExtension;
            if (MaxPadExtension + od > hs)
                MaxPadExtension = hs - od;

            CalculationStatus st = CalculationStatus.CALC_ERR;

            if (bm.NumStab > 1)
            {
                st = CalcVPilotFormationIndex(false);
            }

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                bm.RestoreBHAConfig();
                st = CalcVPilotFormationIndex(true);

                if (bm.UseWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    bm.RestoreBHAConfig();
                    bm.SimplifyUpperCollars();
                    st = CalcVPilotFormationIndex(true);
                }
            }

            MaxPadExtension = origMax;

            return bm.convertResult(st);
        }

        private CalculationStatus CalcVPilotForce()
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            if (bm.NumStab > 1)
            {
                st = CalcVPilotForce(false);
            }

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                bm.RestoreBHAConfig();
                st = CalcVPilotForce(true);

                if (bm.UseWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    bm.RestoreBHAConfig();
                    bm.SimplifyUpperCollars();
                    st = CalcVPilotForce(true);
                }
            }

            return st;
        }
        private CalculationStatus CalcVPilotForce(bool extendedMode)
        {
            if (GetVPilotPad() == null)
            {
                return CalculationStatus.CALC_ERR;
            }

            CalculationStatus st = CalculationStatus.CALC_ERR;

            ArrayList orig = bm.GetOrigConfig();

            double initialGauge = GetVPilotPad().gauge;
            st = bm.CalculateForce(extendedMode);

            if (MaxPadExtension <= initialGauge)
            {
                ActualPadExtension = initialGauge * 12.0;
            }
            else
            {
                try
                {
                    if (st == CalculationStatus.CALC_ERR)
                    {
                        ActualPadExtension = initialGauge * 12.0;
                    }
                    else
                    {
                        Stabilizer stb = GetVPilotPad();

                        if (stb != null && (Math.Abs(stb.force) > MaxPadForce))
                        {
                            ActualPadExtension = initialGauge * 12.0;
                        }
                        else
                        {
                            int count = 1;
                            double left = initialGauge * 12.0;
                            double right = MaxPadExtension;
                            double media = right;

                            while (stb == null ||
                                ((Math.Abs(stb.force) - MaxPadForce) > 0 || (Math.Abs(stb.force) - MaxPadForce) < -5 && st != CalculationStatus.CALC_ERR))
                            {
                                if (count > 50)
                                    break;

                                bm.RestoreBHAConfig();
                                GetVPilotPad().gauge = media / 12.0;
                                ActualPadExtension = media;
                                bm.SaveBHAConfig();
                                st = bm.CalculateForce(extendedMode);
                                stb = GetVPilotPad();

                                if (stb != null)
                                {
                                    if (Math.Abs(stb.force) > MaxPadForce)
                                    {
                                        right = media;
                                        media = (left + right) / 2.0;
                                    }
                                    else if (count == 1)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        left = media;
                                        media = (left + right) / 2.0;
                                    }
                                }
                                else
                                {
                                    left = media;
                                    media = (left + right) / 2.0;
                                    if (count == 1)
                                        break;
                                }
                                count++;
                            }
                            if (st != CalculationStatus.CALC_ERR)
                            {
                                bm.RestoreBHAConfig();
                                GetVPilotPad().gauge = ActualPadExtension / 12.0;
                                st = bm.CalculateForce(extendedMode);
                            }
                        }
                    }
                }
                catch
                {
                    bm.SetOrigConfig(orig);

                    return CalculationStatus.CALC_ERR;
                }
            }

            bm.SetOrigConfig(orig);

            return st;
        }
        private CalculationStatus CalcVPilotEqRate_Easy(bool extendedMode)
        {
            double force_precision = 5;

            if (GetVPilotPad() == null)
            {
                return CalculationStatus.CALC_ERR ;
            }

            CalculationStatus st = CalculationStatus.CALC_ERR;

            ArrayList orig = bm.GetOrigConfig();

            double initialGauge = GetVPilotPad().gauge;
            st  = bm.CalculateEqRate(extendedMode);

            if (MaxPadExtension <= initialGauge)
            {
                ActualPadExtension = initialGauge * 12.0;
            }
            else
            {
                try
                {
                    if (st == CalculationStatus.CALC_ERR)
                    {
                       ActualPadExtension = initialGauge * 12.0;
                    }
                    else
                    {
                        Stabilizer stb = GetVPilotPad();

                        if (stb != null && (Math.Abs(stb.force) > MaxPadForce))
                        {
                           ActualPadExtension = initialGauge * 12.0;
                        }
                        else
                        {
                            int count = 1;
                            double left = initialGauge * 12.0;
                            double right = MaxPadExtension;
                            double media = right;

                            while (stb == null ||
                                ((Math.Abs(stb.force) - MaxPadForce) > 0 || (Math.Abs(stb.force) - MaxPadForce) < -force_precision))// && _model.CalcStatus  != CalculationStatus.CALC_ERR))
                            {
                                if ((st  != CalculationStatus.CALC_ERR && count > 50) || count > 60)
                                    break;

                                bm.RestoreBHAConfig();
                                GetVPilotPad().gauge = media / 12.0;
                                ActualPadExtension = media;
                                bm.SaveBHAConfig();
                                st  = bm.CalculateEqRate(extendedMode);
                                stb = GetVPilotPad();

                                //if (_model.CalcStatus  == CalculationStatus.CALC_ERR)
                                //{
                                //    right = media;
                                //    media = (left + right) / 2.0;
                                //}
                                //else
                                {
                                    if (stb != null)
                                    {
                                        if (Math.Abs(stb.force) > MaxPadForce)
                                        {
                                            right = media;
                                            media = (left + right) / 2.0;
                                        }
                                        else if (count == 1)
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            left = media;
                                            media = (left + right) / 2.0;
                                        }
                                    }
                                    else
                                    {
                                        left = media;
                                        media = (left + right) / 2.0;
                                        if (count == 1)
                                            break;
                                    }
                                }
                                count++;
                            }
                        }
                    }
                }
                catch
                {
                    bm.SetOrigConfig(orig);

                    return CalculationStatus.CALC_ERR;
                }
            }

            bm.SetOrigConfig(orig);

            return st;
        }
        private CalculationStatus CalcVPilotFormationIndex(bool extendedMode)
        {
            double force_precision = 5;
            double pad_precision = 0.001;

            if (GetVPilotPad() == null)
            {
                return CalculationStatus.CALC_ERR;
            }

            CalculationStatus st = CalculationStatus.CALC_ERR;

            double initialGauge = GetVPilotPad().gauge;
            double left = initialGauge * 12.0;
            double right = MaxPadExtension;
            double media = right;
            double actMaxPad = MaxPadExtension;

            GetVPilotPad().gauge = media / 12.0;
            bm.SaveBHAConfig();
            st  = bm.CalculateFormIndex(extendedMode);

            if (st  == CalculationStatus.CALC_ERR)
            {

            }
            else
            {
                Stabilizer stb = GetVPilotPad();
                ActualPadExtension = media;

                bool maxPad = true;

                while ((stb.IsPad() || !maxPad) &&
                    (Math.Abs(stb.force) > MaxPadForce ||
                    (MaxPadForce - Math.Abs(stb.force)) > force_precision))
                {
                    if (ActualPadExtension == actMaxPad
                        && Math.Abs(stb.force) < MaxPadForce)  //max Pad ext.
                        break;

                    bm.RestoreBHAConfig();   //getOriginalBHA(ref _model, true);
                    media = (left + right) / 2.0;
                    GetVPilotPad().gauge = media / 12.0;
                    bm.SaveBHAConfig();

                    st = bm.CalculateFormIndex(extendedMode);

                    if (st == CalculationStatus.CALC_ERR)
                    {
                        return st;
                    }

                    ActualPadExtension = media;
                    stb = GetVPilotPad();

                    maxPad = false;

                    if (!stb.IsPad())
                    {
                        left = media;
                    }
                    else if (Math.Abs(stb.force) < MaxPadForce - force_precision)
                    {
                        left = media;
                    }
                    else
                    {
                        right = media;
                    }

                    if ((right - left) < pad_precision / 20)
                    {
                        media = left;
                        GetVPilotPad().gauge = media / 12.0;
                        bm.SaveBHAConfig();
                        st = bm.CalculateEqRate(extendedMode);
                        break;
                    }
                }
            }

            return st;
        }

        public Stabilizer GetVPilotPad()
        {
            for (int i = 0; i < bm.NumStab; i++)
            {
                Stabilizer stb = bm.GetStablizer(i);
                if (Math.Abs(stb.bitDistance - PadPosition) < 0.001)
                    if (stb.IsPad())
                        return stb;
            }

            return null;
        }
    }
}
