#region Copyright Halliburton.
//****************************************************************************
//  Filename: UomConvertRequest.cs
//
//  Copyright 2023 Halliburton.
//  All Rights Reserved.
//
//  Author: Donald C. Asonye.
//  Date: 4/21/2023 9:35:04 AM
//
//  Comments:
// 
//
//****************************************************************************
#endregion

using System.Text.Json.Serialization;

namespace Halliburton.Core.Units.Models
{
    /// <summary>
    /// Unit conversion request object.
    /// </summary>
    public class UomConvertRequest
    {
        /// <summary>
        /// Initializes a new instance of UomConvertRequest.
        /// </summary>
        public UomConvertRequest()
        {
            Value = new object();
        }

        /// <summary>
        /// Value to convert.
        /// </summary>
        [JsonPropertyName("value")]
        public object? Value { get; set; }

        /// <summary>
        /// Unit option to confrom from.
        /// </summary>
        [JsonPropertyName("from")]
        public string From { get; set; } = string.Empty;

        /// <summary>
        /// Unit option to convert to.
        /// </summary>
        [JsonPropertyName("to")]
        public string To { get; set; } = string.Empty;

        /// <summary>
        /// Using short unit options.
        /// </summary>
        [JsonPropertyName("isshortunit")]
        public bool IsShortUnit { get; set; } = true;
    }
}