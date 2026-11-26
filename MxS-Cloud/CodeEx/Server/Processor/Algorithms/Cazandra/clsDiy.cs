using System.Collections;

namespace Cazandra
{
    public class clsDiy
    {

        // ----- Diy.Flag
        // Bit 0:
        // Bit 1:
        // Bit 2:
        // Bit 3:
        // Bit 4:
        // Bit 5: True = If SCC Azimuth forced to Northern quadrant
        // Bit 6: True = If SCC Azimuth forced to Southern quadrant
        // Bit 7:

        public int Flag;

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

    }

    public class clsDiyData
    {

        // ----- DiyData(nElement).Flag
        // Bit 0: True = If Valid Survey
        // Bit 1: Not Used
        // Bit 2: Not Used
        // Bit 3: Not Used
        // Bit 4: True = If Abs(denom) < 0.01
        // Bit 5: True = If Not mbIfrData or Abs(Sin(RawData(nElement).Inclination) * Sin(DiyData(nElement).AzLc)) < 0.25 Then
        // Bit 6: True = If Not mbIfrData or Abs(Sin(RawData(nElement).Inclination) * Sin(DiyData(nElement).AzLcMAv)) < 0.25 Then
        // Bit 7: Not Used
        // Bit 8: True = If DiyData(nElement).AzSc forced to other than calculated quadrant

        public int Flag;
        public double Depth;
        public double dBx;
        public double dBy;
        public double dBz;
        public double Sx;
        public double Sy;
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

        public clsDiyData(int Flag, double Depth, double dBx, double dBy, double dBz, double Sx, double Sy, double dBzSc, double dBzMAv, double AzSc, double AzLc, double AzLcMAv, double AzScTrue, double AzLcTrue, double AzLcMavTrue, double Bc, double Dipc, double BcMav, double DipcMav, double dB, double dDip, double BtDip, double dBMav, double dDipMav, double BtDipMav, double BGm, double BGmMav, double Sxy, double SxyMav)



























        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dBx = dBx;
            this.dBy = dBy;
            this.dBz = dBz;
            this.Sx = Sx;
            this.Sy = Sy;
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

        }

    }


    public class collDiyData : CollectionBase
    {

        public void add(clsDiyData Item)
        {
            List.Add(Item);
        }

        public clsDiyData this[int Index]
        {
            get
            {
                return (clsDiyData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}