using System.Collections;

namespace Cazandra
{
    public class clsSfe
    {

        // ----- Sfe.Flag
        // Bit 0: Not used
        // Bit 1: True - if (Sfe.dBxStdx >= Abs(Sfe.dBxAvex)) Or (mnValidSfedBx <= 1) Then
        // Bit 2: True - if (Sfe.dByStdx >= Abs(Sfe.dByAvex)) Or (mnValidSfedBy <= 1) Then
        // Bit 3: True - if (Sfe.SxStdx >= Abs(Sfe.SxAvex)) Or (mnValidSfeSx <= 1) Then
        // Bit 4: True - if (Sfe.SyStdx >= Abs(Sfe.SyAvex)) Or (mnValidSfeSy <= 1) Then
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
        public double SxAve;
        public double SyAve;
        public double SxAvex;
        public double SyAvex;
        public double BcAve;
        public double DipcAve;
        public double BcMavAve;
        public double DipcMavAve;
        public double dBAve;
        public double BtDipAve;
        public double dDipAve;
        public double dBMavAve;
        public double dDipMavAve;
        public double BtDipMavAve;
        public double BGmAve;
        public double BGmMavAve;

        public double dBxStd;
        public double dByStd;
        public double dBzStd;
        public double dBxStdx;
        public double dByStdx;
        public double SxStd;
        public double SyStd;
        public double SxStdx;
        public double SyStdx;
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

    }

    public class clsSfeData
    {

        // ----- SfeData(nElement).Flag
        // Bit 0: True = If Valid Survey
        // Bit 1: True = If SfeData(nValidElement).dBxAcc * dStudentT > Abs(SfeData(nValidElement).dBx)
        // Bit 2: True = If SfeData(nValidElement).dByAcc * dStudentT > Abs(SfeData(nValidElement).dBy)
        // Bit 3: True = If SfeData(nValidElement).SxAcc * dStudentT > Abs(SfeData(nValidElement).Sx)
        // Bit 4: True = If SfeData(nValidElement).SyAcc * dStudentT > Abs(SfeData(nValidElement).Sy)
        // Bit 5: True = If Not mbIfrData or Abs(Sin(RawData(nElement).Inclination) * Sin(SfeData(nElement).AzLc)) < 0.25
        // Bit 6: True = If Not mbIfrData or Abs(Sin(RawData(nElement).Inclination) * Sin(SfeData(nElement).AzLcMAv)) < 0.25
        // Bit 7: Not Used
        // Bit 8: True = If SfeData(nElement).AzSc forced to other than calculated quadrant

        public int Flag;
        public double Depth;

        public double dBx;
        public double dBy;
        public double dBz;

        public double Sx;
        public double Sy;

        public double dBxAcc;
        public double dByAcc;
        public double dBzAcc;

        public double SxAcc;
        public double SyAcc;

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

        public double dBxMax;
        public double dBxMin;
        public double dByMax;
        public double dByMin;

        public double SxMax;
        public double SxMin;
        public double SyMax;
        public double SyMin;

        public clsSfeData(int Flag, double Depth, double dBx, double dBy, double dBz, double Sx, double Sy, double dBxAcc, double dByAcc, double dBzAcc, double SxAcc, double SyAcc, double dBzSc, double dBzMAv, double AzSc, double AzLc, double AzLcMAv, double AzScTrue, double AzLcTrue, double AzLcMavTrue, double Bc, double Dipc, double BcMav, double DipcMav, double dB, double dDip, double BtDip, double dBMav, double dDipMav, double BtDipMav, double BGm, double BGmMav, double dBxMax, double dBxMin, double dByMax, double dByMin, double SxMax, double SxMin, double SyMax, double SyMin)






































        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dBx = dBx;
            this.dBy = dBy;
            this.dBz = dBz;

            this.Sx = Sx;
            this.Sy = Sy;

            this.dBxAcc = dBxAcc;
            this.dByAcc = dByAcc;
            this.dBzAcc = dBzAcc;

            this.SxAcc = SxAcc;
            this.SyAcc = SyAcc;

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

            this.dBxMax = dBxMax;
            this.dBxMin = dBxMin;
            this.dByMax = dByMax;
            this.dByMin = dByMin;

            this.SxMax = SxMax;
            this.SxMin = SxMin;
            this.SyMax = SyMax;
            this.SyMin = SyMin;

        }

    }


    public class collSfeData : CollectionBase
    {

        public void add(clsSfeData Item)
        {
            List.Add(Item);
        }

        public clsSfeData this[int Index]
        {
            get
            {
                return (clsSfeData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}