using System.Collections;

namespace Icarus
{
    public class clsTxy
    {

        // ----- Flag:
        // Bit 0:
        // Bit 1: True = (Txy.dBxStdx >= Abs(Txy.dBxAvex)) Or (NdBx_Valid_Txy <= 1) (Colour Tan)
        // Bit 2: True = (Txy.dByStdx >= Abs(Txy.dByAvex)) Or (NdBx_Valid_Txy <= 1) (Colour Tan)
        // Bit 3:
        // Bit 4:
        // Bit 5:
        // Bit 6:
        // Bit 7:

        public int Flag;

        public double dGxAve;
        public double dGyAve;
        public double KAve;
        public double dGxAvex;
        public double dGyAvex;
        // Public KAvex As Double
        public double GtAve;

        public double dGxStd;
        public double dGyStd;
        public double KStd;
        public double dGxStdx;
        public double dGyStdx;
        // Public KStdx As Double
        public double GtStd;

        // Public Data As collTxyData

    }

    public class clsTxyData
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
        public double K;

        public double dGxAcc;
        public double dGyAcc;
        public double KAcc;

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

        public clsTxyData(int Flag, double Depth, double dGx, double dGy, double K, double dGxAcc, double dGyAcc, double KAcc, double Gx, double Gy, double Gz, double Inc, double Hsd, double Gt, double dGxMax, double dGxMin, double dGyMax, double dGyMin)
















        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dGx = dGx;
            this.dGy = dGy;
            this.K = K;

            this.dGxAcc = dGxAcc;
            this.dGyAcc = dGyAcc;
            this.KAcc = KAcc;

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