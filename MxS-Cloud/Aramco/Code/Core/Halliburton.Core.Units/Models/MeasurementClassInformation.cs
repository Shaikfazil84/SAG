#region Copyright Halliburton.
//****************************************************************************
//  Filename: MeasurementClassInformation.cs
//
//  Copyright 2023 Halliburton.
//  All Rights Reserved.
//
//  Author: Donald C. Asonye.
//  Date: 4/14/2023 09:06:59 AM
//
//  Comments:
// 
//
//****************************************************************************
#endregion

using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Halliburton.Core.Units.Models
{
    /// <summary>
    /// Measurement class information.
    /// </summary>
    public class MeasurementClassInformation
    {
        private readonly string[] SpecialChars = { "³", "²", "°", "·" };
        private readonly string[] SpecialCharsNormal = { "3", "2", "deg", "-" };
        private const string unitless = "unitless";
        private const string dimensionless = "dimensionless";

        /// <summary>
        /// Gets or sets the measurement class name.
        /// </summary>
        [JsonPropertyName("uomClassName")]
        public string UomClassName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unit options that belong to the class.
        /// </summary>
        [JsonPropertyName("unitTypes")]
        public List<string> UnitTypes { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the unit information list.
        /// </summary>
        [JsonPropertyName("unitItems")]
        public List<UnitInformation> UnitItems { get; set; } = new List<UnitInformation>();

        /// <summary>
        /// Initializes a new instance of MeasurementClassInformation.
        /// </summary>
        public MeasurementClassInformation()
        {
        }

        /// <summary>
        /// Get unit information given the unit short name.
        /// </summary>
        /// <param name="unitOption">Short unit option.</param>
        /// <returns>Unit information or Empty.</returns>
        public UnitInformation GetUnitByShortName(string unitOption)
        {
            UnitInformation result = UnitInformation.Empty;
            foreach (var unit in UnitItems)
            {
                if (string.Compare(unit.ShortName, unitOption, true) == 0)
                {
                    result = unit;
                    break;
                }
            }

            if (result == UnitInformation.Empty)
            {
                unitOption = ConvertSpecialCharacters(unitOption, out bool modified);
                if (modified)
                {
                    foreach (var unit in UnitItems)
                    {
                        if (string.Compare(unit.ShortName, unitOption, true) == 0)
                        {
                            result = unit;
                            break;
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Get unit information given the unit long name.
        /// </summary>
        /// <param name="unitOption">Long unit option.</param>
        /// <returns>Unit information or Empty.</returns>
        public UnitInformation GetUnitByLongName(string unitOption)
        {
            UnitInformation result = UnitInformation.Empty;
            foreach (var unit in UnitItems)
            {
                if (string.Compare(unit.LongName, unitOption, true) == 0)
                {
                    result = unit;
                    break;
                }
            }
            if (result == UnitInformation.Empty)
            {
                unitOption = ConvertSpecialCharacters(unitOption, out bool modified);
                if (modified)
                {
                    foreach (var unit in UnitItems)
                    {
                        if (string.Compare(unit.LongName, unitOption, true) == 0)
                        {
                            result = unit;
                            break;
                        }
                    }
                }
            }
            return result;
        }

        private string ConvertSpecialCharacters(string unitOption, out bool modified)
        {
            modified = false;
            if (!string.IsNullOrEmpty(unitOption))
            {
                var sb = new StringBuilder(unitOption);
                for (int i = 0; i < SpecialChars.Length; i++)
                {
                    if (unitOption.Contains(SpecialChars[i]))
                    {
                        sb.Replace(SpecialChars[i], SpecialCharsNormal[i]);
                        modified = true;
                    }
                }
                if (modified)
                {
                    unitOption = sb.ToString();
                }
            }
            return unitOption;
        }
    }
}