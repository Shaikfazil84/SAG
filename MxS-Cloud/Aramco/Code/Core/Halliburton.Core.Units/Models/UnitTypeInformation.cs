#region Copyright Halliburton.
//****************************************************************************
//  Filename: UnitTypeInformation.cs
//
//  Copyright 2023 Halliburton.
//  All Rights Reserved.
//
//  Author: Donald C. Asonye.
//  Date: 9/15/2023 1:26:06 PM
//
//  Comments:
// 
//
//****************************************************************************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Halliburton.Core.Units.Models
{
    /// <summary>
    /// Unit type information.
    /// </summary>
    public class UnitTypeInformation
    {
        /// <summary>
        /// Unit type name.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Parent measurement class.
        /// </summary>
        [JsonPropertyName("measurementClass")]
        public string MeasurementClass { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unit information list.
        /// </summary>
        [JsonPropertyName("unitItems")]
        public List<UnitInformation> UnitItems { get; set; } = new List<UnitInformation>();

        /// <summary>
        /// Initializes a new instance of UnitTypeInformation with defaults.
        /// </summary>
        public UnitTypeInformation()
        {
        }
        /// <summary>
        /// Initializes a new instance of UnitTypeInformation.
        /// </summary>
        /// <param name="name">Unit type name.</param>
        /// <param name="className">Measurement class name.</param>
        /// <param name="units">List of unit options.</param>
        public UnitTypeInformation(string name, string className, List<UnitInformation> units)
        {
            Name = name;
            MeasurementClass = className;
            UnitItems = units;
        }
    }
}
