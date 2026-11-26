using System.Collections;

namespace Cazandra
{
    public class clsTfc
    {

        // ----- Tfc.Flag
        // Bit 0: Not used
        // Bit 1: True - if (Tfc.dBxStdx >= Abs(Tfc.dBxAvex)) Or (mnValidTfcdBx <= 1) (Colour Tan)
        // Bit 2: True - if (Tfc.dByStdx >= Abs(Tfc.dByAvex)) Or (mnValidTfcdBy <= 1) (Colour Tan)
        // Bit 3: Not used
        // Bit 4: Not used
        // Bit 5: True = If SCC Azimuth forced to Northern quadrant
        // Bit 6: True = If SCC Azimuth forced to Southern quadrant
        // Bit 7: Not used
        // Bit 8: Not used
        // Bit 9: Not used

        public int Flag;

        public double dBxAve;
        public double dByAve;
        public double dBzAve;
        public double dBxAvex;
        public double dByAvex;
        public double BcAve;
        public double DipcAve;
        public double BcMavAve;
        public double DipcMavAve;
        public double dBAve;
        public double dDipAve;
        public double BtDipAve;
        public double dBMavAve;
        public double dDipMavAve;
        public double BtDipMavAve;
        public double BGmAve;
        public double BGmMavAve;
        public double SxyAve;
        public double SxyMavAve;

        public double dBxStd;
        public double dByStd;
        public double dBzStd;
        public double dBxStdx;
        public double dByStdx;
        public double BcStd;
        public double DipcStd;
        public double BcMavStd;
        public double DipcMavStd;
        public double dBStd;
        public double dDipStd;
        public double BtDipStd;
        public double dBMavStd;
        public double dDipMavStd;
        public double BtDipMavStd;
        public double BGmStd;
        public double BGmMavStd;
        public double SxyStd;
        public double SxyMavStd;

        public collTfcData Data;

    }

    public class clsTfcData
    {

        // ----- TfcData(nElement).Flag
        // Bit 0: True = If Valid Survey
        // Bit 1: True = If TfcData(nValidElement).dBxAcc * dStudentT > Abs(TfcData(nValidElement).dBx)
        // Bit 2: True = If TfcData(nValidElement).dByAcc * dStudentT > Abs(TfcData(nValidElement).dBy)
        // Bit 3: Not Used
        // Bit 4: True = If Abs(denom) < 0.01
        // Bit 5: True = If Not mbIfrData or Abs(Sin(RawData(nElement).Inclination) * Sin(TfcData(nElement).AzLc)) < 0.25
        // Bit 6: True = If Not mbIfrData or Abs(Sin(RawData(nElement).Inclination) * Sin(TfcData(nElement).AzLcMAv)) < 0.25
        // Bit 7: Not Used
        // Bit 8: True = If TfcData(nElement).AzSc forced to other than calculated quadrant

        public int Flag;
        public double Depth;
        public double dBx;
        public double dBy;
        public double dBz;

        public double dBxAcc;
        public double dByAcc;
        public double dBzAcc;

        public double dBzSc;
        public double dBzMAv;
        public double AzSc;
        public double AzLc;
        public double AzLcMAv;
        public double AzScTrue;
        public double AzLcTrue;
        public double AzLcMavTrue;

        public double Bc;
        public double Dipc;
        public double BcMav;
        public double DipcMav;
        public double dB;
        public double dDip;
        public double BtDip;
        public double dBMav;
        public double dDipMav;
        public double BtDipMav;
        public double BGm;
        public double BGmMav;

        public double Sxy;
        public double SxyMav;
        public double dBxMax;
        public double dBxMin;
        public double dByMax;
        public double dByMin;

        public clsTfcData(int Flag, double Depth, double dBx, double dBy, double dBz, double dBxAcc, double dByAcc, double dBzAcc, double dBzSc, double dBzMAv, double AzSc, double AzLc, double AzLcMAv, double AzScTrue, double AzLcTrue, double AzLcMavTrue, double Bc, double Dipc, double BcMav, double DipcMav, double dB, double dDip, double BtDip, double dBMav, double dDipMav, double BtDipMav, double BGm, double BGmMav, double Sxy, double SxyMav, double dBxMax, double dBxMin, double dByMax, double dByMin)
































        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dBx = dBx;
            this.dBy = dBy;
            this.dBz = dBz;
            this.dBxAcc = dBxAcc;
            this.dByAcc = dByAcc;
            this.dBzAcc = dBzAcc;
            this.dBzSc = dBzSc;
            this.dBzMAv = dBzMAv;
            this.AzSc = AzSc;
            this.AzLc = AzLc;
            this.AzLcMAv = AzLcMAv;
            this.AzScTrue = AzScTrue;
            this.AzLcTrue = AzLcTrue;
            this.AzLcMavTrue = AzLcMavTrue;
            this.Bc = Bc;
            this.Dipc = Dipc;
            this.BcMav = BcMav;
            this.DipcMav = DipcMav;
            this.dB = dB;
            this.dDip = dDip;
            this.BtDip = BtDip;
            this.dBMav = dBMav;
            this.dDipMav = dDipMav;
            this.BtDipMav = BtDipMav;
            this.BGm = BGm;
            this.BGmMav = BGmMav;
            this.Sxy = Sxy;
            this.SxyMav = SxyMav;
            this.dBxMax = dBxMax;
            this.dBxMin = dBxMin;
            this.dByMax = dByMax;
            this.dByMin = dByMin;

        }

    }


    public class collTfcData : CollectionBase
    {

        public void add(clsTfcData Item)
        {
            List.Add(Item);
        }

        public clsTfcData this[int Index]
        {
            get
            {
                return (clsTfcData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}