using System.Collections;

namespace Icarus
{
    public class clsRaw
    {

        // ----- Flag:
        // Bit 0: True =
        // Bit 1: True =
        // Bit 2: True =
        // Bit 3: True =
        // Bit 4: True =
        // Bit 5: True =
        // Bit 6: True =
        // Bit 7: True =

        public int Flag;

        public double GtmAve;
        public double GtmStd;

    }

    public class clsRawData
    {

        // ----- Flag:
        // Bit 0: True = Valid Survey, False = Invalid Survey
        // Bit 1: True = HS Spread < .5 degrees
        // Bit 2: True = Highside spread is too small
        // Bit 3: True = CalcRawBGMis Abs(denom) < 0.25
        // Bit 4: True = CalcRawInstSxy Abs(denom) < 0.01
        // Bit 5: True = If RawData(nElement).Gt > 1.05 Or RawData(nElement).Gt < 0.95
        // Bit 6: True = If RawData(nElement).dB is outside +/- 3 SD of Raw.dBAve
        // Bit 7: True = If RawData(nElement).dDip is outside +/- 3 SD of Raw.dDipAve
        // Bit 8: True =
        // Bit 9: True =
        // Bit 10: True =

        public int Flag;
        public double Depth;
        public double Gx;
        public double Gy;
        public double Gz;
        public double Gte;
        public double Inc;
        public double Hsd;
        public double HsdSpread;
        public double Gtm;
        public double GxyInc;
        public double GzInc;

        public clsRawData(int Flag, double Depth, double Gx, double Gy, double Gz, double Gte, double Inc, double Hsd, double HsdSpread, double Gtm, double GxyInc, double GzInc)










        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.Gx = Gx;
            this.Gy = Gy;
            this.Gz = Gz;
            this.Gte = Gte;
            this.Inc = Inc;
            this.Hsd = Hsd;
            this.HsdSpread = HsdSpread;
            this.Gtm = Gtm;
            this.GxyInc = GxyInc;
            this.GzInc = GzInc;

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