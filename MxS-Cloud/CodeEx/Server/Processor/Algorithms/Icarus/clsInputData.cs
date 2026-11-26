using System;
using System.Collections;

namespace Icarus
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

        public clsInputData(int Flag, DateTime DateTime, double Depth, double Gx, double Gy, double Gz)




        {

            this.Flag = Flag;
            this.DateTime = DateTime;
            this.Depth = Depth;
            this.Gx = Gx;
            this.Gy = Gy;
            this.Gz = Gz;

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