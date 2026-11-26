using System.Collections;

namespace Icarus
{
    public class clsTfc
    {

        // ----- Flag:
        // Bit 0:
        // Bit 1: True = (Tfc.dBxStdx >= Abs(Tfc.dBxAvex)) Or (NdBx_Valid_TFC <= 1) (Colour Tan)
        // Bit 2: True = (Tfc.dByStdx >= Abs(Tfc.dByAvex)) Or (NdBx_Valid_TFC <= 1) (Colour Tan)
        // Bit 3:
        // Bit 4:
        // Bit 5:
        // Bit 6:
        // Bit 7:
        public int Flag;

        public double dGxAve;
        public double dGyAve;
        public double dGzAve;
        public double dGxAvex;
        public double dGyAvex;
        public double dGzAvex;
        public double GtAve;

        public double dGxStd;
        public double dGyStd;
        public double dGzStd;
        public double dGxStdx;
        public double dGyStdx;
        public double dGzStdx;
        public double GtStd;

    }

    public class clsTfcData
    {

        // ----- Flag:
        // Bit 0: True = Valid Survey, False = Invalid Survey (Colour line Yellow)
        // Bit 1: True = dBxAcc * Student_t > Abs(dBx) (Colour Cell Tan)
        // Bit 2: True = dByAcc * Student_t > Abs(dBy) (Colour Cell Tan)
        // Bit 3: True =
        // Bit 4: True = CalcTfcInstSxy Abs(denom) < 0.01
        // Bit 5: True = If CalcTfcBGMis Abs(Sin(RAllInc(RowNum)) * Sin(RAllPsiL(RowNum))) < 0.25
        // Bit 6: True = If CalcTfcBGMis Abs(Sin(RAllInc(RowNum)) * Sin(RAllPsiLMA(RowNum))) < 0.25
        // Bit 7: True =
        // Bit 8: True =
        // Bit 9: True =
        // Bit 10: True =
        public int Flag;

        public double Depth;
        public double dGx;
        public double dGy;
        public double dGz;

        public double dGxAcc;
        public double dGyAcc;
        public double dGzAcc;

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

        public clsTfcData(int Flag, double Depth, double dGx, double dGy, double dGz, double dGxAcc, double dGyAcc, double dGzAcc, double Gx, double Gy, double Gz, double Inc, double Hsd, double Gt, double dGxMax, double dGxMin, double dGyMax, double dGyMin)
















        {

            this.Flag = Flag;

            this.Depth = Depth;
            this.dGx = dGx;
            this.dGy = dGy;
            this.dGz = dGz;

            this.dGxAcc = dGxAcc;
            this.dGyAcc = dGyAcc;
            this.dGzAcc = dGzAcc;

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