using System.Collections;

namespace Icarus
{
    public class clsSfe
    {

        // ----- Flag:
        // Bit 0:
        // Bit 1:
        // Bit 2:
        // Bit 3:
        // Bit 4:
        // Bit 5:
        // Bit 6:
        // Bit 7:
        public int Flag;

        public double dGxAve;
        public double dGyAve;
        public double dGzAve;
        public double sGxAve;
        public double sGyAve;
        public double dGxAvex;
        public double dGyAvex;
        public double dGzAvex;
        public double sGxAvex;
        public double sGyAvex;
        public double GtAve;

        public double dGxStd;
        public double dGyStd;
        public double dGzStd;
        public double sGxStd;
        public double sGyStd;
        public double dGxStdx;
        public double dGyStdx;
        public double dGzStdx;
        public double sGxStdx;
        public double sGyStdx;
        public double GtStd;

    }

    public class clsSfeData
    {

        // ----- Flag:
        // Bit 0: True = Valid Survey, False = Invalid Survey (Colour line Yellow)
        // Bit 1: True =
        // Bit 2: True =
        // Bit 3: True =
        // Bit 4: True =
        // Bit 5: True =
        // Bit 6: True =
        // Bit 7: True =
        // Bit 8: True =
        // Bit 9: True =
        // Bit 10: True =

        public int Flag;
        public double Depth;
        public double dGx;
        public double dGy;
        public double dGz;
        public double sGx;
        public double sGy;

        public double dGxAcc;
        public double dGyAcc;
        public double dGzAcc;
        public double sGxAcc;
        public double sGyAcc;

        public double Gx;
        public double Gy;
        public double Gz;

        public double Inc;
        public double Hsd;
        public double Gt;

        public double dGxMax;
        public double dGxMin;
        public double dGyMax;
        public double dGyMin;

        public double sGxMax;
        public double sGxMin;
        public double sGyMax;
        public double sGyMin;

        public clsSfeData(int Flag, double Depth, double dGx, double dGy, double dGz, double sGx, double sGy, double dGxAcc, double dGyAcc, double dGzAcc, double sGxAcc, double sGyAcc, double Gx, double Gy, double Gz, double Inc, double Hsd, double Gt, double dGxMax, double dGxMin, double dGyMax, double dGyMin, double sGxMax, double sGxMin, double sGyMax, double sGyMin)
























        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dGx = dGx;
            this.dGy = dGy;
            this.dGz = dGz;
            this.sGx = sGx;
            this.sGy = sGy;

            this.dGxAcc = dGxAcc;
            this.dGyAcc = dGyAcc;
            this.dGzAcc = dGzAcc;
            this.sGxAcc = sGxAcc;
            this.sGyAcc = sGyAcc;

            this.Gx = Gx;
            this.Gy = Gy;
            this.Gz = Gz;

            this.Inc = Inc;
            this.Hsd = Hsd;
            this.Gt = Gt;

            this.dGxMax = dGxMax;
            this.dGxMin = dGxMin;
            this.dGyMax = dGyMax;
            this.dGyMin = dGyMin;

            this.sGxMax = sGxMax;
            this.sGxMin = sGxMin;
            this.sGyMax = sGyMax;
            this.sGyMin = sGyMin;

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