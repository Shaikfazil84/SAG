using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenericBHAModel;

namespace Sperry.Geometry.Models
{
    public class DrillStringData
    {
        public string ErrorMessage { get; set; }
        //public bool ContainsMotor { get; set; }
        //public bool ContainsEZPilot { get; set; }
        public bool ContainsBit { get; set; }
        public double BitSize { get; set; }
        public double BitTfa { get; set; }
        public double BitLength { get; set; }
        public string BitModel { get; set; }
        public string BitSerialNum { get; set; }
        public int BitBladeCount { get; set; }
        public double CasingLength { get; set; }
        public double RiserLength { get; set; }
        public bool Successful { get; set; }
        public List<BHABaseComponent> BaseComponents { get; set; }
        public List<BHABaseComponent> ConvertComponents { get; set; }
        public string DataIncorrectError { get; set; }
        public string DataIncorrectWarning { get; set; }
        public List<string> ComponentNames { get; set; }



        public BHAToolType StringType { get; set; }

        public List<HoleConfigData> BoreHoleList { get; set; }

        public DrillStringData()
        {
            DataIncorrectError = string.Empty;
            DataIncorrectWarning = string.Empty;
            ErrorMessage = string.Empty;
            Successful = false;
            ContainsBit = false;
            ComponentNames = new List<string>();
            BaseComponents = new List<BHABaseComponent>();
            ConvertComponents = new List<BHABaseComponent>();

            StringType = BHAToolType.Rotary;

            BoreHoleList = new List<HoleConfigData>();
        }

        private int findCollar(int indexStabilizer)
        {
            int iCollar = -1;
            double posStabilizer = BaseComponents[indexStabilizer].Position + 
                BaseComponents[indexStabilizer].Length / 2; //Search By Middle Point!! Min 10/26

            for (int i = 0; i < ConvertComponents.Count; i++ )
            {
                double cPosition = ConvertComponents[i].Position;
                double cLength = ConvertComponents[i].Length;
                double cRange = cPosition + cLength;

                if ((posStabilizer >= cPosition) && (Math.Round(posStabilizer,2) <= Math.Round(cRange,2)))
                {
                    iCollar = i;
                    break;
                }
            }
            return iCollar;
        }

