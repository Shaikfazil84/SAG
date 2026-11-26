using System;
using System.Collections;

namespace Cazandra
{
    public class clsInputData
    {

        // ----- Flag:
        // Bit 0: True = Valid Survey, False = Invalid Survey
        // Bit 1: True =
        // Bit 2: True =
        // Bit 3: True =
        // Bit 4: True =
        // Bit 5: True =
        // Bit 6: True =

        public int Flag;
        public DateTime DateTime;
        public double Depth;
        public double Gx;
        public double Gy;
        public double Gz;
        public double Bx;
        public double By;
        public double Bz;
        public double Dipe;
        public double Be;
        public double Decle;

        public clsInputData(int Flag, DateTime DateTime, double Depth, double Gx, double Gy, double Gz, double Bx, double By, double Bz, double Dipe, double Be, double Decle)










        {

            this.Flag = Flag;
            this.DateTime = DateTime;
            this.Depth = Depth;
            this.Gx = Gx;
            this.Gy = Gy;
            this.Gz = Gz;
            this.Bx = Bx;
            this.By = By;
            this.Bz = Bz;
            this.Dipe = Dipe;
            this.Be = Be;
            this.Decle = Decle;

        }

    }


    public class collInputData : CollectionBase
    {

        public void add(clsInputData Item)
        {
            List.Add(Item);
        }

        public clsInputData this[int Index]
        {
            get
            {
                return (clsInputData)List[Index];
            }
            set
            {
                List[Index] = value;
            }
        }

    }
}