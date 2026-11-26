using System.Collections;

namespace Cazandra
{
    public class clsCentres
    {

        // ----- Raw.Flag
        // Bit 0: Not used
        // Bit 1: Not used
        // Bit 2: Not used
        // Bit 3: Not used
        // Bit 4: Not used
        // Bit 5: Not used
        // Bit 6: Not used
        // Bit 7: Not used
        // Bit 8: Not used
        // Bit 9: Not used

        public int Flag;
        public double Depth;
        public double dX;
        public double dY;
        public double MisAng;
        public double Dirn;
        public double CorrelC;
        public double FStat;
        public double FCrit;

        public clsCentres(int Flag, double Depth, double dX, double dY, double MisAng, double Dirn, double CorrelC, double FStat, double FCrit)







        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.dX = dX;
            this.dY = dY;
            this.MisAng = MisAng;
            this.Dirn = Dirn;
            this.CorrelC = CorrelC;
            this.FStat = FStat;
            this.FCrit = FCrit;

        }

    }


    public class collCentres : CollectionBase
    {

        public void add(clsCentres Item)
        {
            List.Add(Item);
        }

        public clsCentres this[int Index]
        {
            get
            {
                return (clsCentres)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }

    public class clsCentreData
    {

        // ----- RawData(nElement).Flag
        // Bit 0: Not Used
        // Bit 1: Not Used
        // Bit 2: Not Used
        // Bit 3: Not Used
        // Bit 4: Not Used
        // Bit 5: Not Used
        // Bit 6: Not Used
        // Bit 7: Not Used
        // Bit 8: Not Used

        public int Flag;
        public double Depth;
        public double Bx;
        public double By;
        public double Bz;
        public double Fld;
        public double Fld2;
        public double Tfc;
        public double Inc;
        public double dX;
        public double dY;
        public double MisAng;
        public double MisDir;
        public double BxCor;
        public double ByCor;
        public double BzCor;
        public double FldCor;
        public double TfcCor;
        public double IncCor;

        public clsCentreData(int Flag, double Depth, double Bx, double By, double Bz, double Fld, double Fld2, double Tfc, double Inc, double dX, double dY, double MisAng, double MisDir, double BxCor, double ByCor, double BzCor, double FldCor, double TfcCor, double IncCor)

















        {

            this.Flag = Flag;
            this.Depth = Depth;
            this.Bx = Bx;
            this.By = By;
            this.Bz = Bz;
            this.Fld = Fld;
            this.Fld2 = Fld2;
            this.Tfc = Tfc;
            this.Inc = Inc;
            this.dX = dX;
            this.dY = dY;
            this.MisAng = MisAng;
            this.MisDir = MisDir;
            this.BxCor = BxCor;
            this.ByCor = ByCor;
            this.BzCor = BzCor;
            this.FldCor = FldCor;
            this.TfcCor = TfcCor;
            this.IncCor = IncCor;

        }

    }


    public class collCentreData : CollectionBase
    {

        public void Add(clsCentreData Item)
        {
            List.Add(Item);
        }

        public clsCentreData this[int Index]
        {
            get
            {
                return (clsCentreData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}