        private void addStabilizer(int indexStabilizer, int indexCollar, int blade)
        {
            double posStabilizer = BaseComponents[indexStabilizer].Position;
            double lenStabilizer = BaseComponents[indexStabilizer].Length;
            double posCollar = ConvertComponents[indexCollar].Position;
            double lenCollar = ConvertComponents[indexCollar].Length;

            BHABaseComponent aComponent = new BHABaseComponent();
            BHABaseComponent bComponent = new BHABaseComponent();
            BHABaseComponent cComponent = new BHABaseComponent();

            //handle the stabilizer length is 0 case, or the same length of the collar
            if ((lenStabilizer == 0.0) || Math.Round(lenStabilizer,3) == Math.Round(lenCollar,3))
            {
                lenStabilizer = lenCollar;
                aComponent.ComponentClass = ConvertComponents[indexCollar].ComponentClass;
                aComponent.ComponentType = BhaComponentBaseType.StabilizeCollar;
                aComponent.Blade = blade;
                aComponent.Position = ConvertComponents[indexCollar].Position;
                aComponent.Length = lenStabilizer / 2.0;
                aComponent.Density = ConvertComponents[indexCollar].Density;
                aComponent.EBStress = ConvertComponents[indexCollar].EBStress;
                aComponent.YoungsModulus = ConvertComponents[indexCollar].YoungsModulus;
                aComponent.Name = ConvertComponents[indexCollar].Name;
                aComponent.NonMagnetic = ConvertComponents[indexCollar].NonMagnetic;
                aComponent.Pad = ConvertComponents[indexCollar].Pad;
                if (BaseComponents[indexStabilizer].Param0 == 0.0)
                    aComponent.Param0 = ConvertComponents[indexCollar].Param0;
                else
                    aComponent.Param0 = BaseComponents[indexStabilizer].Param0;

                aComponent.ID = ConvertComponents[indexCollar].ID;
                aComponent.Weight = ConvertComponents[indexCollar].Weight;

                ConvertComponents[indexCollar].ComponentType = BhaComponentBaseType.Collar;
                ConvertComponents[indexCollar].Position = aComponent.Position + aComponent.Length;
                ConvertComponents[indexCollar].Length = lenStabilizer / 2.0;
                if (BaseComponents[indexStabilizer].Param0 == 0.0)
                    ConvertComponents[indexCollar].Param0 = ConvertComponents[indexCollar].Param0;
                else
                    ConvertComponents[indexCollar].Param0 = BaseComponents[indexStabilizer].Param0;

                ConvertComponents.Insert(indexCollar, aComponent);
            }
            else
            {
                // if the length of stabilizer is smaller than the collar
                aComponent.ComponentClass = ConvertComponents[indexCollar].ComponentClass;
                aComponent.ComponentType = ConvertComponents[indexCollar].ComponentType;
                aComponent.Blade = blade;
                aComponent.Position = ConvertComponents[indexCollar].Position;
                aComponent.Length = posStabilizer - lenStabilizer / 2.0 - posCollar;
                if (aComponent.Length < 0) aComponent.Length = 0;
                aComponent.Density = ConvertComponents[indexCollar].Density;
                aComponent.EBStress = ConvertComponents[indexCollar].EBStress;
                aComponent.YoungsModulus = ConvertComponents[indexCollar].YoungsModulus;
                aComponent.Name = ConvertComponents[indexCollar].Name;
                aComponent.NonMagnetic = ConvertComponents[indexCollar].NonMagnetic;
                aComponent.Pad = ConvertComponents[indexCollar].Pad;
                aComponent.Param0 = ConvertComponents[indexCollar].Param0;
                aComponent.ID = ConvertComponents[indexCollar].ID;
                aComponent.Weight = ConvertComponents[indexCollar].Weight;

                bComponent.ComponentClass = ConvertComponents[indexCollar].ComponentClass;
                bComponent.ComponentType = BhaComponentBaseType.StabilizeCollar;
                bComponent.Blade = blade;
                bComponent.Position = aComponent.Position + aComponent.Length;
                bComponent.Length = lenStabilizer / 2.0;
                bComponent.Density = ConvertComponents[indexCollar].Density;
                bComponent.EBStress = ConvertComponents[indexCollar].EBStress;
                bComponent.YoungsModulus = ConvertComponents[indexCollar].YoungsModulus;
                bComponent.Name = ConvertComponents[indexCollar].Name;
                bComponent.NonMagnetic = ConvertComponents[indexCollar].NonMagnetic;
                bComponent.Pad = ConvertComponents[indexCollar].Pad;
                if (BaseComponents[indexStabilizer].Param0 == 0.0)
                    bComponent.Param0 = ConvertComponents[indexCollar].Param0;
                else
                    bComponent.Param0 = BaseComponents[indexStabilizer].Param0;
                bComponent.ID = ConvertComponents[indexCollar].ID;
                bComponent.Weight = ConvertComponents[indexCollar].Weight;

                cComponent.ComponentClass = ConvertComponents[indexCollar].ComponentClass;
                cComponent.ComponentType = BhaComponentBaseType.Collar;
                cComponent.Position = bComponent.Position + bComponent.Length;
                cComponent.Length = lenStabilizer / 2.0;
                cComponent.Density = ConvertComponents[indexCollar].Density;
                cComponent.EBStress = ConvertComponents[indexCollar].EBStress;
                cComponent.YoungsModulus = ConvertComponents[indexCollar].YoungsModulus;
                cComponent.Name = ConvertComponents[indexCollar].Name;
                cComponent.NonMagnetic = ConvertComponents[indexCollar].NonMagnetic;
                cComponent.Pad = ConvertComponents[indexCollar].Pad;
                if (BaseComponents[indexStabilizer].Param0 == 0.0)
                    cComponent.Param0 = ConvertComponents[indexCollar].Param0;
                else
                    cComponent.Param0 = BaseComponents[indexStabilizer].Param0;
                cComponent.ID = ConvertComponents[indexCollar].ID;
                cComponent.Weight = ConvertComponents[indexCollar].Weight;

                ConvertComponents[indexCollar].Position = cComponent.Position + cComponent.Length;
                ConvertComponents[indexCollar].Length = lenCollar - aComponent.Length - bComponent.Length - cComponent.Length;

                int newPos = indexCollar;
                ConvertComponents.Insert(indexCollar, cComponent);
                ConvertComponents.Insert(indexCollar, bComponent);
                newPos += 2;
                if (aComponent.Length > 0)
                {
                    ConvertComponents.Insert(indexCollar, aComponent);
                    newPos++;
                }

                if (ConvertComponents[newPos].Length <= 0.0)
                    ConvertComponents.Remove(ConvertComponents[newPos]);

            }
        }
        private void insertStabilizer()
        {
            int NumComponents = BaseComponents.Count;
            for (int i = 0; i < NumComponents; i++)
            {
                int iCollar = -1;  
                if (BaseComponents[i].ComponentType == BhaComponentBaseType.Stabilizer)
                {
                    iCollar = findCollar(i);
                    if (iCollar >= 0)
                    {
                        addStabilizer(i, iCollar, BaseComponents[i].Blade);
                    }
                }
            }
        }
        private void insertCollars()
        {

            for (int i = 0; i < BaseComponents.Count; i++)
            {
                //BHABaseComponent aComponent = new BHABaseComponent();
                if (BaseComponents[i].ComponentType != BhaComponentBaseType.Stabilizer)
                {
                    var aComponent = new BHABaseComponent()
                    {
                        ComponentClass = BaseComponents[i].ComponentClass,
                        ComponentType = BaseComponents[i].ComponentType,
                        Position = BaseComponents[i].Position,
                        Length = BaseComponents[i].Length,
                        Density = BaseComponents[i].Density,
                        EBStress = BaseComponents[i].EBStress,
                        YoungsModulus = BaseComponents[i].YoungsModulus,
                        Name = BaseComponents[i].Name,
                        NonMagnetic = BaseComponents[i].NonMagnetic,
                        Pad = BaseComponents[i].Pad,
                        Param0 = BaseComponents[i].Param0,
                        ID = BaseComponents[i].ID,
                        Weight = BaseComponents[i].Weight,
                    };
                    if (i == 0 && BoreHoleList.Count > 0)
                    {
                        aComponent.Param0 = BoreHoleList[0].gauge;
                    }

                    ConvertComponents.Add(aComponent);
                    //ConvertComponents.Insert(indexC, aComponent);
                    //indexC++;
                }
            }
        }

        public List<BHABaseComponent> GetDDEComponents()
        {
            if (ConvertComponents.Count == 0)
            {
                ConvertComponents.Clear();
                int NumComponents = BaseComponents.Count;
                BhaComponentBaseType cType = BhaComponentBaseType.Collar;

                // find the non stabilizer sections, and insert into ConvertComponents
                insertCollars();

                // for each stabilizer, put it into ConvertComponents
                insertStabilizer();
            }
            return ConvertComponents;
        }

        public void ClearDDEComponents()
        {
            ConvertComponents.Clear();
        }
        
    }

}
