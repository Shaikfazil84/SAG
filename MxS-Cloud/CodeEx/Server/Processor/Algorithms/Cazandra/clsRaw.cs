using System.Collections;

namespace Cazandra
{
    public class clsRaw
    {

        // ----- Raw.Flag
        // Bit 0: Not used
        // Bit 1: True = If SCC Azimuth forced to Northern quadrant
        // Bit 2: True = If SCC Azimuth forced to Southern quadrant
        // Bit 3: Not used
        // Bit 4: True = Force SCC Quadrant to minimum difference from LCC
        // Bit 5: True = If SCC Azimuth forced to Northern quadrant
        // Bit 6: True = If SCC Azimuth forced to Southern quadrant
        // Bit 7: Not used
        // Bit 8: Not used
        // Bit 9: Not used

        public int Flag;

        public double GtAve;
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

        public double GtStd;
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

    public class clsRawData
    {

        // ----- RawData(nElement).Flag
        // Bit 0: True = If Valid Survey
        // Bit 1: True = If RawData(nRowGD).HsSpread < dMinSpread Then
        // Bit 2: Not Used
        // Bit 3: Not Used
        // Bit 4: True = If Abs(denom) < 0.01
        // Bit 5: True = If RawData(nElement).Gt > 1.05 Or RawData(nElement).Gt < 0.95
        // Bit 6: True = If Not mbIfrData orAbs(Sin(RawData(nElement).Inclination) * Sin(RawData(nElement).AzLcMAv)) < 0.25
        // Bit 7: True = If RawData(nElement).dDip > ddDipMax Or RawData(nElement).dDip < ddDipMin Then
        // Bit 8: True = If RawData(nElement).AzSc forced to other than calculated quadrant

        public int Flag;
        public double Depth;

        public double Gx;
        public double Gy;
        public double Gz;

        public double Bx;
        public double By;
        public double Bz;

        public double dBzSc;
        public double dBzMAv;
        public double Inclination;
        public double Highside;
        public double HsSpread;
        public double AzSc;
        public double AzLc;
        public double AzLcMAv;
        public double AzScTrue;
        public double AzLcTrue;
        public double AzLcMavTrue;
        public double Gt;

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
        public double BGmMav;

        public double Sxy;
        public double SxyMav;

        public clsRawData(int Flag, double Depth, double Gx, double Gy, double Gz, double Bx, double By, double Bz, double dBzSc, double dBzMAv, double Inclination, double Highside, double HsSpread, double AzSc, double AzLc, double AzLcMAv, double AzScTrue, double AzLcTrue, double AzLcMavTrue, double Gt, double Bc, double Dipc, double BcMav, double DipcMav, double dB, double dDip, double BtDip, double dBMav, double dDipMav, double BtDipMav, double BGmMav, double Sxy, double SxyMav)































        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.Gx = Gx;
            this.Gy = Gy;
            this.Gz = Gz;
            this.Bx = Bx;
            this.By = By;
            this.Bz = Bz;
            this.dBzSc = dBzSc;
            this.dBzMAv = dBzMAv;
            this.Inclination = Inclination;
            this.Highside = Highside;
            this.HsSpread = HsSpread;
            this.AzSc = AzSc;
            this.AzLc = AzLc;
            this.AzLcMAv = AzLcMAv;
            this.AzScTrue = AzScTrue;
            this.AzLcTrue = AzLcTrue;
            this.AzLcMavTrue = AzLcMavTrue;
            this.Gt = Gt;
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
            this.BGmMav = BGmMav;
            this.Sxy = Sxy;
            this.SxyMav = SxyMav;

        }

    }


    public class collRawData : CollectionBase
    {

        public void add(clsRawData Item)
        {
            List.Add(Item);
        }

        public clsRawData this[int Index]
        {
            get
            {
                return (clsRawData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}