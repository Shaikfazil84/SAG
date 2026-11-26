#region Copyright Halliburton.
//****************************************************************************
//  Filename: UnitInformation.cs
//
//  Copyright 2023 Halliburton.
//  All Rights Reserved.
//
//  Author: Donald C. Asonye.
//  Date: 4/13/2023 03:24:56 PM
//
//  Comments:
// 
//
//****************************************************************************
#endregion

using System.Collections.Concurrent;
using System.Text.Json.Serialization;
using MeasurementClassTable = System.Collections.Concurrent.ConcurrentDictionary<string, Halliburton.Core.Units.Models.MeasurementClassInformation>;
using UnitTypeMeasurmentClassTable = System.Collections.Concurrent.ConcurrentDictionary<string, string>;

namespace Halliburton.Core.Units.Models
{
    /// <summary>
    /// UnitInformation
    /// </summary>
    public class UnitInformation
    {
        /// <summary>
        /// Shhort name.
        /// </summary>
        [JsonPropertyName("shortName")]
        public string ShortName { get; set; } = string.Empty;

        /// <summary>
        /// Long name.
        /// </summary>
        [JsonPropertyName("longName")]
        public string LongName { get; set; } = string.Empty;

        /// <summary>
        /// Conversion type.
        /// </summary>
        [JsonPropertyName("conversionType")]
        public int ConversionType { get; set; }

        /// <summary>
        /// Factor.
        /// </summary>
        [JsonPropertyName("factor")]
        public double Factor { get; set; } = 1.0;

        /// <summary>
        /// Offset.
        /// </summary>
        [JsonPropertyName("offset")]
        public double Offset { get; set; }

        /// <summary>
        /// Default no conversion information.
        /// </summary>
        public static UnitInformation Empty { get; } = new UnitInformation();

        /// <summary>
        /// Initializes UnitInformation with default settings.
        /// </summary>
        public UnitInformation()
        {

        }

        /// <summary>
        /// Initializes a new instance of UnitInformation with given parameters.
        /// </summary>
        /// <param name="shortName">Short unit string.</param>
        /// <param name="longName">Long unit string.</param>
        /// <param name="conversionType">Conversion type.</param>
        /// <param name="factor">Conversion factor.</param>
        /// <param name="offset">Conversion offset.</param>
        public UnitInformation(string shortName, string longName, int conversionType, double factor, double offset)
        {
            ShortName = shortName;
            LongName = longName;
            ConversionType = conversionType;
            Factor = factor;
            Offset = offset;
        }

        /// <summary>
        /// Calculates number of decimal places for the current unit option.
        /// </summary>
        /// <param name="baseDecimalPlaces">Base unit number of decimal places.</param>
        /// <returns>Calculated number of decimal places.</returns>
        public int CalcCurrentDecimalPlaces(int baseDecimalPlaces)
        {
            int num = (int)(baseDecimalPlaces - Math.Log10(Factor) + 0.5);
            return num >= 0 ? num : 0;
        }

        /// <summary>
        /// Set unit conversion factors based on conversion type.
        /// </summary>
        /// <param name="conversionType"></param>
        /// <param name="param1"></param>
        /// <param name="param2"></param>
        /// <param name="shortName"></param>
        /// <param name="longName"></param>
        public void Set(int conversionType, double param1, double param2, string shortName, string longName)
        {
            ConversionType = conversionType;
            if (double.IsNaN(param1) || param1 <= double.NegativeInfinity)
            {
                param1 = 1.0;
            }

            switch (conversionType)
            {
                default:
                    Factor = 1.0;
                    Offset = 0.0;
                    break;
                case 3:
                    Factor = param1;
                    Offset = param2;
                    break;
                case 2:
                    Factor = 1.0;
                    Offset = param1;
                    break;
                case 1:
                    Factor = param1;
                    Offset = 0.0;
                    break;
            }
        }

        /// <summary>
        /// Convert value to base units.
        /// </summary>
        /// <param name="value">Value to convert.</param>
        /// <returns>Converted base unit value.</returns>
        public double ToBase(double value)
        {
            return (value - Offset) / Factor;
        }

        /// <summary>
        /// Convert base unit value to current unit option.
        /// </summary>
        /// <param name="value">Base unit value to convert.</param>
        /// <returns>Converted unit value.</returns>
        public double FromBase(double value)
        {
            return Factor * value + Offset;
        }
    }
}