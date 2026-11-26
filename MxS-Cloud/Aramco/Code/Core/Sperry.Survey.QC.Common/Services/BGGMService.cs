using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Sperry.Survey.QC.Common.Services
{
    public static class BGGMService
    {
        private const string ErrorFile = "C:/temp/bggmerrfile.txt";
        private const string DllName = "libbggm64_v4_4.dll";

        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string DllDirectory = Path.Combine(BaseDirectory, "BGGM", "DLL");
        private static readonly string BGGM_DIR = Path.Combine(BaseDirectory, "BGGM", "Coefficients") + Path.DirectorySeparatorChar;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);
        static BGGMService()
        {
            if (!Directory.Exists(DllDirectory))
            {
                throw new DirectoryNotFoundException($"DLL directory not found: {DllDirectory}");
            }

            if (!File.Exists(Path.Combine(DllDirectory, DllName)))
            {
                throw new FileNotFoundException($"Required DLL not found: {Path.Combine(DllDirectory, DllName)}");
            }

            if (!SetDllDirectory(DllDirectory))
            {
                throw new InvalidOperationException($"Failed to set DLL directory: {DllDirectory}");
            }
        }

        [DllImport(DllName, EntryPoint = "bggmfile_vbx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        private static extern int bggmfile_vbx(
            string BGGMCoeffDir,
            string BGGMCoeffFile,
            double lat,
            double lon,
            double depth,
            int day,
            int month,
            int year,
            ref double mf_d,
            ref double mf_s,
            ref double mf_h,
            ref double mf_x,
            ref double mf_y,
            ref double mf_z,
            ref double mf_f,
            ref double sv_d,
            ref double sv_s,
            ref double sv_h,
            ref double sv_x,
            ref double sv_y,
            ref double sv_z,
            ref double sv_f,
            ref double d_err,
            ref double s_err,
            ref double f_err,
            ref int status,
            string errorFile,
            int doAppend);

        [DllImport(DllName, EntryPoint = "get_model_dates_vbx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        private static extern int get_model_dates_vbx(
            string BGGMCoeffFile,
            ref double minDate,
            ref double maxDate,
            string errorFile);

        public static BGGMResult Calculate(BGGMInput input)
        {
            BGGMResult result = new BGGMResult { Success = false, ErrorMessage = "" };

            // Validate input values
            if (!CheckValLimits("latitude", input.Latitude.Value, -90, 90, out string err))
            {
                result.ErrorMessage = err;
                return result;
            }
            if (!CheckValLimits("longitude", input.Longitude.Value, -180, 360, out err))
            {
                result.ErrorMessage = err;
                return result;
            }
            if (input.Date.Value.Year < 1900)
            {
                result.ErrorMessage = "Year must be 1900 or later.";
                return result;
            }

            int theYear = input.Date.Value.Year;
            int theMonth = input.Date.Value.Month;
            int theDay = input.Date.Value.Day;

            // Process coefficient input: if empty/"auto", pick the newest model covering the date;
            // if numeric, assume it's a year; otherwise, use the provided filename.
            string coeffFileName;
            if (string.IsNullOrWhiteSpace(input.CoefficientInput) ||
                input.CoefficientInput.Equals("auto", StringComparison.OrdinalIgnoreCase))
            {
                coeffFileName = ResolveCoefficientFile(input.Date.Value);
                if (coeffFileName == null)
                {
                    result.ErrorMessage = $"No BGGM coefficient file found in {BGGM_DIR} covering {input.Date.Value:d}.";
                    return result;
                }
            }
            else if (double.TryParse(input.CoefficientInput, out double yearValue))
            {
                coeffFileName = "bggm" + ((int)yearValue) + ".dat";
            }
            else
            {
                coeffFileName = input.CoefficientInput;
            }
            result.CoefficientFile = coeffFileName;
            string DatFileName = BGGM_DIR + coeffFileName;

            // Check model date limits via DLL call
            double minYear = 0, maxYear = 0;
            int retStatus = get_model_dates_vbx(DatFileName, ref minYear, ref maxYear, ErrorFile);
            if (retStatus != 0)
            {
                result.ErrorMessage = "Unable to check model dates. Return status: " + retStatus;
                return result;
            }
            if (!CheckDateLimits(input.Date.Value, (int)minYear, (int)maxYear, out err))
            {
                result.ErrorMessage = err;
                return result;
            }

            // Prepare variables for output from the BGGM DLL function
            double mf_d = 0, mf_s = 0, mf_h = 0, mf_x = 0, mf_y = 0, mf_z = 0, mf_f = 0;
            double sv_d = 0, sv_s = 0, sv_h = 0, sv_x = 0, sv_y = 0, sv_z = 0, sv_f = 0;
            double d_err = 0, s_err = 0, f_err = 0;
            int status = 0;
            int doAppend = 0;

            retStatus = bggmfile_vbx(
                BGGM_DIR,
                coeffFileName,
                input.Latitude.Value,
                input.Longitude.Value,
                input.Depth.Value,
                theDay,
                theMonth,
                theYear,
                ref mf_d,
                ref mf_s,
                ref mf_h,
                ref mf_x,
                ref mf_y,
                ref mf_z,
                ref mf_f,
                ref sv_d,
                ref sv_s,
                ref sv_h,
                ref sv_x,
                ref sv_y,
                ref sv_z,
                ref sv_f,
                ref d_err,
                ref s_err,
                ref f_err,
                ref status,
                ErrorFile,
                doAppend);

            if (retStatus >= 1)
            {
                result.Mf_d = mf_d;
                result.Mf_s = mf_s;
                result.Mf_h = mf_h;
                result.Mf_x = mf_x;
                result.Mf_y = mf_y;
                result.Mf_z = mf_z;
                result.Mf_f = mf_f;
                result.Sv_d = sv_d;
                result.Sv_s = sv_s;
                result.Sv_h = sv_h;
                result.Sv_x = sv_x;
                result.Sv_y = sv_y;
                result.Sv_z = sv_z;
                result.Sv_f = sv_f;
                if (retStatus == 2)
                {
                    result.D_err = d_err;
                    result.S_err = s_err;
                    result.F_err = f_err;
                }
                else
                {
                    result.D_err = double.NaN;
                    result.S_err = double.NaN;
                    result.F_err = double.NaN;
                }
                result.Success = true;
            }
            else
            {
                result.ErrorMessage = "Calculation error. Return status: " + retStatus;
                // Optionally, read the error file
                try
                {
                    if (File.Exists(ErrorFile))
                    {
                        result.ErrorMessage += "\n" + File.ReadAllText(ErrorFile);
                    }
                }
                catch { }
            }

            return result;
        }

        /// <summary>
        /// Returns the newest bggm{year}.dat whose valid date range contains the given date.
        /// Falls back to the newest file if none covers the date (date-limit check will then report the error).
        /// </summary>
        private static string ResolveCoefficientFile(DateTime date)
        {
            if (!Directory.Exists(BGGM_DIR))
            {
                return null;
            }

            var candidates = new List<KeyValuePair<int, string>>();
            foreach (string path in Directory.GetFiles(BGGM_DIR, "bggm*.dat"))
            {
                string name = Path.GetFileName(path);
                string yearPart = Path.GetFileNameWithoutExtension(name).Substring(4);
                if (int.TryParse(yearPart, out int year))
                {
                    candidates.Add(new KeyValuePair<int, string>(year, name));
                }
            }
            if (candidates.Count == 0)
            {
                return null;
            }
            candidates.Sort((a, b) => b.Key.CompareTo(a.Key)); // newest first

            foreach (var candidate in candidates)
            {
                double minYear = 0, maxYear = 0;
                if (get_model_dates_vbx(BGGM_DIR + candidate.Value, ref minYear, ref maxYear, ErrorFile) == 0 &&
                    CheckDateLimits(date, (int)minYear, (int)maxYear, out _))
                {
                    return candidate.Value;
                }
            }
            return candidates[0].Value;
        }

        // Helper method to validate numeric limits.
        private static bool CheckValLimits(string name, double value, double low, double high, out string errMsg)
        {
            if (value < low || value > high)
            {
                errMsg = $"Error: {name} entered {value}. Allowed limits are: {low} to {high}.";
                return false;
            }
            errMsg = "";
            return true;
        }

        // Helper method to validate that the date is within limits.
        private static bool CheckDateLimits(DateTime theDate, int minYear, int maxYear, out string errMsg)
        {
            DateTime minDate = new DateTime(minYear, 1, 1);
            DateTime maxDate = new DateTime(maxYear, 1, 1);
            if (theDate < minDate)
            {
                errMsg = $"Error: Date entered ({theDate:d}) is before the valid range starting {minYear}.";
                return false;
            }
            if (theDate >= maxDate)
            {
                errMsg = $"Error: Date entered ({theDate:d}) is after the valid range ending {maxYear}.";
                return false;
            }
            errMsg = "";
            return true;
        }
    }
}


