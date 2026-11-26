using System;
using System.Reflection;

namespace Sperry.Geometry.Models
{
    public class BHABaseComponent
    {
        public string Name { get; set; }
        public bool NonMagnetic { get; set; }
        public double Position { get; set; }//; = double.MaxValue;
        public double Weight { get; set; }
        public double Length { get; set; }//= 0.0;
        public double Param0 { get; set; }//= 0.0;      Gauge/Collar OD/Bend Angle 
        public double ID { get; set; }//= 0.0;
        public double EBStress { get; set; }
        public int Blade { get; set; }//= 0.0;
        public BhaComponentBaseType ComponentType { get; set; }   //0: Stabilizer, 1: Collar 2: Bend

        public double YoungsModulus { get; set; }

        public BhaClass ComponentClass { get; set; }   //0: Stabilizer, 1: Collar 2: Bend
        public bool Pad { get; set; }
        public double Density { get; set; }

        public bool IsComplex { get; set; }
        public bool IsBitSleeve { get; set; }

        public BHABaseComponent()
        {
            Position = double.MaxValue;
            Param0 = 0.0;
            ID = 0.0;
            Length = 0.0;
            IsComplex = false;
            IsBitSleeve = false;

            ComponentClass = BhaClass.MWD;
            ComponentType = BhaComponentBaseType.Collar;
        }

        public static BHABaseComponent Copy(BHABaseComponent baseComp)
        {
            if (baseComp == null)
                return null;

            return (BHABaseComponent)Process(baseComp);
        }

        static object Process(object obj)
        {
            if (obj == null)
                return null;
            Type type = obj.GetType();
            if (type.IsValueType || type == typeof(string))
            {
                return obj;
            }
            else if (type.IsClass)
            {
                object toret = Activator.CreateInstance(obj.GetType());
                FieldInfo[] fields = type.GetFields(BindingFlags.Public |
                            BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (FieldInfo field in fields)
                {
                    object fieldValue = field.GetValue(obj);
                    if (fieldValue == null)
                        continue;
                    field.SetValue(toret, Process(fieldValue));
                }
                return toret;
            }
            else
                throw new ArgumentException("Unknown type");
        }

    }
}
