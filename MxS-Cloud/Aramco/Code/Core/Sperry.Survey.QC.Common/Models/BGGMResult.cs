using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class BGGMResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        // Coefficient file used for the calculation (e.g. bggm2026.dat).
        public string CoefficientFile { get; set; }

        // Main field values:
        public double Mf_d { get; set; }
        public double Mf_s { get; set; }
        public double Mf_h { get; set; }
        public double Mf_x { get; set; }
        public double Mf_y { get; set; }
        public double Mf_z { get; set; }
        public double Mf_f { get; set; }

        // Secular variation values:
        public double Sv_d { get; set; }
        public double Sv_s { get; set; }
        public double Sv_h { get; set; }
        public double Sv_x { get; set; }
        public double Sv_y { get; set; }
        public double Sv_z { get; set; }
        public double Sv_f { get; set; }

        // Error estimates (if available):
        public double D_err { get; set; }
        public double S_err { get; set; }
        public double F_err { get; set; }
    }
}
