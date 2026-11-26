using System.Collections;

namespace Cazandra
{
    public class clsTxy
    {

        // ----- Txy.Flag
        // Bit 0: Not used
        // Bit 1: True - if (Txy.dBxStdx >= Abs(Txy.dBxAvex)) Or (mnValidTxydBx <= 1) Not used
        // Bit 2: True - if (Txy.dByStdx >= Abs(Txy.dByAvex)) Or (mnValidTxydBy <= 1)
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
        public double KAve;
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
        public double BGmMavAve;
        public double SxyAve;
        public double SxyMavAve;

        public double dBxStd;
        public double dByStd;
        public double KStd;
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
        public double BGmMavStd;
        public double SxyStd;
        public double SxyMavStd;

    }

    public class clsTxyData
    {

        // ----- Flag:
        // Bit 0: True = Valid Survey, False = Invalid Survey (Colour line Yellow)
        // Bit 1: True = If dBxAcc * dStudentT > Abs(dBx)
        // Bit 2: True = If dByAcc * dStudentT > Abs(dBy)
        // Bit 3: Not Used
        // Bit 4: True = If Abs(denom) < 0.01
        // Bit 5: True = If Not mbIfrData
        // Bit 6: True = If Not mbIfrData or CalcTxyBGMis Abs(Sin(RAllInc(RowNum)) * Sin(RAllPsiLMA(RowNum))) < 0.25
        // Bit 7: Not Used
        // Bit 8: True = If TxyData(nElement).AzSc forced to other than calculated quadrant

        public int Flag;
        public double Depth;
        public double dBx;
        public double dBy;
        public double K;

        public double dBxAcc;
        public double dByAcc;
        public double KAcc;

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

        public clsTxyData(int Flag, double Depth, double dBx, double dBy, double K, double dBxAcc, double dByAcc, double KAcc, double dBzSc, double dBzMAv, double AzSc, double AzLc, double AzLcMAv, double AzScTrue, double AzLcTrue, double AzLcMavTrue, double Bc, double Dipc, double BcMav, double DipcMav, double dB, double dDip, double BtDip, double dBMav, double dDipMav, double BtDipMav, double BGm, double BGmMav, double Sxy, double SxyMav, double dBxMax, double dBxMin, double dByMax, double dByMin)
































        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dBx = dBx;
            this.dBy = dBy;
            this.K = K;
            this.dBxAcc = dBxAcc;
            this.dByAcc = dByAcc;
            this.KAcc = KAcc;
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


    public class collTxyData : CollectionBase
    {

        public void add(clsTxyData Item)
        {
            List.Add(Item);
        }

        public clsTxyData this[int Index]
        {
            get
            {
                return (clsTxyData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}