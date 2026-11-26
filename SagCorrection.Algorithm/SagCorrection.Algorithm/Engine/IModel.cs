using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    public interface IModel
    {
        CalculationResult CalculateForce();
        CalculationResult CalculateEqRate();
        CalculationResult CalculateFormIndex();
    }
}
