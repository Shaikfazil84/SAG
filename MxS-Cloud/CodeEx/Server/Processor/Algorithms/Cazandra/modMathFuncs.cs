using System;
using static System.Math;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Cazandra
{

    static class modMathFuncs
    {

        public static bool exact;
        public static double cnormalDensity;
        public static double approxtdistDens, tdistDensity;
        public static double oneMinusP;
        public static double nc_derivative;
        public static double ha1;
        public static double hprob;
        public static bool hswap;

        private const double nc_limit = 1000000d; // Upper Limit for non-centrality parameters - as far as I know it's ok but slower and slower up to 1e12. Above that I don't know.
        private const double lstpi = 0.918938533204673d; // 0.9189385332046727417803297364 = ln(sqrt(2*Pi))
        private const double sumAcc = 5E-16d;
        private const double cfSmall = 0.00000000000001d;
        private const double cfVSmall = 0.000000000000001d;
        private const double minLog1Value = -0.79149064d;
        private const double twoPi = 6.28318530717959d; // 6.283185307179586476925286767
        private const double scalefactor = 1.15792089237316E+77d; // 1.157920892373161954235709850E+77 = 2^256  ' used for rescaling calcs w/o impacting accuracy, to avoid over/underflow
        private const double scalefactor2 = 8.63616855509444E-78d; // 8.636168555094444625386351863E-78 = 2^-256
        private const double max_discrete = 9.00719925474099E+15d; // 2^53 required for exact addition of 1 in hypergeometric routines
        private const double max_crit = 4.5035996273705E+15d; // 2^52 to make sure plenty of room for exact addition of 1 in crit routines
        private const double nearly_zero = 9.99999983659714E-317d;

        // For logfbit functions                      ' Stirling's series for ln(Gamma(x)), A046968/A046969
        private const double lfbc1 = 1d / 12d;
        private const double lfbc2 = 1d / 30d; // lfbc2 on are Sloane's ratio times 12
        private const double lfbc3 = 1d / 105d;
        private const double lfbc4 = 1d / 140d;
        private const double lfbc5 = 1d / 99d;
        private const double lfbc6 = 691d / 30030d;
        private const double lfbc7 = 1d / 13d;
        private const double lfbc8 = 0.350686068964593d; // Chosen to make logfbit(6) & logfbit(7) correct
        private const double lfbc9 = 1.67699982016711d; // Chosen to make logfbit(6) & logfbit(7) correct

        // For invcnormal                             ' http://lib.stat.cmu.edu/apstat/241
        private const double A0 = 3.38713287279637d; // 3.3871328727963666080
        private const double a1 = 133.141667891784d; // 133.14166789178437745
        private const double a2 = 1971.59095030655d; // 1971.5909503065514427
        private const double a3 = 13731.6937655095d; // 13731.693765509461125
        private const double a4 = 45921.9539315499d; // 45921.953931549871457
        private const double A5 = 67265.7709270087d; // 67265.770927008700853
        private const double A6 = 33430.5755835881d; // 33430.575583588128105
        private const double A7 = 2509.08092873012d; // 2509.0809287301226727
        private const double b1 = 42.3133307016009d; // 42.313330701600911252
        private const double b2 = 687.187007492058d; // 687.18700749205790830
        private const double B3 = 5394.19602142475d; // 5394.1960214247511077
        private const double b4 = 21213.7943015866d; // 21213.794301586595867
        private const double B5 = 39307.8958000927d; // 39307.895800092710610
        private const double B6 = 28729.0857357219d; // 28729.085735721942674
        private const double B7 = 5226.49527885285d; // 5226.4952788528545610
                                                     // //Coefficients for P not close to 0, 0.5 or 1.
        private const double C0 = 1.42343711074968d; // 1.42343711074968357734
        private const double c1 = 4.63033784615655d; // 4.63033784615654529590
        private const double c2 = 5.76949722146069d; // 5.76949722146069140550
        private const double c3 = 3.6478483247632d; // 3.64784832476320460504
        private const double c4 = 1.27045825245237d; // 1.27045825245236838258
        private const double c5 = 0.241780725177451d; // 0.241780725177450611770
        private const double c6 = 2.27238449892692E-02d; // 2.27238449892691845833E-02
        private const double c7 = 7.74545014278341E-04d; // 7.74545014278341407640E-04
        private const double d1 = 2.05319162663776d; // 2.05319162663775882187
        private const double d2 = 1.6763848301838d; // 1.67638483018380384940
        private const double D3 = 0.6897673349851d; // 0.689767334985100004550
        private const double d4 = 0.14810397642748d; // 0.148103976427480074590
        private const double D5 = 1.51986665636165E-02d; // 1.51986665636164571966E-02
        private const double D6 = 5.47593808499535E-04d; // 5.47593808499534494600E-04
        private const double D7 = 1.05075007164442E-09d; // 1.05075007164441684324E-09
                                                         // //Coefficients for P near 0 or 1.
        private const double E0 = 6.6579046435011d; // 6.65790464350110377720
        private const double E1 = 5.46378491116411d; // 5.46378491116411436990
        private const double E2 = 1.78482653991729d; // 1.78482653991729133580
        private const double E3 = 0.296560571828505d; // 0.296560571828504891230
        private const double E4 = 2.65321895265761E-02d; // 2.65321895265761230930E-02
        private const double E5 = 1.24266094738808E-03d; // 1.24266094738807843860E-03
        private const double E6 = 2.71155556874349E-05d; // 2.71155556874348757815E-05
        private const double E7 = 2.01033439929229E-07d; // 2.01033439929228813265E-07
        private const double F1 = 0.599832206555888d; // 0.599832206555887937690
        private const double F2 = 0.136929880922736d; // 0.136929880922735805310
        private const double F3 = 1.48753612908506E-02d; // 1.48753612908506148525E-02
        private const double F4 = 7.86869131145613E-04d; // 7.86869131145613259100E-04
        private const double F5 = 1.84631831751005E-05d; // 1.84631831751005468180E-05
        private const double F6 = 1.42151175831645E-07d; // 1.42151175831644588870E-07
        private const double F7 = 2.04426310338994E-15d; // 2.04426310338993978564E-15

        // For poissapprox                            ' Stirling's series for Gamma(x), A001163/A001164
        private const double coef15 = 1d / 12d;
        private const double coef25 = 1d / 288d;
        private const double coef35 = -139 / 51840d;
        private const double coef45 = -571 / 2488320d;
        private const double coef55 = 163879d / 209018880d;
        private const double coef65 = 5246819d / 75246796800d;
        private const double coef75 = -534703531 / 902961561600d;
        private const double coef1 = 2d / 3d; // Ramanujan's series for Gamma(x+1,x)-Gamma(x+1)/2, A065973
        private const double coef2 = -4 / 135d; // cf. http://www.whim.org/nebula/math/gammaratio.html
        private const double coef3 = 8d / 2835d;
        private const double coef4 = 16d / 8505d;
        private const double coef5 = -8992 / 12629925d;
        private const double coef6 = -334144 / 492567075d;
        private const double coef7 = 698752d / 1477701225d;

        private const double twoThirds = 2d / 3d;
        private const double twoFifths = 2d / 5d;
        private const double twoSevenths = 2d / 7d;
        private const double twoNinths = 2d / 9d;
        private const double twoElevenths = 2d / 11d;
        private const double twoThirteenths = 2d / 13d;

        // For binapprox
        private const double oneThird = 1d / 3d;
        private const int twoTo27 = 134217728; // 2^27

        // For lngammaexpansion
        private const double eulers_const = 0.577215664901533d; // 0.5772156649015328606065120901

        private static double Min(double x, double y)
        {
            double MinRet = default;
            if (x < y)
            {
                MinRet = x;
            }
            else
            {
                MinRet = y;
            }

            return MinRet;
        }
        private static double Max(double x, double y)
        {
            double MaxRet = default;
            if (x > y)
            {
                MaxRet = x;
            }
            else
            {
                MaxRet = y;
            }

            return MaxRet;
        }

        private static double expm1(double x)
        {
            double expm1Ret = default;
            // // Accurate calculation of exp(x)-1, particularly for small x.
            // // Uses a variation of the standard continued fraction for tanh(x) see A&S 4.5.70.
            double c1, b1, a1, a2, b2, x2;
            if (Abs(x) < 2d)
            {
                a1 = 24d;
                b1 = 2d * (12d - x * (6d - x));
                x2 = x * x * 0.25d;
                a2 = 8d * (15d + x2);
                b2 = 120d - x * (60d - x * (12d - x));
                c1 = 7d;

                while (Abs(a2 * b1 - a1 * b2) > Abs(cfSmall * b1 * a2))
                {

                    a1 = c1 * a2 + x2 * a1;
                    b1 = c1 * b2 + x2 * b1;
                    c1 = c1 + 2d;

                    a2 = c1 * a1 + x2 * a2;
                    b2 = c1 * b1 + x2 * b2;
                    c1 = c1 + 2d;
                    if (b2 > scalefactor)
                    {
                        a1 = a1 * scalefactor2;
                        b1 = b1 * scalefactor2;
                        a2 = a2 * scalefactor2;
                        b2 = b2 * scalefactor2;
                    }
                }

                expm1Ret = x * a2 / b2;
            }
            else
            {
                expm1Ret = Exp(x) - 1.0d;
            }

            return expm1Ret;

        }

        private static double logcf(double x, double i, double d)
        {
            double logcfRet = default;
            // // Continued fraction for calculation of 1/i + x/(i+d) + x*x/(i+2*d) + x*x*x/(i+3d) + ...
            double c3, c1, b1, a1, a2, b2, c2, c4;
            c1 = 2d * d;
            c2 = i + d;
            c4 = c2 + d;
            a1 = c2;
            b1 = i * (c2 - i * x);
            b2 = d * d * x;
            a2 = c4 * c2 - b2;
            b2 = c4 * b1 - i * b2;

            while (Abs(a2 * b1 - a1 * b2) > Abs(cfVSmall * b1 * a2))
            {

                c3 = c2 * c2 * x;
                c2 = c2 + d;
                c4 = c4 + d;
                a1 = c4 * a2 - c3 * a1;
                b1 = c4 * b2 - c3 * b1;

                c3 = c1 * c1 * x;
                c1 = c1 + d;
                c4 = c4 + d;
                a2 = c4 * a1 - c3 * a2;
                b2 = c4 * b1 - c3 * b2;
                if (b2 > scalefactor)
                {
                    a1 = a1 * scalefactor2;
                    b1 = b1 * scalefactor2;
                    a2 = a2 * scalefactor2;
                    b2 = b2 * scalefactor2;
                }
                else if (b2 < scalefactor2)
                {
                    a1 = a1 * scalefactor;
                    b1 = b1 * scalefactor;
                    a2 = a2 * scalefactor;
                    b2 = b2 * scalefactor;
                }
            }
            logcfRet = a2 / b2;
            return logcfRet;
        }

        private static double log0(double x)
        {
            double log0Ret = default;
            // //Accurate calculation of log(1+x), particularly for small x.
            double term;
            if (Abs(x) > 0.5d)
            {
                log0Ret = Log(1.0d + x);
            }
            else
            {
                term = x / (2d + x);
                log0Ret = 2d * term * logcf(term * term, 1d, 2d);
            }

            return log0Ret;
        }

        private static double log1(double x)
        {
            double log1Ret = default;
            // //Accurate calculation of log(1+x)-x, particularly for small x.
            double term, y;
            if (Abs(x) < 0.01d)
            {
                term = x / (2d + x);
                y = term * term;
                log1Ret = term * ((((2d / 9.0d * y + 2d / 7.0d) * y + 0.4d) * y + 2d / 3.0d) * y - x);
            }
            else if (x < minLog1Value)
            {
                log1Ret = Log(1.0d + x) - x;
            }
            else if (x > 1d)
            {
                log1Ret = Log(1.0d + x) - x;
            }
            else
            {
                term = x / (2d + x);
                y = term * term;
                log1Ret = term * (2d * y * logcf(y, 3d, 2d) - x);
            }

            return log1Ret;
        }

        private static double logfbitdif(double x)
        {
            double logfbitdifRet = default;
            // //Calculation of logfbit(x)-logfbit(1+x). y2 must be < 1.
            double y, y2;
            y = 1d / (2d * x + 3d);
            y2 = y * y;
            logfbitdifRet = y2 * logcf(y2, 3d, 2d);
            return logfbitdifRet;
        }

        private static double logfbit(double x)
        {
            double logfbitRet = default;
            // //Error part of Stirling's formula where log(x!) = log(sqrt(twopi))+(x+0.5)*log(x+1)-(x+1)+logfbit(x).
            // //Are we ever concerned about the relative error involved in this function? I don't think so.
            double x2, x1, x3;
            if (x >= 10000000000d)
            {
                logfbitRet = 1d / (12d * (x + 1d));
            }
            else if (x >= 6d)  // Abramowitz & Stegun's series 6.1.41
            {
                x1 = x + 1d;
                x2 = 1d / (x1 * x1);
                x3 = x2 * (lfbc6 - x2 * (lfbc7 - x2 * (lfbc8 - x2 * lfbc9)));
                x3 = x2 * (lfbc4 - x2 * (lfbc5 - x3));
                x3 = x2 * (lfbc2 - x2 * (lfbc3 - x3));
                logfbitRet = lfbc1 * (1d - x3) / x1;
            }
            else if (x == 5d)
            {
                logfbitRet = 1.38761288230707E-02d; // 1.3876128823070747998745727023763E-02  ' calculated to give exact factorials
            }
            else if (x == 4d)
            {
                logfbitRet = 1.66446911898212E-02d; // 1.6644691189821192163194865373593E-02
            }
            else if (x == 3d)
            {
                logfbitRet = 2.07906721037651E-02d; // 2.0790672103765093111522771767849E-02
            }
            else if (x == 2d)
            {
                logfbitRet = 2.76779256849983E-02d; // 2.7677925684998339148789292746245E-02
            }
            else if (x == 1d)
            {
                logfbitRet = 4.13406959554093E-02d; // 4.1340695955409294093822081407118E-02
            }
            else if (x == 0d)
            {
                logfbitRet = 8.10614667953273E-02d; // 8.1061466795327258219670263594382E-02
            }
            else if (x > -1)
            {
                x1 = x;
                x2 = 0d;
                while (x1 < 6d)
                {
                    x2 = x2 + logfbitdif(x1);
                    x1 = x1 + 1d;
                }
                logfbitRet = x2 + logfbit(x1);
            }
            else
            {
                logfbitRet = 1E+308d;
            }

            return logfbitRet;
        }


        private static double cnormal(double x)
        {
            double cnormalRet = default;
            // //Probability that a normal variate <= x
            double c2, b2, a2, term, x2, acc, d, a1, b1, c1, c3;

            if (Abs(x) < 2.0d)
            {
                acc = 0.0d;
                x2 = x * x;
                term = 1.0d;
                d = 3.0d;

                while (term > sumAcc * acc)
                {

                    d = d + 2.0d;
                    term = term * x2 / d;
                    acc = acc + term;

                }

                acc = 1.0d + x2 / 3.0d * (1.0d + acc);
                cnormalDensity = Exp(-x2 * 0.5d - lstpi);
                cnormalRet = 0.5d + cnormalDensity * x * acc;
            }
            else if (Abs(x) > 40.0d)
            {
                cnormalDensity = 0.0d;
                if (x > 0d)
                {
                    cnormalRet = 1.0d;
                }
                else
                {
                    cnormalRet = 0.0d;
                }
            }
            else
            {
                x2 = x * x;
                a1 = 2.0d;
                b1 = x2 + 5.0d;
                c2 = x2 + 9.0d;
                a2 = a1 * c2;
                b2 = b1 * c2 - 12.0d;
                c1 = 5.0d;
                c2 = c2 + 4.0d;

                while (Abs(a2 * b1 - a1 * b2) > Abs(cfVSmall * b1 * a2))
                {

                    c3 = c1 * (c1 + 1.0d);
                    a1 = c2 * a2 - c3 * a1;
                    b1 = c2 * b2 - c3 * b1;
                    c1 = c1 + 2.0d;
                    c2 = c2 + 4.0d;
                    c3 = c1 * (c1 + 1.0d);
                    a2 = c2 * a1 - c3 * a2;
                    b2 = c2 * b1 - c3 * b2;
                    c1 = c1 + 2.0d;
                    c2 = c2 + 4.0d;
                    if (b2 > scalefactor)
                    {
                        a1 = a1 * scalefactor2;
                        b1 = b1 * scalefactor2;
                        a2 = a2 * scalefactor2;
                        b2 = b2 * scalefactor2;
                    }

                }

                cnormalDensity = Exp(-x * x * 0.5d - lstpi);
                if (x > 0.0d)
                {
                    cnormalRet = 1.0d - cnormalDensity * x / (x2 + 1d - a2 / b2);
                }
                else
                {
                    cnormalRet = -cnormalDensity * x / (x2 + 1d - a2 / b2);
                }

            }

            return cnormalRet;
        }

        private static double invcnormal(double p)
        {
            double invcnormalRet = default;
            // //Inverse of cnormal from AS241.
            // //Require p to be strictly in the range 0..1

            double q, PPND16, r;
            q = p - 0.5d;
            if (Abs(q) <= 0.425d)
            {
                r = 0.180625d - q * q;
                PPND16 = q * (((((((A7 * r + A6) * r + A5) * r + a4) * r + a3) * r + a2) * r + a1) * r + A0) / (((((((B7 * r + B6) * r + B5) * r + b4) * r + B3) * r + b2) * r + b1) * r + 1.0d);
            }
            else
            {
                if (q < 0.0d)
                {
                    r = p;
                }
                else
                {
                    r = 1.0d - p;
                }
                r = Sqrt(-Log(r));
                if (r <= 5.0d)
                {
                    r = r - 1.6d;
                    PPND16 = (((((((c7 * r + c6) * r + c5) * r + c4) * r + c3) * r + c2) * r + c1) * r + C0) / (((((((D7 * r + D6) * r + D5) * r + d4) * r + D3) * r + d2) * r + d1) * r + 1.0d);
                }
                else
                {
                    r = r - 5.0d;
                    PPND16 = (((((((E7 * r + E6) * r + E5) * r + E4) * r + E3) * r + E2) * r + E1) * r + E0) / (((((((F7 * r + F6) * r + F5) * r + F4) * r + F3) * r + F2) * r + F1) * r + 1.0d);
                }
                if (q < 0.0d)
                {
                    PPND16 = -PPND16;
                }
            }
            invcnormalRet = PPND16;
            return invcnormalRet;
        }

        private static bool even(double x)
        {
            bool evenRet = default;
            evenRet = Conversion.Fix(x / 2d) * 2d == x;
            return evenRet;
        }


        private static double tdistexp(double p, double q, double logqk2, double K)
        {
            double tdistexpRet = default;
            // //Special transformation of t-distribution useful for BinApprox.
            double q1, ai, sum, aki, term, q8;
            double b1, a1, c1, c2, a2, b2, cadd;
            double result;

            if (even(K))
            {
                approxtdistDens = Exp(logqk2 + logfbit(K - 1.0d) - 2d * logfbit(K * 0.5d - 1.0d) - lstpi);
            }
            else
            {
                approxtdistDens = Exp(logqk2 + K * log1(1.0d / K) + 2d * logfbit((K - 1.0d) * 0.5d) - logfbit(K - 1.0d) - lstpi);
            }

            if (K * p < 4d * q)
            {
                sum = 0d;
                aki = K + 1d;
                ai = 3d;
                term = 1d;

                while (term > sumAcc * sum)
                {

                    ai = ai + 2d;
                    aki = aki + 2d;
                    term = term * aki * p / ai;
                    sum = sum + term;

                }

                sum = 1d + (K + 1d) * p * (1d + sum) / 3d;
                result = 0.5d - approxtdistDens * sum * Sqrt(K * p);
            }
            else
            {
                q1 = 2d * (1d + q);
                q8 = 8d * q;
                a1 = 1d;
                b1 = (K - 3d) * p + 7d;
                c1 = -20d * q;
                a2 = (K - 5d) * p + 11d;
                b2 = a2 * b1 + c1;
                cadd = -30d * q;
                c1 = -42d * q;
                c2 = (K - 7d) * p + 15d;

                while (Abs(a2 * b1 - a1 * b2) > Abs(cfVSmall * b1 * a2))
                {

                    a1 = c2 * a2 + c1 * a1;
                    b1 = c2 * b2 + c1 * b1;
                    c1 = c1 + cadd;
                    cadd = cadd - q8;
                    c2 = c2 + q1;
                    a2 = c2 * a1 + c1 * a2;
                    b2 = c2 * b1 + c1 * b2;
                    c1 = c1 + cadd;
                    cadd = cadd - q8;
                    c2 = c2 + q1;
                    if (Abs(b2) > scalefactor)
                    {
                        a1 = a1 * scalefactor2;
                        b1 = b1 * scalefactor2;
                        a2 = a2 * scalefactor2;
                        b2 = b2 * scalefactor2;
                    }
                    else if (Abs(b2) < scalefactor2)
                    {
                        a1 = a1 * scalefactor;
                        b1 = b1 * scalefactor;
                        a2 = a2 * scalefactor;
                        b2 = b2 * scalefactor;
                    }
                }

                result = approxtdistDens * (1.0d - q / ((K - 1.0d) * p + 3.0d - 6.0d * q * a2 / b2)) / Sqrt(K * p);
            }
            tdistDensity = approxtdistDens * Sqrt(q);
            tdistexpRet = result;
            return tdistexpRet;
        }


        private static double tdist(double x, double K)
        {
            double tdistRet = default;
            // //Probability that variate from t-distribution with k degress of freedom <= x
            double k2, x2, logterm;

            if (Abs(x) > 1.0d)
            {
                k2 = K / x;
                x2 = x + k2;
                k2 = k2 / x2;
                x2 = x / x2;
            }
            else
            {
                x2 = x * x;
                k2 = K + x2;
                x2 = x2 / k2;
                k2 = K / k2;
            }
            if (K > 1E+30d)
            {
                tdistRet = cnormal(x);
                tdistDensity = cnormalDensity;
                if (k2 == 0d)
                {
                    approxtdistDens = 0d;
                }
                else
                {
                    approxtdistDens = tdistDensity / Sqrt(k2);
                }
            }
            else
            {
                if (k2 == 0d)
                {
                    logterm = K * 0.5d * (Log(K) - 2d * Log(Abs(x)));
                }
                else if (Abs(x2) < 0.5d)
                {
                    logterm = K * 0.5d * log0(-x2);
                }
                else
                {
                    logterm = K * 0.5d * Log(k2);
                }

                if (x < 0d)
                {
                    tdistRet = tdistexp(x2, k2, logterm, K);
                }
                else
                {
                    tdistRet = 1d - tdistexp(x2, k2, logterm, K);
                }
            }

            return tdistRet;
        }


        private static double invtdist(double y, double fg)
        {
            double invtdistRet = default;
            // //Inverse of tdist
            // //Require y to be in the range 0..1, fg should be a positive integer
            double yt, b4, x, a4, d4, xn;
            if (fg < 2d & y < 0.0000000001d | fg < 5d & y < 1E-25d | fg < 10d & y < 1E-50d | fg < 20d & y < 1E-150d | fg < 50d & y < 1E-300d)
            {
                a4 = tdist(0d, fg);
                invtdistRet = -Sqrt(fg) * Exp(-Log(Sqrt(fg) * y / approxtdistDens) / fg);
            }
            else
            {
                // /* Will divide by 0 if y so small that tdistDensity underflows. Not a prob if y > 1e-308 */
                xn = invcnormal(y);
                a4 = xn * xn;
                // //Initial approximation is given in Abramowitz & Stegun (26.7.5). The modified NR correction then gets it right.
                b4 = ((((79d * a4 + 776d) * a4 + 1482d) * a4 - 1920d) * a4 - 945d) / (92160d * fg);
                b4 = (b4 + (((3d * a4 + 19d) * a4 + 17d) * a4 - 15d) / 384d) / fg;
                b4 = (b4 + ((5d * a4 + 16d) * a4 + 3d) / 96d) / fg;
                b4 = (b4 + (a4 + 1d) / 4d) / fg;
                x = xn * (1d + b4);
                d4 = 1.0d + Abs(x);
                while (Abs(d4) > 0.0000000000001d * (1.0d + Abs(x)))
                {
                    yt = tdist(x, fg);
                    d4 = yt / tdistDensity * log0((yt - y) / y);
                    x = x - d4;
                }
                invtdistRet = x;
            }

            return invtdistRet;
        }

        private static double poissonTerm(double i, double n, double diffFromMean)
        {
            double poissonTermRet = default;
            // //Probability that poisson variate with mean n has value i (diffFromMean = n-i)
            double c2, c3;
            double logpoissonTerm, c1;

            if (i <= -1d | n < 0d)
            {
                exact = true;
                if (i == 0d)
                {
                    poissonTermRet = 1d;
                }
                else
                {
                    poissonTermRet = 0d;
                }
            }
            else if (i < 0d & n == 0d)
            {
                poissonTermRet = modConstant.gcInfinity;
            }
            else
            {
                exact = false;
                c3 = i;
                c2 = c3 + 1d;
                c1 = (diffFromMean - 1d) / c2;

                if (c1 < minLog1Value)
                {
                    if (i == 0d)
                    {
                        logpoissonTerm = -n;
                        poissonTermRet = Exp(logpoissonTerm);
                    }
                    else if (n == 0d)
                    {
                        poissonTermRet = 0d;
                    }
                    else
                    {
                        logpoissonTerm = c3 * Log(n / c2) - (diffFromMean - 1.0d) - logfbit(c3);
                        poissonTermRet = Exp(logpoissonTerm) / Sqrt(c2 * twoPi);
                    }
                }
                else
                {
                    logpoissonTerm = c3 * log1(c1) - c1 - logfbit(c3);
                    poissonTermRet = Exp(logpoissonTerm) / Sqrt(c2 * twoPi);
                }
            }

            return poissonTermRet;
        }

        private static double poisson1(double i, double n, double diffFromMean)
        {
            double poisson1Ret = default;
            // //Probability that poisson variate with mean n has value <= i (diffFromMean = n-i)
            // //For negative values of i (used for calculating the cumlative gamma distribution) there's a really nasty interpretation!
            // //1-gamma(n,i) is calculated as poisson1(-i,n,0) since we need an accurate version of i rather than i-1.
            // //Uses a simplified version of Legendre's continued fraction.
            double prob;
            if (i >= 0d & n <= 0d)
            {
                exact = true;
                prob = 1d;
            }
            else if (i > -1d & n <= 0d)
            {
                exact = true;
                prob = 0d;
            }
            else if (i > -1d & i < 0d)
            {
                i = -i;
                prob = poissonTerm(i, n, n - i) * i / n;
                i = i - 1d;
                diffFromMean = n - i;
            }
            else
            {
                prob = poissonTerm(i, n, diffFromMean);
            }
            if (exact | prob == 0d)
            {
                poisson1Ret = prob;
                return poisson1Ret;
            }

            double c4, c2, b2, a2, a1, b1, c1, c3, cfValue;
            int njj, numb;
            int sumAlways, sumFactor;
            sumAlways = 0;
            sumFactor = 6;
            a1 = 0d;
            if (i > sumAlways)
            {
                numb = (int)Round(Conversion.Fix(sumFactor * Exp(Log(n) / 3d)));
                numb = (int)Round(Conversion.Fix(numb - diffFromMean));
                if (numb > i)
                {
                    numb = (int)Round(Conversion.Fix(i));
                }
            }
            else
            {
                numb = (int)Round(Conversion.Fix(i));
            }
            if (numb < 0)
            {
                numb = 0;
            }

            b1 = 1d;
            a2 = i - numb;
            b2 = diffFromMean + (numb + 1);
            c1 = 0d;
            c2 = a2;
            c4 = b2;
            if (c2 < 0d)
            {
                cfValue = cfVSmall;
            }
            else
            {
                cfValue = cfSmall;
            }
            while (Abs(a2 * b1 - a1 * b2) > Abs(cfValue * b1 * a2))
            {

                c1 = c1 + 1.0d;
                c2 = c2 - 1.0d;
                c3 = c1 * c2;
                c4 = c4 + 2.0d;
                a1 = c4 * a2 + c3 * a1;
                b1 = c4 * b2 + c3 * b1;
                c1 = c1 + 1.0d;
                c2 = c2 - 1.0d;
                c3 = c1 * c2;
                c4 = c4 + 2.0d;
                a2 = c4 * a1 + c3 * a2;
                b2 = c4 * b1 + c3 * b2;
                if (b2 > scalefactor)
                {
                    a1 = a1 * scalefactor2;
                    b1 = b1 * scalefactor2;
                    a2 = a2 * scalefactor2;
                    b2 = b2 * scalefactor2;
                }
                if (c2 < 0d & cfValue > cfVSmall)
                {
                    cfValue = cfVSmall;
                }
            }

            a1 = a2 / b2;

            c1 = i - numb + 1d;
            var loopTo = numb;
            for (njj = 1; njj <= loopTo; njj++)
            {
                a1 = (1d + a1) * (c1 / n);
                c1 = c1 + 1d;
            }

            poisson1Ret = (1d + a1) * prob;
            return poisson1Ret;
        }

        private static double poisson2(double i, double n, double diffFromMean)
        {
            double poisson2Ret = default;
            // //Probability that poisson variate with mean n has value >= i (diffFromMean = n-i)
            object prob;
            if (i <= 0d & n <= 0d)
            {
                exact = true;
                // UPGRADE_WARNING: Couldn't resolve default property of object prob. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                prob = 1d;
            }

            else
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object prob. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                prob = poissonTerm(i, n, diffFromMean);
            }
            if (Conversions.ToBoolean(Operators.OrObject(exact, Operators.ConditionalCompareObjectEqual(prob, 0d, false))))
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object prob. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                poisson2Ret = Conversions.ToDouble(prob);
                return poisson2Ret;
            }

            double c1, b1, a1, a2, b2, c2;
            int njj, numb;
            const short sumFactor = 6;
            numb = (int)Round(Conversion.Fix(sumFactor * Exp(Log(n) / 3d)));
            numb = (int)Round(Conversion.Fix(diffFromMean + numb));
            if (numb < 0)
            {
                numb = 0;
            }

            a1 = 0d;
            b1 = 1d;
            a2 = n;
            b2 = numb + 1 - diffFromMean;
            c1 = 0d;
            c2 = b2;

            while (Abs(a2 * b1 - a1 * b2) > Abs(cfSmall * b1 * a2))
            {

                c1 = c1 + n;
                c2 = c2 + 1.0d;
                a1 = c2 * a2 + c1 * a1;
                b1 = c2 * b2 + c1 * b1;
                c1 = c1 + n;
                c2 = c2 + 1.0d;
                a2 = c2 * a1 + c1 * a2;
                b2 = c2 * b1 + c1 * b2;
                if (b2 > scalefactor)
                {
                    a1 = a1 * scalefactor2;
                    b1 = b1 * scalefactor2;
                    a2 = a2 * scalefactor2;
                    b2 = b2 * scalefactor2;
                }
            }

            a1 = a2 / b2;

            c1 = i;
            c1 = c1 + numb;
            var loopTo = numb;
            for (njj = 1; njj <= loopTo; njj++)
            {
                a1 = (1d + a1) * (n / c1);
                c1 = c1 - 1d;
            }

            // UPGRADE_WARNING: Couldn't resolve default property of object prob. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
            poisson2Ret = Conversions.ToDouble(Operators.MultiplyObject(1d + a1, prob));
            return poisson2Ret;

        }

        private static double poissonApprox(double j, double diffFromMean, bool comp)
        {
            double poissonApproxRet = default;
            // //Asymptotic expansion to calculate the probability that poisson variate has value <= j (diffFromMean = mean-j). If comp then calulate 1-probability.

            double elfb, res1, pt, s2pt, res2, term;
            double ig6, ig4, ig2, ig3, ig5, ig7;
            double ig65, ig45, ig25, ig05, ig35, ig55, ig75;

            exact = false;
            pt = -log1(diffFromMean / j);
            s2pt = Sqrt(2.0d * j * pt);

            ig2 = 1d / j + pt;
            term = pt * pt * 0.5d;
            ig3 = ig2 / j + term;
            term = term * pt / 3d;
            ig4 = ig3 / j + term;
            term = term * pt / 4d;
            ig5 = ig4 / j + term;
            term = term * pt / 5d;
            ig6 = ig5 / j + term;
            term = term * pt / 6d;
            ig7 = ig6 / j + term;

            ig05 = cnormal(-s2pt);
            term = pt * twoThirds;
            ig25 = 1d / j + term;
            term = term * pt * twoFifths;
            ig35 = ig25 / j + term;
            term = term * pt * twoSevenths;
            ig45 = ig35 / j + term;
            term = term * pt * twoNinths;
            ig55 = ig45 / j + term;
            term = term * pt * twoElevenths;
            ig65 = ig55 / j + term;
            term = term * pt * twoThirteenths;
            ig75 = ig65 / j + term;

            elfb = (((((coef75 / j + coef65) / j + coef55) / j + coef45) / j + coef35) / j + coef25) / j + coef15 + j;
            res1 = (ig7 * coef7 + ig6 * coef6 + ig5 * coef5 + ig4 * coef4 + ig3 * coef3 + ig2 * coef2 + coef1) * Sqrt(j);
            res2 = (ig75 * coef75 + ig65 * coef65 + ig55 * coef55 + ig45 * coef45 + ig35 * coef35 + ig25 * coef25 + coef15) * s2pt;

            if (comp)
            {
                if (diffFromMean < 0d)
                {
                    poissonApproxRet = ig05 - (res1 - res2) * cnormalDensity / elfb;
                }
                else
                {
                    poissonApproxRet = 1d - ig05 - (res1 + res2) * cnormalDensity / elfb;
                }
            }
            else if (diffFromMean < 0d)
            {
                poissonApproxRet = 1d - ig05 + (res1 - res2) * cnormalDensity / elfb;
            }
            else
            {
                poissonApproxRet = ig05 + (res1 + res2) * cnormalDensity / elfb;
            }

            return poissonApproxRet;
        }

        private static double cpoisson(double K, double lambda, double dfm)
        {
            double cpoissonRet = default;
            // //Probability that poisson variate with mean lambda has value <= k (diffFromMean = lambda-k) calculated by various methods.
            if (K >= 21.0d & Abs(dfm) < 0.3d * K)
            {
                cpoissonRet = poissonApprox(K, dfm, false);
            }
            else if (lambda > K & lambda >= 1.0d)
            {
                cpoissonRet = poisson1(K, lambda, dfm);
            }
            else
            {
                cpoissonRet = 1.0d - poisson2(K + 1.0d, lambda, dfm - 1.0d);
            }

            return cpoissonRet;
        }

        private static double comppoisson(double K, double lambda, double dfm)
        {
            double comppoissonRet = default;
            // //Probability that poisson variate with mean lambda has value > k (diffFromMean = lambda-k) calculated by various methods.
            if (K >= 21d & Abs(dfm) < 0.3d * K)
            {
                comppoissonRet = poissonApprox(K, dfm, true);
            }
            else if (lambda > K & lambda >= 1.0d)
            {
                comppoissonRet = 1.0d - poisson1(K, lambda, dfm);
            }
            else
            {
                comppoissonRet = poisson2(K + 1.0d, lambda, dfm - 1.0d);
            }

            return comppoissonRet;
        }

        private static double invpoisson(double K, double prob)
        {
            double invpoissonRet = default;
            // //Inverse of poisson. Calculates mean such that poisson(k,mean,mean-k)=prob.
            // //Require prob to be in the range 0..1, k should be -1/2 or non-negative
            double q, xp, temp, temp2, dfm, qdif;
            if (K == 0d)
            {
                invpoissonRet = -Log(prob + 9.99988867182683E-321d);
            }
            else if (prob > 0.5d)
            {
                invpoissonRet = invcomppoisson(K, 1d - prob);
            }
            else // /*if (k > 0#)*/ then
            {
                xp = invcnormal(prob);
                dfm = 0.5d * xp * (xp - Sqrt(4.0d * K + xp * xp));
                q = -1d;
                qdif = -dfm;
                if (Abs(qdif) < 1.0d)
                {
                    qdif = 1.0d;
                }
                while (Abs(q - prob) > prob * 0.00000000000001d & Abs(qdif) > (1.0d + Abs(dfm)) * 0.0000000001d)
                {
                    q = cpoisson(K, K + dfm, dfm);
                    if (q == 0.0d)
                    {
                        qdif = qdif / 2.0d;
                        dfm = dfm + qdif;
                        q = -1.0d;
                    }
                    else
                    {
                        temp2 = poissonTerm(K, K + dfm, dfm);
                        if (temp2 == 0.0d)
                        {
                            qdif = qdif / 2.0d;
                            dfm = dfm + qdif;
                            q = -1.0d;
                        }
                        else
                        {
                            temp = (q - prob) / prob;
                            if (Abs(temp) > 0.5d)
                            {
                                qdif = -2.0d * q * Log(q / prob) / (1.0d + Sqrt(Log(prob) / Log(q))) / temp2;
                            }
                            else
                            {
                                qdif = -2.0d * q * log0(temp) / (1.0d + Sqrt(Log(prob) / Log(q))) / temp2;
                            }
                            if (qdif > K + dfm)
                            {
                                qdif = dfm / 2.0d;
                                dfm = dfm - qdif;
                                q = -1.0d;
                            }
                            else
                            {
                                dfm = dfm - qdif;
                            }
                        }
                    }
                }
                invpoissonRet = K + dfm;
            }

            return invpoissonRet;
        }

        private static double invcomppoisson(double K, double prob)
        {
            double invcomppoissonRet = default;
            // //Inverse of comppoisson. Calculates mean such that comppoisson(k,mean,mean-k)=prob.
            // //Require prob to be in the range 0..1, k should be -1/2 or non-negative
            double qdif, dfm, temp2, temp, xp, q, lambda;
            bool qdifset;
            if (prob > 0.5d)
            {
                invcomppoissonRet = invpoisson(K, 1d - prob);
            }
            else if (K == 0d)
            {
                invcomppoissonRet = -log0(-prob);
            }
            else // /*if (k > 0)*/ then
            {
                xp = invcnormal(prob);
                dfm = 0.5d * xp * (xp + Sqrt(4d * K + xp * xp));
                lambda = K + dfm;
                if (lambda < 1d & K < 40d)
                {
                    lambda = Exp(Log(prob / poissonTerm(K + 1d, 1d, K)) / (K + 1d));
                    dfm = lambda - K;
                }
                q = -1d;
                qdif = lambda;
                qdifset = false;
                while (Abs(q - prob) > prob * 0.00000000000001d & Abs(qdif) > Min(lambda, Abs(dfm)) * 0.0000000001d)
                {
                    q = comppoisson(K, lambda, dfm);
                    if (q == 0d)
                    {
                        if (qdifset)
                        {
                            qdif = qdif / 2d;
                            dfm = dfm + qdif;
                            lambda = lambda + qdif;
                        }
                        else
                        {
                            lambda = 2d * lambda;
                            qdif = qdif * 2d;
                            dfm = lambda - K;
                        }
                        q = -1d;
                    }
                    else
                    {
                        temp2 = poissonTerm(K, lambda, dfm);
                        if (temp2 == 0d)
                        {
                            if (qdifset)
                            {
                                qdif = qdif / 2d;
                                dfm = dfm + qdif;
                                lambda = lambda + qdif;
                            }
                            else
                            {
                                lambda = 2d * lambda;
                                qdif = qdif * 2d;
                                dfm = lambda - K;
                            }
                            q = -1d;
                        }
                        else
                        {
                            temp = (q - prob) / prob;
                            if (Abs(temp) > 0.5d)
                            {
                                qdif = 2d * q * Log(q / prob) / (1d + Sqrt(Log(prob) / Log(q))) / temp2;
                            }
                            else
                            {
                                qdif = 2d * q * log0(temp) / (1d + Sqrt(Log(prob) / Log(q))) / temp2;
                            }
                            if (qdif > lambda)
                            {
                                lambda = lambda / 10d;
                                qdif = dfm;
                                dfm = lambda - K;
                                qdif = qdif - dfm;
                                q = -1d;
                            }
                            else
                            {
                                lambda = lambda - qdif;
                                dfm = dfm - qdif;
                            }
                            qdifset = true;
                        }
                    }
                    if (Abs(dfm) > lambda)
                    {
                        dfm = lambda - K;
                    }
                    else
                    {
                        lambda = K + dfm;
                    }
                }
                invcomppoissonRet = lambda;
            }

            return invcomppoissonRet;
        }

        private static double binomialTerm(double i, double j, double p, double q, double diffFromMean)
        {
            double binomialTermRet = default;
            // //Probability that binomial variate with sample size i+j and event prob p (=1-q) has value i (diffFromMean = (i+j)*p-i)
            double c2, c1, c3;
            double logbinomialTerm, c6, c4, c5, ps, dfm;

            if (i == 0d & j <= 0d)
            {
                exact = true;
                binomialTermRet = 1d;
            }
            else if (i <= -1 | j < 0d)
            {
                exact = true;
                binomialTermRet = 0d;
            }
            else
            {
                exact = false;
                c1 = i + 1d + j;
                if (p < q)
                {
                    c2 = i;
                    c3 = j;
                    ps = p;
                    dfm = diffFromMean;
                }
                else
                {
                    c3 = i;
                    c2 = j;
                    ps = q;
                    dfm = -diffFromMean;
                }

                c5 = (dfm - (1d - ps)) / (c2 + 1d);
                c6 = -(dfm + ps) / (c3 + 1d);

                if (c5 < minLog1Value)
                {
                    if (c2 == 0d)
                    {
                        logbinomialTerm = c3 * log0(-ps);
                        binomialTermRet = Exp(logbinomialTerm);
                    }
                    else if (ps == 0d & c2 > 0d)
                    {
                        exact = true;
                        binomialTermRet = 0d;
                    }
                    else
                    {
                        c4 = logfbit(i + j) - logfbit(i) - logfbit(j);
                        logbinomialTerm = c4 + c2 * (Log(ps * c1 / (c2 + 1d)) - c5) - c5 + c3 * log1(c6) - c6;
                        binomialTermRet = Exp(logbinomialTerm) * Sqrt(c1 / ((c2 + 1d) * (c3 + 1d) * twoPi));
                    }
                }
                else
                {
                    c4 = logfbit(i + j) - logfbit(i) - logfbit(j);
                    logbinomialTerm = c4 + (c2 * log1(c5) - c5) + (c3 * log1(c6) - c6);
                    binomialTermRet = Exp(logbinomialTerm) * Sqrt(c1 / ((c2 + 1d) * (c3 + 1d) * twoPi));
                }
            }

            return binomialTermRet;
        }

        private static double binomialcf(double ii, double jj, double pp, double qq, double diffFromMean, bool comp)
        {
            double binomialcfRet = default;
            // //Probability that binomial variate with sample size ii+jj and event prob pp (=1-qq) has value <=i (diffFromMean = (ii+jj)*pp-ii). If comp the returns 1 - probability.
            double b1, a1, p, prob, q, a2, b2;
            double q1, c4, c2, c1, c3, n1, dfm;
            double ip1, nj, j, i, ni, numb, cfValue;
            bool swapped;

            if (ii > -1d & ii < 0d)
            {
                ip1 = -ii;
                ii = ip1 - 1d;
            }
            else
            {
                ip1 = ii + 1d;
            }
            n1 = ii + 3d + jj;
            if (ii < 0d)
            {
                cfValue = cfVSmall;
                swapped = false;
            }
            else if (pp > qq)
            {
                cfValue = cfSmall;
                swapped = n1 * qq >= jj + 1d;
            }
            else
            {
                cfValue = cfSmall;
                swapped = n1 * pp <= ii + 2d;
            }
            if (!swapped)
            {
                i = ii;
                j = jj;
                p = pp;
                q = qq;
                dfm = diffFromMean;
            }
            else
            {
                j = ip1;
                ip1 = jj;
                i = jj - 1d;
                p = qq;
                q = pp;
                dfm = 1d - diffFromMean;
            }
            if (i > -1d & (j <= 0d | p == 0d))
            {
                exact = true;
                prob = 1d;
            }
            else if (i > -1d & i < 0d | i == -1d & ip1 > 0d)
            {
                prob = binomialTerm(ip1, j, p, q, (ip1 + j) * p - ip1) * ip1 / ((ip1 + j) * p);
                dfm = (i + j) * p - i;
            }
            else
            {
                prob = binomialTerm(i, j, p, q, dfm);
            }
            if (exact | prob == 0d)
            {
                if (swapped == comp)
                {
                    binomialcfRet = prob;
                }
                else
                {
                    binomialcfRet = 1d - prob;
                }
                return binomialcfRet;
            }

            int sumAlways, sumFactor;
            sumAlways = 0;
            sumFactor = 6;
            a1 = 0d;
            if (i > sumAlways)
            {
                numb = Conversion.Fix(sumFactor * Sqrt(p + 0.5d) * Exp(Log(n1 * p * q) / 3d));
                numb = Conversion.Fix(numb - dfm);
                if (numb > i)
                {
                    numb = Conversion.Fix(i);
                }
            }
            else
            {
                numb = Conversion.Fix(i);
            }
            if (numb < 0d)
            {
                numb = 0d;
            }

            b1 = 1d;
            q1 = q + 1d;
            a2 = (i - numb) * q;
            b2 = dfm + numb + 1d;
            c1 = 0d;
            c2 = a2;
            c4 = b2;
            while (Abs(a2 * b1 - a1 * b2) > Abs(cfValue * b1 * a2))
            {

                c1 = c1 + 1d;
                c2 = c2 - q;
                c3 = c1 * c2;
                c4 = c4 + q1;
                a1 = c4 * a2 + c3 * a1;
                b1 = c4 * b2 + c3 * b1;
                c1 = c1 + 1d;
                c2 = c2 - q;
                c3 = c1 * c2;
                c4 = c4 + q1;
                a2 = c4 * a1 + c3 * a2;
                b2 = c4 * b1 + c3 * b2;
                if (Abs(b2) > scalefactor)
                {
                    a1 = a1 * scalefactor2;
                    b1 = b1 * scalefactor2;
                    a2 = a2 * scalefactor2;
                    b2 = b2 * scalefactor2;
                }
                else if (Abs(b2) < scalefactor2)
                {
                    a1 = a1 * scalefactor;
                    b1 = b1 * scalefactor;
                    a2 = a2 * scalefactor;
                    b2 = b2 * scalefactor;
                }
                if (c2 < 0d & cfValue > cfVSmall)
                {
                    cfValue = cfVSmall;
                }
            }
            a1 = a2 / b2;

            ni = (i - numb + 1d) * q;
            nj = (j + numb) * p;
            while (numb > 0d)
            {
                a1 = (1d + a1) * (ni / nj);
                ni = ni + q;
                nj = nj - p;
                numb = numb - 1d;
            }

            a1 = (1d + a1) * prob;
            if (swapped == comp)
            {
                binomialcfRet = a1;
            }
            else
            {
                binomialcfRet = 1d - a1;
            }

            return binomialcfRet;

        }

        private static double binApprox(double a, double b, double diffFromMean, bool comp)
        {
            double binApproxRet = default;
            // //Asymptotic expansion to calculate the probability that binomial variate has value <= a (diffFromMean = (a+b)*p-a). If comp then calulate 1-probability.
            double n, n1;
            double lvv, tp, t1, pq1, mfac, res, lval;
            double ib2, ib35, ib15, ib05, ib25, ib3;
            double coef25, elfb, coef15, coef35;

            exact = false;
            n = a + b;
            n1 = n + 1d;
            lvv = b - n * diffFromMean;
            lval = (a * log1(lvv / (a * n1)) + b * log1(-lvv / (b * n1))) / n;
            tp = -expm1(lval);

            mfac = n1 * tp;
            ib2 = 1d + mfac;
            mfac = 2d * mfac;
            t1 = (n + 2d) * tp;
            ib3 = ib2 + mfac * t1;
            ib05 = tdistexp(tp, 1d - tp, n1 * lval, 2d * n1);
            ib15 = Sqrt(mfac);
            mfac = t1 * twoThirds;
            ib25 = 1d + mfac;
            ib35 = ib25 + mfac * (n + 3d) * tp * twoFifths;

            pq1 = n * n / (a * b);

            res = (ib2 * (1d + 2d * pq1) / 135d - 2d * ib3 * ((2d * pq1 - 43d) * pq1 - 22d) / (2835d * (n + 3d))) / (n + 2d);
            res = (oneThird - res) * 2d * Sqrt(pq1 / n1) * (a - b) / n;

            n1 = (n + 1.5d) * (n + 2.5d);
            coef15 = (-17d + 2d * pq1) / (24d * (n + 1.5d));
            coef25 = (-503d + 4d * pq1 * (19d + pq1)) / (1152d * n1);
            coef35 = (-315733d + pq1 * (53310d + pq1 * (8196d - 1112d * pq1))) / (414720d * n1 * (n + 3.5d));
            elfb = coef35 + coef25 + coef15 + 1d;

            if (comp)
            {
                if (lvv > 0d)
                {
                    binApproxRet = ib05 - (res - ib15 * (coef35 * ib35 + coef25 * ib25 + coef15)) * approxtdistDens / elfb;
                }
                else
                {
                    binApproxRet = 1d - ib05 - (res + ib15 * (coef35 * ib35 + coef25 * ib25 + coef15)) * approxtdistDens / elfb;
                }
            }
            else if (lvv > 0d)
            {
                binApproxRet = 1d - ib05 + (res - ib15 * (coef35 * ib35 + coef25 * ib25 + coef15)) * approxtdistDens / elfb;
            }
            else
            {
                binApproxRet = ib05 + (res + ib15 * (coef35 * ib35 + coef25 * ib25 + coef15)) * approxtdistDens / elfb;
            }

            return binApproxRet;
        }

        private static double binomial(double ii, double jj, double pp, double qq, double diffFromMean)
        {
            double binomialRet = default;
            // //Probability that binomial variate with sample size ii+jj and event prob pp (=1-qq) has value <=i (diffFromMean = (ii+jj)*pp-ii).
            double mij;
            mij = Min(ii, jj);
            if (mij > 500d & Abs(diffFromMean) < 0.01d * mij)
            {
                binomialRet = binApprox(jj - 1d, ii, diffFromMean, false);
            }
            else
            {
                binomialRet = binomialcf(ii, jj, pp, qq, diffFromMean, false);
            }

            return binomialRet;
        }

        private static double compbinomial(double ii, double jj, double pp, double qq, double diffFromMean)
        {
            double compbinomialRet = default;
            // //Probability that binomial variate with sample size ii+jj and event prob pp (=1-qq) has value >i (diffFromMean = (ii+jj)*pp-ii).
            double mij;
            mij = Min(ii, jj);
            if (mij > 500d & Abs(diffFromMean) < 0.01d * mij)
            {
                compbinomialRet = binApprox(jj - 1d, ii, diffFromMean, true);
            }
            else
            {
                compbinomialRet = binomialcf(ii, jj, pp, qq, diffFromMean, true);
            }

            return compbinomialRet;
        }

        private static double invbinom(double K, double m, double prob)
        {
            double invbinomRet = default;
            // //Inverse of binomial. Delivers event probability p (q held in oneMinusP in case required) so that binomial(k,m,p,oneMinusp,dfm) = prob.
            // //Note that dfm is calculated accurately but never made available outside of this routine.
            // //Require prob to be in the range 0..1, m should be positive and k should be >= 0
            double temp1, temp2;
            if (prob > 0.5d)
            {
                temp2 = invcompbinom(K, m, 1d - prob);
            }
            else
            {
                temp1 = invcompbinom(m - 1d, K + 1d, prob);
                temp2 = oneMinusP;
                oneMinusP = temp1;
            }
            invbinomRet = temp2;
            return invbinomRet;
        }

        private static double invcompbinom(double K, double m, double prob)
        {
            double invcompbinomRet = default;
            // //Inverse of compbinomial. Delivers event probability p (q held in oneMinusP in case required) so that compbinomial(k,m,p,oneMinusp,dfm) = prob.
            // //Note that dfm is calculated accurately but never made available outside of this routine.
            // //Require prob to be in the range 0..1, m should be positive and k should be >= -0.5
            double temp2, dif, q, n, xp2, xp, dfm, p, pr, temp, result;
            result = -1d;
            n = K + m;
            if (prob > 0.5d)
            {
                result = invbinom(K, m, 1d - prob);
            }
            else if (K == 0d)
            {
                result = log0(-prob) / n;
                if (Abs(result) < 1d)
                {
                    result = -expm1(result);
                    oneMinusP = 1d - result;
                }
                else
                {
                    oneMinusP = Exp(result);
                    result = 1d - oneMinusP;
                }
            }
            else if (m == 1d)
            {
                result = Log(prob) / n;
                if (Abs(result) < 1d)
                {
                    oneMinusP = -expm1(result);
                    result = 1d - oneMinusP;
                }
                else
                {
                    result = Exp(result);
                    oneMinusP = 1d - result;
                }
            }
            else
            {
                pr = -1d;
                xp = invcnormal(prob);
                xp2 = xp * xp;
                temp = xp * Sqrt(n * (4d * K * m + n * xp2));
                dfm = (xp2 * (m - K) + temp) / (2d * (n + xp2));
                q = (m - dfm) / n;
                p = 2d * K * K / (n * (2d * K + xp2) - temp);
                dif = -dfm / n;
                if (dif == 0d)
                {
                    dif = 1d;
                }
                while (Abs(pr - prob) > prob * 0.00000000001d & n * Abs(dif) > Min(Abs(dfm), n * Min(p, q)) * 0.00000000001d)
                {
                    pr = compbinomial(K, m, p, q, dfm);
                    if (pr < 9.99988867182683E-321d) // /*Should not be happenning often */
                    {
                        dif = dif / 2d;
                        dfm = dfm + n * dif;
                        p = p + dif;
                        q = q - dif;
                        pr = -1d;
                    }
                    else
                    {
                        temp2 = binomialTerm(K, m, p, q, dfm) * m / q;
                        if (temp2 < 9.99988867182683E-321d) // /*Should not be happenning often */
                        {
                            dif = dif / 2d;
                            dfm = dfm + n * dif;
                            p = p + dif;
                            q = q - dif;
                            pr = -1d;
                        }
                        else
                        {
                            temp = (pr - prob) / prob;
                            if (Abs(temp) > 0.5d)
                            {
                                dif = 2d * pr * Log(pr / prob) / (1d + Sqrt(Log(prob) / Log(pr))) / temp2;
                            }
                            else
                            {
                                dif = 2d * pr * log0(temp) / (1d + Sqrt(Log(prob) / Log(pr))) / temp2;
                            }
                            if (q + dif <= 0d) // /*not v. good */
                            {
                                dif = -0.9999d * q;
                                dfm = dfm - n * dif;
                                p = p - dif;
                                q = q + dif;
                                pr = -1d;
                            }
                            else if (p - dif <= 0d)  // /*v. good */
                            {
                                temp = Exp(Log(prob / pr) / (K + 1d));
                                dif = p;
                                p = temp * p;
                                dif = p - dif;
                                dfm = n * p - K;
                                q = 1d - p;
                                pr = -1d;
                            }
                            else
                            {
                                dfm = dfm - n * dif;
                                p = p - dif;
                                q = q + dif;
                            }
                        }
                    }
                }
                result = p;
                oneMinusP = q;
            }
            invcompbinomRet = result;
            return invcompbinomRet;
        }

        private static double abMinuscd(double a, double b, double c, double d)
        {
            double abMinuscdRet = default;
            double r2, d2, b2, d1, b1, a1, c1, a2, c2, r1, r3;
            a2 = Conversion.Fix(a / twoTo27) * twoTo27;
            a1 = a - a2;
            b2 = Conversion.Fix(b / twoTo27) * twoTo27;
            b1 = b - b2;
            c2 = Conversion.Fix(c / twoTo27) * twoTo27;
            c1 = c - c2;
            d2 = Conversion.Fix(d / twoTo27) * twoTo27;
            d1 = d - d2;
            r1 = a1 * b1 - c1 * d1;
            r2 = a2 * b1 - c1 * d2 + (a1 * b2 - c2 * d1);
            r3 = a2 * b2 - c2 * d2;
            abMinuscdRet = r3 + (r2 + r1);
            return abMinuscdRet;
        }

        private static double aTimes2Powerb(double a, short b)
        {
            double aTimes2PowerbRet = default;
            if (b > 709)
            {
                a = a * scalefactor * scalefactor;
                b = (short)(b - 512);
            }
            else if (b < -709)
            {
                a = a * scalefactor2 * scalefactor2;
                b = (short)(b + 512);
            }
            aTimes2PowerbRet = a * Pow(2d, b);
            return aTimes2PowerbRet;
        }

        private static double GeneralabMinuscd(double a, double b, double c, double d)
        {
            double GeneralabMinuscdRet = default;
            double cc, ca, s, cb, cd;
            short pc, pa, l2, pb, pd;
            s = a * b - c * d;
            if (a <= 0d | b <= 0d | c <= 0d | d <= 0d)
            {
                GeneralabMinuscdRet = s;
                return GeneralabMinuscdRet;
            }
            else if (s < 0d)
            {
                GeneralabMinuscdRet = -GeneralabMinuscd(c, d, a, b);
                return GeneralabMinuscdRet;
            }
            l2 = (short)Round(Conversion.Fix(Log(a) / Log(2d)));
            pa = (short)(51 - l2);
            ca = aTimes2Powerb(a, pa);
            l2 = (short)Round(Conversion.Fix(Log(b) / Log(2d)));
            pb = (short)(51 - l2);
            cb = aTimes2Powerb(b, pb);
            l2 = (short)Round(Conversion.Fix(Log(c) / Log(2d)));
            pc = (short)(51 - l2);
            cc = aTimes2Powerb(c, pc);
            pd = (short)((short)(pa + pb) - pc);
            cd = aTimes2Powerb(d, pd);
            // Modified
            //GeneralabMinuscdRet = modMathFuncs.aTimes2Powerb(abMinuscd(ca, cb, cc, cd), -(pa + pb));
            GeneralabMinuscdRet = modMathFuncs.aTimes2Powerb(abMinuscd(ca, cb, cc, cd), (short)-(pa + pb));
            return GeneralabMinuscdRet;
        }

        private static double hypergeometricTerm(double ai, double aji, double aki, double amkji)
        {
            double hypergeometricTermRet = default;
            // // Probability that hypergeometric variate from a population with total type Is of aki+ai, total type IIs of amkji+aji, has ai type Is and aji type IIs selected.
            double amj, am, aj, ak, amk;
            double amj1, aji1, am1, aj1, cjkmi, ai1, ak1, aki1, amk1, amkji1;
            double c5, c3, c1, c4, loghypergeometricTerm;

            ak = aki + ai;
            amk = amkji + aji;
            aj = aji + ai;
            am = amk + ak;
            amj = amkji + aki;
            if (am > max_discrete)
            {
                hypergeometricTermRet = modConstant.gcInfinity;
                return hypergeometricTermRet;
            }
            if (ai == 0d & (aji <= 0d | aki <= 0d | amj < 0d | amk < 0d))
            {
                exact = true;
                hypergeometricTermRet = 1d;
            }
            else if (ai > 0d & Min(aki, aji) == 0d & Max(amj, amk) == 0d)
            {
                exact = true;
                hypergeometricTermRet = 1d;
            }
            else if (ai >= 0d & amkji > -1d & aki > -1d & aji >= 0d)
            {
                exact = false;
                c1 = logfbit(amkji) + logfbit(aki) + logfbit(aji) + logfbit(am) + logfbit(ai);
                c1 = logfbit(amk) + logfbit(ak) + logfbit(aj) + logfbit(amj) - c1;
                ai1 = ai + 1d;
                aj1 = aj + 1d;
                ak1 = ak + 1d;
                am1 = am + 1d;
                aki1 = aki + 1d;
                aji1 = aji + 1d;
                amk1 = amk + 1d;
                amj1 = amj + 1d;
                amkji1 = amkji + 1d;
                cjkmi = GeneralabMinuscd(aji, aki, ai, amkji);
                c5 = (cjkmi - ai) / (amkji1 * am1);
                if (c5 < minLog1Value)
                {
                    c3 = amkji * (Log(amj1 * amk1 / (amkji1 * am1)) - c5) - c5;
                }
                else
                {
                    c3 = amkji * log1(c5) - c5;
                }

                c5 = (-cjkmi - aji) / (aki1 * am1);
                if (c5 < minLog1Value)
                {
                    c4 = aki * (Log(ak1 * amj1 / (aki1 * am1)) - c5) - c5;
                }
                else
                {
                    c4 = aki * log1(c5) - c5;
                }

                c3 = c3 + c4;
                c5 = (-cjkmi - aki) / (aji1 * am1);
                if (c5 < minLog1Value)
                {
                    c4 = aji * (Log(aj1 * amk1 / (aji1 * am1)) - c5) - c5;
                }
                else
                {
                    c4 = aji * log1(c5) - c5;
                }



                c3 = c3 + c4;
                c5 = (cjkmi - amkji) / (ai1 * am1);
                if (c5 < minLog1Value)
                {
                    c4 = ai * (Log(aj1 * ak1 / (ai1 * am1)) - c5) - c5;
                }
                else
                {
                    c4 = ai * log1(c5) - c5;
                }

                c3 = c3 + c4;
                loghypergeometricTerm = c1 + 1d / am1 + c3;

                hypergeometricTermRet = Exp(loghypergeometricTerm) * Sqrt(amk1 * ak1 * (aj1 * amj1) / (amkji1 * aki1 * aji1 * (am1 * ai1) * twoPi));
            }
            else
            {
                exact = true;
                hypergeometricTermRet = 0d;
            }

            return hypergeometricTermRet;

        }


        private static double hypergeometric(double ai, double aji, double aki, double amkji, bool comp)
        {
            double hypergeometricRet = default;
            // // Probability that hypergeometric variate from a population with total type Is of aki+ai, total type IIs of amkji+aji, has up to ai type Is selected in a sample of size aji+ai.
            double prob;
            double bn, b2, a2, a1, b1, an, bnAdd;
            double c3, c1, c2, c4;
            double numb, mkji, ji, i, ki, njj, maxSums;
            bool swapped;
            double ip1;
            bool must_do_cf, allIntegral;
            if (amkji > -1d & amkji < 0d)
            {
                ip1 = -amkji;
                mkji = ip1 - 1d;
                allIntegral = false;
            }
            else
            {
                ip1 = amkji + 1d;
                mkji = amkji;
                allIntegral = ai == Conversion.Fix(ai) & aji == Conversion.Fix(aji) & aki == Conversion.Fix(aki) & mkji == Conversion.Fix(mkji);
            }

            if (allIntegral)
            {
                swapped = (ai + 0.5d) * (mkji + 0.5d) >= (aki - 0.5d) * (aji - 0.5d);
            }
            else if (ai < 100d & ai == Conversion.Fix(ai) | mkji < 0d)
            {
                swapped = (ai + 0.5d) * (mkji + 0.5d) >= aki * aji + 1000d;
            }
            else if (ai < 1d)
            {
                swapped = (ai + 0.5d) * (mkji + 0.5d) >= aki * aji;
            }
            else if (aji < 1d | aki < 1d | ai < 1d & ai > 0d)
            {
                swapped = false;
            }
            else
            {
                swapped = (ai + 0.5d) * (mkji + 0.5d) >= (aki - 0.5d) * (aji - 0.5d);
            }
            if (!swapped)
            {
                i = ai;
                ji = aji;
                ki = aki;
            }
            else
            {
                i = aji - 1d;
                ji = ai + 1d;
                ki = ip1;
                ip1 = aki;
                mkji = aki - 1d;
            }
            c2 = ji + i;
            c4 = mkji + ki + c2;
            if (c4 > max_discrete)
            {
                hypergeometricRet = modConstant.gcInfinity;
                return hypergeometricRet;
            }
            if (i >= 0d & ji <= 0d | ki <= 0d | ip1 + ki <= 0d | ip1 + ji <= 0d)
            {
                exact = true;
                if (i >= 0d)
                {
                    prob = 1d;
                }
                else
                {
                    prob = 0d;
                }
            }
            else if (ip1 > 0d & ip1 < 1d)
            {
                prob = hypergeometricTerm(i, ji, ki, ip1) * (ip1 * (c4 + 1d)) / ((ki + ip1) * (ji + ip1));
            }
            else
            {
                prob = hypergeometricTerm(i, ji, ki, mkji);
            }
            hprob = prob;
            hswap = swapped;
            ha1 = 0d;

            if (exact | prob == 0d)
            {
                if (swapped == comp)
                {
                    hypergeometricRet = prob;
                }
                else
                {
                    hypergeometricRet = 1d - prob;
                }
                return hypergeometricRet;
            }

            a1 = 0d;
            int sumAlways, sumFactor;
            sumAlways = (int)Math.Round(0.0);
            sumFactor = (int)Math.Round(10.0);

            if (i < mkji)
            {
                must_do_cf = i != Conversion.Fix(i);
                maxSums = Conversion.Fix(i);
            }
            else
            {
                must_do_cf = mkji != Conversion.Fix(mkji);
                maxSums = Conversion.Fix(Max(mkji, 0d));
            }
            if (must_do_cf)
            {
                sumAlways = (int)Math.Round(0.0);
                sumFactor = (int)Math.Round(5.0);
            }
            else
            {
                sumAlways = (int)Math.Round(20.0);
                sumFactor = (int)Math.Round(10.0);
            }
            if (maxSums > sumAlways | must_do_cf)
            {
                numb = Conversion.Fix(sumFactor / c4 * Exp(Log((ki + i) * (ji + i) * (ip1 + ji) * (ip1 + ki)) / 3d));
                numb = Conversion.Fix(i - (ki + i) * (ji + i) / c4 + numb);
                if (numb < 0d)
                {
                    numb = 0d;
                }
                else if (numb > maxSums)
                {
                    numb = maxSums;
                }
            }
            else
            {
                numb = maxSums;
            }

            if (2d * numb <= maxSums | must_do_cf)
            {
                b1 = 1d;
                c1 = 0d;
                c2 = i - numb;
                c3 = mkji - numb;
                a2 = c2 * c3;
                c3 = c3 - 1d;
                b2 = GeneralabMinuscd(ki + numb + 1d, ji + numb + 1d, c2 - 1d, c3);
                bn = b2;
                bnAdd = c3 + c4 + c2 - 2d;
                while (b2 > 0d & Abs(a2 * b1 - a1 * b2) > Abs(cfVSmall * b1 * a2))
                {
                    c1 = c1 + 1d;
                    c2 = c2 - 1d;
                    an = c1 * c2 * (c3 * c4);
                    c3 = c3 - 1d;
                    c4 = c4 - 1d;
                    bn = bn + bnAdd;
                    bnAdd = bnAdd - 4d;
                    a1 = bn * a2 + an * a1;
                    b1 = bn * b2 + an * b1;
                    if (b1 > scalefactor)
                    {
                        a1 = a1 * scalefactor2;
                        b1 = b1 * scalefactor2;
                        a2 = a2 * scalefactor2;
                        b2 = b2 * scalefactor2;
                    }
                    c1 = c1 + 1d;
                    c2 = c2 - 1d;
                    an = c1 * c2 * (c3 * c4);
                    c3 = c3 - 1d;
                    c4 = c4 - 1d;
                    bn = bn + bnAdd;
                    bnAdd = bnAdd - 4d;
                    a2 = bn * a1 + an * a2;
                    b2 = bn * b1 + an * b2;
                    if (b2 > scalefactor)
                    {
                        a1 = a1 * scalefactor2;
                        b1 = b1 * scalefactor2;
                        a2 = a2 * scalefactor2;
                        b2 = b2 * scalefactor2;
                    }
                }
                if (b1 < 0d | b2 < 0d)
                {
                    hypergeometricRet = modConstant.gcInfinity;
                    return hypergeometricRet;
                }
                else
                {
                    a1 = a2 / b2;
                }
            }
            else
            {
                numb = maxSums;
            }

            c1 = i - numb + 1d;
            c2 = mkji - numb + 1d;
            c3 = ki + numb;
            c4 = ji + numb;
            var loopTo = numb;
            for (njj = 1d; njj <= loopTo; njj++)
            {
                a1 = (1d + a1) * (c1 * c2 / (c3 * c4));
                c1 = c1 + 1d;
                c2 = c2 + 1d;
                c3 = c3 - 1d;
                c4 = c4 - 1d;
            }

            ha1 = a1;
            a1 = (1d + a1) * prob;
            if (swapped == comp)
            {
                hypergeometricRet = a1;
            }
            else if (a1 > 0.99d)
            {
                hypergeometricRet = modConstant.gcInfinity;
            }
            else
            {
                hypergeometricRet = 1d - a1;
            }

            return hypergeometricRet;
        }

        private static double compgfunc(double x, double a)
        {
            double compgfuncRet = default;
            // //Calculates a*x(1/(a+1) - x/1*(1/(a+2) - x/2*(1/(a+3) - ...)))
            // //Mainly for calculating the complement of gamma(x,a) for small a and x <= 1.
            // //a should be close to 0, x >= 0 & x <=1
            double d, term, sum;
            term = x;
            d = 2d;
            sum = term / (a + 1d);
            while (Abs(term) > Abs(sum * sumAcc))
            {
                term = -term * x / d;
                sum = sum + term / (a + d);
                d = d + 1d;
            }
            compgfuncRet = a * sum;
            return compgfuncRet;
        }

        private static double lngammaexpansion(double a)
        {
            double lngammaexpansionRet = default;
            // //Calculates log(gamma(a+1)) accurately for for small a (0 < a & a < 0.5).
            // //Uses Abramowitz & Stegun's series 6.1.33
            // //Mainly for calculating the complement of gamma(x,a) for small a and x <= 1.
            // //

            // Modified
            //object coeffs;
            double[] coeffs; // "Variant" rather than  "coefs(40) as Double"  to permit use of Array assignment
                           // // for i < 40 coeffs[i] holds (zeta(i+2)-1)/(i+2), coeffs[40] holds (zeta(i+2)-1)
                           // UPGRADE_WARNING: Array has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
                           // UPGRADE_WARNING: Couldn't resolve default property of object coeffs. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
            coeffs = new double[] { 0.322467033424113d, 6.73523010531981E-02d, 2.05808084277845E-02d, 7.38555102867399E-03d, 2.89051033074152E-03d, 1.19275391170326E-03d, 5.09669524743042E-04d, 2.23154758453579E-04d, 9.94575127818085E-05d, 4.49262367381331E-05d, 2.05072127756707E-05d, 9.4394882752684E-06d, 4.37486678990749E-06d, 2.03921575380137E-06d, 9.55141213040742E-07d, 4.49246919876457E-07d, 2.12071848055547E-07d, 1.00432248239681E-07d, 4.76981016936398E-08d, 2.27110946089432E-08d, 1.0838659214897E-08d, 5.18347504197005E-09d, 2.48367454380248E-09d, 1.19214014058609E-09d, 5.73136724167886E-10d, 2.75952288512423E-10d, 1.33047643742445E-10d, 6.4229645638381E-11d, 3.10442477473223E-11d, 1.50213840807541E-11d, 7.27597448023908E-12d, 3.52774247657592E-12d, 1.71199179055962E-12d, 8.31538584142029E-13d, 4.04220052528944E-13d, 1.96647563109662E-13d, 9.57363038783856E-14d, 4.66407602642837E-14d, 2.27373696006597E-14d, 1.10913994708345E-14d, 2.27373684582465E-13d };
            //coeffs = new object[] { 0.322467033424113d, 6.73523010531981E-02d, 2.05808084277845E-02d, 7.38555102867399E-03d, 2.89051033074152E-03d, 1.19275391170326E-03d, 5.09669524743042E-04d, 2.23154758453579E-04d, 9.94575127818085E-05d, 4.49262367381331E-05d, 2.05072127756707E-05d, 9.4394882752684E-06d, 4.37486678990749E-06d, 2.03921575380137E-06d, 9.55141213040742E-07d, 4.49246919876457E-07d, 2.12071848055547E-07d, 1.00432248239681E-07d, 4.76981016936398E-08d, 2.27110946089432E-08d, 1.0838659214897E-08d, 5.18347504197005E-09d, 2.48367454380248E-09d, 1.19214014058609E-09d, 5.73136724167886E-10d, 2.75952288512423E-10d, 1.33047643742445E-10d, 6.4229645638381E-11d, 3.10442477473223E-11d, 1.50213840807541E-11d, 7.27597448023908E-12d, 3.52774247657592E-12d, 1.71199179055962E-12d, 8.31538584142029E-13d, 4.04220052528944E-13d, 1.96647563109662E-13d, 9.57363038783856E-14d, 4.66407602642837E-14d, 2.27373696006597E-14d, 1.10913994708345E-14d, 2.27373684582465E-13d };
            double lgam;
            short i;
            // UPGRADE_WARNING: Couldn't resolve default property of object coeffs(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
            
            // Modified
            //lgam = Conversions.ToDouble(Operators.MultiplyObject(coeffs((object)40), logcf(-a / 2d, 42d, 1d)));
            lgam = Conversions.ToDouble(Operators.MultiplyObject(coeffs[40], logcf(-a / 2d, 42d, 1d)));
            for (i = 39; i >= 0; i += -1)
                // UPGRADE_WARNING: Couldn't resolve default property of object coeffs(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                
                // Modified
                //lgam = Conversions.ToDouble(Operators.SubtractObject(coeffs((object)i), a * lgam));
                lgam = Conversions.ToDouble(Operators.SubtractObject(coeffs[i], a * lgam));
            lngammaexpansionRet = (a * lgam - eulers_const) * a - log1(a);
            return lngammaexpansionRet;
        }

        private static double incgamma(double x, double a, bool comp)
        {
            double incgammaRet = default;
            // //Calculates gamma-cdf for small a (complementary gamma-cdf if comp).
            double r;
            if (comp)
            {
                r = -expm1(a * Log(x) - lngammaexpansion(a));
                incgammaRet = r + compgfunc(x, a) * (1d - r);
            }
            else
            {
                incgammaRet = Exp(a * Log(x) - lngammaexpansion(a)) * (1d - compgfunc(x, a));
            }

            return incgammaRet;
        }

        private static double invincgamma(double a, double prob, bool comp)
        {
            double invincgammaRet = default;
            // //Calculates inverse of gamma for small a (inverse of complementary gamma if comp).
            double dif, z, x, ga, deriv, W, pr;
            if (prob > 0.5d)
            {
                invincgammaRet = invincgamma(a, 1d - prob, !comp);
                return invincgammaRet;
            }
            else if (comp)
            {
                ga = -expm1(lngammaexpansion(a));
                x = -Log(prob * (1d - ga) / a);
                if (x < 0.5d)
                {
                    pr = Exp(log0(-(ga + prob * (1d - ga))) / a);
                    if (x < pr)
                    {
                        x = pr;
                    }
                }
                dif = x;
                pr = -1d;
                while (Abs(pr - prob) > prob * 0.000000000001d & Abs(dif) > 0.0000000001d * Max(1E-308d, x))
                {
                    deriv = poissonTerm(a, x, x - a) * a; // value of derivative is actually deriv/x but it can overflow when x is denormal...
                    if (x > 1d)
                    {
                        pr = poisson1(-a, x, 0d);
                    }
                    else
                    {
                        z = compgfunc(x, a);
                        W = -expm1(a * Log(x));
                        W = z + W * (1d - z);
                        pr = (W - ga) / (1d - ga);
                    }
                    dif = x * (pr / deriv) * log0((pr - prob) / prob); // ...so multiply by x in slightly different order
                    x = x + dif;
                    if (x < 0d)
                    {
                        invincgammaRet = 0d;
                        return invincgammaRet;
                    }
                }
            }
            else
            {
                ga = Exp(lngammaexpansion(a));
                x = Exp(Log(prob * ga) / a);
                if (x < 9.99999999999997E-311d)
                {
                    invincgammaRet = x;
                    return invincgammaRet;
                }
                z = 1d - compgfunc(x, a);
                deriv = poissonTerm(a, x, x - a) * a / x;
                pr = prob * z;
                dif = pr / deriv * log0((pr - prob) / prob);
                x = x - dif;
                while (Abs(pr - prob) > prob * 0.000000000001d & Abs(dif) > 0.0000000001d * Max(1E-308d, x))
                {
                    deriv = poissonTerm(a, x, x - a) * a / x;
                    if (x > 1d)
                    {
                        pr = 1d - poisson1(-a, x, 0d);
                    }
                    else
                    {
                        pr = (1d - compgfunc(x, a)) * Exp(a * Log(x)) / ga;
                    }
                    dif = pr / deriv * log0((pr - prob) / prob);
                    x = x - dif;
                }
            }
            invincgammaRet = x;
            return invincgammaRet;
        }

        private static double gamma(double n, double a)
        {
            double gammaRet = default;
            if (a < 1d & n < 1d)
            {
                gammaRet = incgamma(n, a, false);
            }
            else if (a >= 1d)
            {
                gammaRet = comppoisson(a - 1d, n, n - a + 1d);
            }
            else
            {
                gammaRet = 1d - poisson1(-a, n, 0d);
            }

            return gammaRet;
        }

        private static double compgamma(double n, double a)
        {
            double compgammaRet = default;
            if (a < 1d & n < 1d)
            {
                compgammaRet = incgamma(n, a, true);
            }
            else if (a >= 1d)
            {
                compgammaRet = cpoisson(a - 1d, n, n - a + 1d);
            }
            else
            {
                compgammaRet = poisson1(-a, n, 0d);
            }

            return compgammaRet;
        }

        private static double invgamma(double a, double prob)
        {
            double invgammaRet = default;
            // //Inverse of gamma(x,a)
            if (a >= 1d)
            {
                invgammaRet = invcomppoisson(a - 1d, prob);
            }
            else
            {
                invgammaRet = invincgamma(a, prob, false);
            }

            return invgammaRet;
        }

        private static double invcompgamma(double a, double prob)
        {
            double invcompgammaRet = default;
            // //Inverse of compgamma(x,a)
            if (a >= 1d)
            {
                invcompgammaRet = invpoisson(a - 1d, prob);
            }
            else
            {
                invcompgammaRet = invincgamma(a, prob, true);
            }

            return invcompgammaRet;
        }


        private static double logfbit1dif(double x)
        {
            double logfbit1difRet = default;
            // // Calculation of logfbit1(x)-logfbit1(1+x). y2 must be < 1.
            logfbit1difRet = (logfbitdif(x) - 1d / (4d * (x + 1d) * (x + 2d))) / (x + 1.5d);
            return logfbit1difRet;
        }

        private static double logfbit1(double x)
        {
            double logfbit1Ret = default;
            // // Derivative of error part of Stirling's formula where log(x!) = log(sqrt(twopi))+(x+0.5)*log(x)-(x+1)+logfbit(x).
            double x1, x2;
            double x3;
            if (x >= 10000000000d)
            {
                logfbit1Ret = -lfbc1 * Pow(x + 1d, -2);
            }
            else if (x >= 6d)
            {
                x1 = x + 1d;
                x2 = 1d / (x1 * x1);
                x3 = 11d * lfbc6 - x2 * (13d * lfbc7 - x2 * (15d * lfbc8 - x2 * 17d * lfbc9));
                x3 = 5d * lfbc3 - x2 * (7d * lfbc4 - x2 * (9d * lfbc5 - x2 * x3));
                x3 = x2 * (3d * lfbc2 - x2 * x3);
                logfbit1Ret = -lfbc1 * (1d - x3) * x2;
            }
            else if (x > -1d)
            {
                x1 = x;
                x2 = 0d;
                while (x1 < 6d)
                {
                    x2 = x2 + logfbit1dif(x1);
                    x1 = x1 + 1d;
                }
                logfbit1Ret = x2 + logfbit1(x1);
            }
            else
            {
                logfbit1Ret = -1E+308d;
            }

            return logfbit1Ret;
        }

        private static double logfbit3dif(double x)
        {
            double logfbit3difRet = default;
            // // Calculation of logfbit3(x)-logfbit3(1+x). y2 must be < 1.
            logfbit3difRet = -(2d * x + 3d) * Pow((x + 1d) * (x + 2d), -3);
            return logfbit3difRet;
        }

        private static double logfbit3(double x)
        {
            double logfbit3Ret = default;
            // // Third derivative of error part of Stirling's formula where log(x!) = log(sqrt(twopi))+(x+0.5)*log(x)-(x+1)+logfbit(x).
            double x1, x2;
            double x3;
            if (x >= 10000000000d)
            {
                logfbit3Ret = -0.5d * Pow(x + 1d, -4);
            }
            else if (x >= 6d)
            {
                x1 = x + 1d;
                x2 = 1d / (x1 * x1);
                x3 = x2 * (4080d * lfbc8 - x2 * 5814d * lfbc9);
                x3 = x2 * (1716d * lfbc6 - x2 * (2730d * lfbc7 - x3));
                x3 = x2 * (504d * lfbc4 - x2 * (990d * lfbc5 - x3));
                x3 = x2 * (60d * lfbc2 - x2 * (210d * lfbc3 - x3));
                logfbit3Ret = -lfbc1 * (6d - x3) * x2 * x2;
            }
            else if (x > -1d)
            {
                x1 = x;
                x2 = 0d;
                while (x1 < 6d)
                {
                    x2 = x2 + logfbit3dif(x1);
                    x1 = x1 + 1d;
                }
                logfbit3Ret = x2 + logfbit3(x1);
            }
            else
            {
                logfbit3Ret = -1E+308d;
            }

            return logfbit3Ret;
        }

        private static double logfbit5dif(double x)
        {
            double logfbit5difRet = default;
            // // Calculation of logfbit5(x)-logfbit5(1+x). y2 must be < 1.
            logfbit5difRet = -6d * (2d * x + 3d) * ((5d * x + 15d) * x + 12d) * Pow((x + 1d) * (x + 2d), -5);
            return logfbit5difRet;
        }

        private static double logfbit5(double x)
        {
            double logfbit5Ret = default;
            // // Fifth derivative of error part of Stirling's formula where log(x!) = log(sqrt(twopi))+(x+0.5)*log(x)-(x+1)+logfbit(x).
            double x1, x2;
            double x3;
            if (x >= 10000000000d)
            {
                logfbit5Ret = -10d * Pow(x + 1d, -6);
            }
            else if (x >= 6d)
            {
                x1 = x + 1d;
                x2 = 1d / (x1 * x1);
                x3 = x2 * (1395360d * lfbc8 - x2 * 2441880d * lfbc9);
                x3 = x2 * (360360d * lfbc6 - x2 * (742560d * lfbc7 - x3));
                x3 = x2 * (55440d * lfbc4 - x2 * (154440d * lfbc5 - x3));
                x3 = x2 * (2520d * lfbc2 - x2 * (15120d * lfbc3 - x3));
                logfbit5Ret = -lfbc1 * (120d - x3) * x2 * x2 * x2;
            }
            else if (x > -1d)
            {
                x1 = x;
                x2 = 0d;
                while (x1 < 6d)
                {
                    x2 = x2 + logfbit5dif(x1);
                    x1 = x1 + 1d;
                }
                logfbit5Ret = x2 + logfbit5(x1);
            }
            else
            {
                logfbit5Ret = -1E+308d;
            }

            return logfbit5Ret;
        }

        private static double logfbit7dif(double x)
        {
            double logfbit7difRet = default;
            // // Calculation of logfbit7(x)-logfbit7(1+x). y2 must be < 1.
            logfbit7difRet = -120d * (2d * x + 3d) * ((((14d * x + 84d) * x + 196d) * x + 210d) * x + 87d) * Pow((x + 1d) * (x + 2d), -7);
            return logfbit7difRet;
        }

        private static double logfbit7(double x)
        {
            double logfbit7Ret = default;
            // // Seventh derivative of error part of Stirling's formula where log(x!) = log(sqrt(twopi))+(x+0.5)*log(x)-(x+1)+logfbit(x).
            double x1, x2;
            double x3;
            if (x >= 10000000000d)
            {
                logfbit7Ret = 420d * Pow(x + 1d, -8);
            }
            else if (x >= 6d)
            {
                x1 = x + 1d;
                x2 = 1d / (x1 * x1);
                x3 = x2 * (586051200d * lfbc8 - x2 * 1235591280d * lfbc9);
                x3 = x2 * (98017920d * lfbc6 - x2 * (253955520d * lfbc7 - x3));
                x3 = x2 * (8648640d * lfbc4 - x2 * (32432400d * lfbc5 - x3));
                x3 = x2 * (181440d * lfbc2 - x2 * (1663200d * lfbc3 - x3));
                logfbit7Ret = -lfbc1 * (5040d - x3) * x2 * x2 * x2 * x2;
            }
            else if (x > -1d)
            {
                x1 = x;
                x2 = 0d;
                while (x1 < 6d)
                {
                    x2 = x2 + logfbit7dif(x1);
                    x1 = x1 + 1d;
                }
                logfbit7Ret = x2 + logfbit7(x1);
            }
            else
            {
                logfbit7Ret = -1E+308d;
            }

            return logfbit7Ret;
        }

        private static double lfbaccdif(double a, double b)
        {
            double lfbaccdifRet = default;
            double a2, ab2;
            if (a > 0.03d * (a + b))
            {
                lfbaccdifRet = logfbit(a + b) - logfbit(b);
            }
            else
            {
                a2 = a * a;
                ab2 = a / 2d + b;
                lfbaccdifRet = a * (logfbit1(ab2) + a2 / 24d * (logfbit3(ab2) + a2 / 80d * (logfbit5(ab2) + a2 / 168d * logfbit7(ab2))));
            }

            return lfbaccdifRet;
        }

        private static double compbfunc(double x, double a, double b)
        {
            double compbfuncRet = default;
            // // Calculates a*(b-1)*x(1/(a+1) - (b-2)*x/2*(1/(a+2) - (b-3)*x/3*(1/(a+3) - ...)))
            // // Mainly for calculating the complement of beta(x,a,b) for small a and b*x < 1.
            // // a should be close to 0, x >= 0 & x <=1 & b*x < 1
            double d, term, sum;
            term = x;
            d = 2d;
            sum = term / (a + 1d);
            while (Abs(term) > Abs(sum * sumAcc))
            {
                term = -term * (b - d) * x / d;
                sum = sum + term / (a + d);
                d = d + 1d;
            }
            compbfuncRet = a * (b - 1d) * sum;
            return compbfuncRet;
        }

        private static double incbeta(double x, double a, double b, bool comp)
        {
            double incbetaRet = default;
            // // Calculates beta for small a (complementary beta if comp).
            double r;
            if (x > 0.5d)
            {
                incbetaRet = incbeta(1d - x, b, a, !comp);
            }
            else if (comp)
            {
                r = (a + b + 0.5d) * log1(a / (1d + b)) + a * (a - 0.5d) / (1d + b) + lfbaccdif(a, b);
                r = r + a * Log((1d + b) * x) - lngammaexpansion(a);
                r = -expm1(r);
                r = r + compbfunc(x, a, b) * (1d - r);
                r = r + a / (a + b) * (1d - r);
                incbetaRet = r;
            }
            else
            {
                r = (a + b + 0.5d) * log1(a / (1d + b)) + a * (a - 0.5d) / (1d + b) + (logfbit(a + b) - logfbit(b));
                r = r + a * Log((1d + b) * x) - lngammaexpansion(a);
                r = Exp(r) * (1d - compbfunc(x, a, b)) * (b / (a + b));
                incbetaRet = r;
            }

            return incbetaRet;
        }

        private static double beta(double x, double a, double b)
        {
            double betaRet = default;
            if (x <= 0d)
            {
                betaRet = 0d;
            }
            else if (x >= 1d)
            {
                betaRet = 1d;
            }
            else if (a < 1d & b < 1d)
            {
                betaRet = incbeta(x, a, b, false);
            }
            else if (a < 1d & (1d + b) * x <= 1d)
            {
                betaRet = incbeta(x, a, b, false);
            }
            else if (b < 1d & (1d + a) * (1d - x) <= 1d)
            {
                betaRet = incbeta(1d - x, b, a, true);
            }
            else if (a < 1d)
            {
                betaRet = compbinomial(-a, b, x, 1d - x, 0d);
            }
            else if (b < 1d)
            {
                betaRet = binomial(-b, a, 1d - x, x, 0d);
            }
            else
            {
                betaRet = compbinomial(a - 1d, b, x, 1d - x, (a + b - 1d) * x - a + 1d);
            }

            return betaRet;
        }

        private static double compbeta(double x, double a, double b)
        {
            double compbetaRet = default;
            if (x <= 0d)
            {
                compbetaRet = 1d;
            }
            else if (x >= 1d)
            {
                compbetaRet = 0d;
            }
            else if (a < 1d & b < 1d)
            {
                compbetaRet = incbeta(x, a, b, true);
            }
            else if (a < 1d & (1d + b) * x <= 1d)
            {
                compbetaRet = incbeta(x, a, b, true);
            }
            else if (b < 1d & (1d + a) * (1d - x) <= 1d)
            {
                compbetaRet = incbeta(1d - x, b, a, false);
            }
            else if (a < 1d)
            {
                compbetaRet = binomial(-a, b, x, 1d - x, 0d);
            }
            else if (b < 1d)
            {
                compbetaRet = compbinomial(-b, a, 1d - x, x, 0d);
            }
            else
            {
                compbetaRet = binomial(a - 1d, b, x, 1d - x, (a + b - 1d) * x - a + 1d);
            }

            return compbetaRet;
        }

        private static double invincbeta(double a, double b, double prob, bool comp)
        {
            double invincbetaRet = default;
            // // Calculates inverse of beta for small a (inverse of complementary beta if comp).
            double pr, deriv, rb = default, r, x, dif;
            if (!comp & prob > b / (a + b))
            {
                invincbetaRet = invincbeta(a, b, 1d - prob, !comp);
                return invincbetaRet;
            }
            else if (comp & prob > a / (a + b) & prob > 0.1d)
            {
                invincbetaRet = invincbeta(a, b, 1d - prob, !comp);
                return invincbetaRet;
            }
            else if (comp)
            {
                r = (a + b + 0.5d) * log1(a / (1d + b)) + a * (a - 0.5d) / (1d + b) + lfbaccdif(a, b) - lngammaexpansion(a);
                r = -expm1(r);
                r = r + a / (a + b) * (1d - r);
                if (b < 1d)
                {
                    rb = (a + b + 0.5d) * log1(b / (1d + a)) + b * (b - 0.5d) / (1d + a) + (logfbit(a + b) - logfbit(a)) - lngammaexpansion(b);
                    rb = Exp(rb) * (a / (a + b));
                    oneMinusP = Log(prob / rb) / b;
                    if (oneMinusP < 0d)
                    {
                        oneMinusP = Exp(oneMinusP) / (1d + a);
                    }
                    else
                    {
                        oneMinusP = 0.5d;
                    }
                    if (oneMinusP == 0d)
                    {
                        invincbetaRet = 1d;
                        return invincbetaRet;
                    }
                    else if (oneMinusP > 0.5d)
                    {
                        oneMinusP = 0.5d;
                    }
                    x = 1d - oneMinusP;
                    pr = rb * (1d - compbfunc(oneMinusP, b, a)) * Exp(b * Log((1d + a) * oneMinusP));
                    deriv = binomialTerm(a, b, x, oneMinusP, (a + b) * x - a) * a * b; // Should divide by ((a + b) * x * oneMinusP) here
                    dif = (a + b) * x * oneMinusP * (pr / deriv) * log0((pr - prob) / prob); // ...but multiplying here instead
                    oneMinusP = oneMinusP - dif;
                    x = 1d - oneMinusP;
                    if (oneMinusP <= 0d)
                    {
                        oneMinusP = 0d;
                        invincbetaRet = 1d;
                        return invincbetaRet;
                    }
                    else if (x < 0.25d)
                    {
                        x = Exp(log0((r - prob) / (1d - r)) / a) / (b + 1d);
                        oneMinusP = 1d - x;
                        if (x == 0d)
                        {
                            invincbetaRet = 0d;
                            return invincbetaRet;
                        }
                        pr = compbfunc(x, a, b) * (1d - prob);
                        deriv = binomialTerm(a, b, x, oneMinusP, (a + b) * x - a) * a * b; // value of derivative is actually ((a + b) * x * oneMinusP) but it can overflow when x is denormal...
                        dif = (a + b) * x * oneMinusP * ((prob + pr) / deriv) * log0(pr / prob); // ...so multiply by ((a + b) * x * oneMinusP) in slightly different order
                        x = x + dif;
                        if (x <= 0d)
                        {
                            oneMinusP = 1d;
                            invincbetaRet = 0d;
                            return invincbetaRet;
                        }
                        oneMinusP = 1d - x;
                    }
                }
                else
                {
                    pr = Exp(log0((r - prob) / (1d - r)) / a) / (b + 1d);
                    x = Log(b * prob / (a * (1d - r) * b * Exp(a * Log(1d + b)))) / b;
                    if (Abs(x) < 0.5d)
                    {
                        x = -expm1(x);
                        oneMinusP = 1d - x;
                    }
                    else
                    {
                        oneMinusP = Exp(x);
                        x = 1d - oneMinusP;
                        if (oneMinusP == 0d)
                        {
                            invincbetaRet = x;
                            return invincbetaRet;
                        }
                    }
                    if (pr > x & pr < 1d)
                    {
                        x = pr;
                        oneMinusP = 1d - x;
                    }
                    // If (x <= 0#) Then
                    // x = 1.00000023069254E-317
                    // End If
                }
                dif = Min(x, oneMinusP);
                pr = -1d;
                while (Abs(pr - prob) > prob * 0.000000000001d & Abs(dif) > 0.0000000001d * Max(1E-308d, Min(x, oneMinusP)))
                {
                    deriv = binomialTerm(a, b, x, oneMinusP, (a + b) * x - a) * a * b; // value of derivative is actually ((a + b) * x * oneMinusP) but it can overflow when x is denormal...
                    if (b < 1d & x > 0.5d)
                    {
                        pr = rb * (1d - compbfunc(oneMinusP, b, a)) * Exp(b * Log((1d + a) * oneMinusP));
                    }
                    else if ((1d + b) * x > 1d)
                    {
                        pr = binomial(-a, b, x, oneMinusP, 0d);
                    }
                    else
                    {
                        pr = r + compbfunc(x, a, b) * (1d - r);
                        pr = pr - expm1(a * Log((1d + b) * x)) * (1d - pr);
                    }
                    dif = (a + b) * x * oneMinusP * (pr / deriv) * log0((pr - prob) / prob); // ...so multiply by ((a + b) * x * oneMinusP) in slightly different order
                    if (x > 0.5d)
                    {
                        oneMinusP = oneMinusP - dif;
                        x = 1d - oneMinusP;
                        if (oneMinusP <= 0d)
                        {
                            oneMinusP = 0d;
                            invincbetaRet = 1d;
                            return invincbetaRet;
                        }
                    }
                    else
                    {
                        x = x + dif;
                        oneMinusP = 1d - x;
                        if (x <= 0d)
                        {
                            oneMinusP = 1d;
                            invincbetaRet = 0d;
                            return invincbetaRet;
                        }
                    }
                }
            }
            else
            {
                r = (a + b + 0.5d) * log1(a / (1d + b)) + a * (a - 0.5d) / (1d + b) + (logfbit(a + b) - logfbit(b)) - lngammaexpansion(a);
                r = Exp(r) * (b / (a + b));
                if (2d * prob > r)
                {
                    x = log0((prob - r) / r);
                }
                else
                {
                    x = Log(prob / r);
                }
                x = Exp(x / a) / (1d + b);
                if (x == 0d)
                {
                    oneMinusP = 1d;
                    invincbetaRet = x;
                    return invincbetaRet;
                }
                else if (x >= 0.5d)
                {
                    x = 0.5d;
                }
                oneMinusP = 1d - x;
                pr = r * (1d - compbfunc(x, a, b)) * Exp(a * Log((1d + b) * x));
                deriv = binomialTerm(a, b, x, oneMinusP, (a + b) * x - a) * a * b; // Should divide by ((a + b) * x * oneMinusP) here
                dif = (a + b) * x * oneMinusP * (pr / deriv) * log0((pr - prob) / prob); // ...but multiplying here instead
                x = x - dif;
                oneMinusP = oneMinusP + dif;
                while (Abs(pr - prob) > prob * 0.000000000001d & Abs(dif) > 0.0000000001d * Max(1E-308d, Min(x, oneMinusP)))
                {
                    deriv = binomialTerm(a, b, x, oneMinusP, (a + b) * x - a) * a * b; // value of derivative is actually ((a + b) * x * oneMinusP) but it can overflow when x is denormal...
                    if ((1d + b) * x > 1d)
                    {
                        pr = compbinomial(-a, b, x, oneMinusP, 0d);
                    }
                    else if (x > 0.5d)
                    {
                        pr = incbeta(oneMinusP, b, a, !comp);
                    }
                    else
                    {
                        pr = r * (1d - compbfunc(x, a, b)) * Exp(a * Log((1d + b) * x));
                    }
                    dif = (a + b) * x * oneMinusP * (pr / deriv) * log0((pr - prob) / prob); // ...so multiply by ((a + b) * x * oneMinusP) in slightly different order
                    if (x < 0.5d)
                    {
                        x = x - dif;
                        oneMinusP = 1d - x;
                    }
                    else
                    {
                        oneMinusP = oneMinusP + dif;
                        x = 1d - oneMinusP;
                    }
                }
            }
            invincbetaRet = x;
            return invincbetaRet;
        }

        private static double invbeta(double a, double b, double prob)
        {
            double invbetaRet = default;
            double swap;
            if (a < b & b < 1d)
            {
                invbetaRet = invincbeta(a, b, prob, false);
            }
            else if (b < a & a < 1d)
            {
                swap = invincbeta(b, a, prob, true);
                invbetaRet = oneMinusP;
                oneMinusP = swap;
            }
            else if (a < 1d)
            {
                invbetaRet = invincbeta(a, b, prob, false);
            }
            else if (b < 1d)
            {
                swap = invincbeta(b, a, prob, true);
                invbetaRet = oneMinusP;
                oneMinusP = swap;
            }
            else
            {
                invbetaRet = invcompbinom(a - 1d, b, prob);
            }

            return invbetaRet;
        }

        private static double invcompbeta(double a, double b, double prob)
        {
            double invcompbetaRet = default;
            double swap;
            if (a < b & b < 1d)
            {
                invcompbetaRet = invincbeta(a, b, prob, true);
            }
            else if (b < a & a < 1d)
            {
                swap = invincbeta(b, a, prob, false);
                invcompbetaRet = oneMinusP;
                oneMinusP = swap;
            }
            else if (a < 1d)
            {
                invcompbetaRet = invincbeta(a, b, prob, true);
            }
            else if (b < 1d)
            {
                swap = invincbeta(b, a, prob, false);
                invcompbetaRet = oneMinusP;
                oneMinusP = swap;
            }
            else
            {
                invcompbetaRet = invbinom(a - 1d, b, prob);
            }

            return invcompbetaRet;
        }

        private static double critpoiss(double mean, double cprob)
        {
            double critpoissRet = default;
            // //i such that Pr(poisson(mean,i)) >= cprob and  Pr(poisson(mean,i-1)) < cprob
            if (cprob > 0.5d)
            {
                critpoissRet = critcomppoiss(mean, 1d - cprob);
                return critpoissRet;
            }
            double tpr, pr, dfm;
            double i;
            dfm = invcnormal(cprob) * Sqrt(mean);
            i = Round(mean + dfm, 0);
            double temp, temp2;
            while (true)
            {
                i = Conversion.Fix(i);
                if (i < 0d)
                {
                    i = 0d;
                }
                if (i >= max_crit)
                {
                    critpoissRet = i;
                    return critpoissRet;
                }
                dfm = mean - i;
                pr = cpoisson(i, mean, dfm);
                tpr = 0d;
                if (pr >= cprob)
                {
                    if (i == 0d)
                    {
                        critpoissRet = i;
                        return critpoissRet;
                    }
                    tpr = poissonTerm(i, mean, dfm);
                    pr = pr - tpr;
                    if (pr < cprob)
                    {
                        critpoissRet = i;
                        return critpoissRet;
                    }

                    i = i - 1d;
                    temp = (pr - cprob) / tpr;
                    if (temp > 10d)
                    {
                        temp = Round(temp, 0);
                        i = i - temp;
                        temp2 = poissonTerm(i, mean, mean - i);
                        i = i - temp * (tpr - temp2) / (2d * temp2);
                    }
                    else
                    {
                        tpr = tpr * (i + 1d) / mean;
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            critpoissRet = i;
                            return critpoissRet;
                        }
                        i = i - 1d;
                        if (i == 0d)
                        {
                            critpoissRet = i;
                            return critpoissRet;
                        }
                        temp2 = (pr - cprob) / tpr;
                        if (temp2 < temp - 0.9d)
                        {
                            while (pr >= cprob)
                            {
                                tpr = tpr * (i + 1d) / mean;
                                pr = pr - tpr;
                                i = i - 1d;
                            }
                            critpoissRet = i + 1d;
                            return critpoissRet;
                        }
                        else
                        {
                            temp = Round(Log(cprob / pr) / Log((i + 1d) / mean), 0);
                            i = i - temp;
                            if (i < 0d)
                            {
                                i = 0d;
                            }
                            temp2 = poissonTerm(i, mean, mean - i);
                            if (temp2 > nearly_zero)
                            {
                                temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1d) / mean);
                                i = i - temp;
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        dfm = dfm - 1d;
                        tpr = poissonTerm(i, mean, dfm);
                        pr = pr + tpr;
                    }
                    while (pr < cprob)
                    {
                        i = i + 1d;
                        tpr = tpr * mean / i;
                        pr = pr + tpr;
                    }
                    critpoissRet = i;
                    return critpoissRet;
                }
            }
        }

        private static double critcomppoiss(double mean, double cprob)
        {
            double critcomppoissRet = default;
            // //i such that 1-Pr(poisson(mean,i)) < cprob and  1-Pr(poisson(mean,i-1)) >= cprob
            if (cprob > 0.5d)
            {
                critcomppoissRet = critpoiss(mean, 1d - cprob);
                return critcomppoissRet;
            }
            double tpr, pr, dfm;
            double i;
            dfm = invcnormal(cprob) * Sqrt(mean);
            i = Round(mean - dfm, 0);
            double temp, temp2;
            while (true)
            {
                i = Conversion.Fix(i);
                if (i >= max_crit)
                {
                    critcomppoissRet = i;
                    return critcomppoissRet;
                }
                dfm = mean - i;
                pr = comppoisson(i, mean, dfm);
                tpr = 0d;
                if (pr > cprob)
                {
                    i = i + 1d;
                    dfm = dfm - 1d;
                    tpr = poissonTerm(i, mean, dfm);
                    if (pr < 1.00001d * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * mean / i;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            critcomppoissRet = i;
                            return critcomppoissRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            temp2 = poissonTerm(i, mean, mean - i);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else if (pr / tpr > 0.00001d)
                        {
                            i = i + 1d;
                            tpr = tpr * mean / i;
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                critcomppoissRet = i;
                                return critcomppoissRet;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * mean / i;
                                    pr = pr - tpr;
                                }
                                critcomppoissRet = i;
                                return critcomppoissRet;
                            }
                            else
                            {
                                temp = Log(cprob / pr) / Log(mean / i);
                                temp = Round((Log(cprob / pr) - temp * Log(i / (temp + i))) / Log(mean / i), 0);
                                i = i + temp;
                                temp2 = poissonTerm(i, mean, mean - i);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log(mean / i);
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        tpr = poissonTerm(i, mean, dfm);
                        pr = pr + tpr;
                        i = i - 1d;
                        dfm = dfm + 1d;
                    }
                    while (pr <= cprob)
                    {
                        tpr = tpr * (i + 1d) / mean;
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    critcomppoissRet = i + 1d;
                    return critcomppoissRet;
                }
            }
        }

        private static double critbinomial(double n, double eprob, double cprob)
        {
            double critbinomialRet = default;
            // //i such that Pr(binomial(n,eprob,i)) >= cprob and  Pr(binomial(n,eprob,i-1)) < cprob
            if (cprob > 0.5d)
            {
                critbinomialRet = critcompbinomial(n, eprob, 1d - cprob);
                return critbinomialRet;
            }
            double tpr, pr, dfm;
            double i;
            dfm = invcnormal(cprob) * Sqrt(n * eprob * (1d - eprob));
            i = n * eprob + dfm;
            double temp, temp2;
            while (true)
            {
                i = Conversion.Fix(i);
                if (i < 0d)
                {
                    i = 0d;
                }
                else if (i > n)
                {
                    i = n;
                }
                if (i >= max_crit)
                {
                    critbinomialRet = i;
                    return critbinomialRet;
                }
                dfm = n * eprob - i;
                pr = binomial(i, n - i, eprob, 1d - eprob, dfm);
                tpr = 0d;
                if (pr >= cprob)
                {
                    if (i == 0d)
                    {
                        critbinomialRet = i;
                        return critbinomialRet;
                    }
                    tpr = binomialTerm(i, n - i, eprob, 1d - eprob, dfm);
                    if (pr < 1.00001d * tpr)
                    {
                        tpr = tpr * ((i + 1d) * (1d - eprob)) / ((n - i) * eprob);
                        i = i - 1d;
                        while (tpr >= cprob)
                        {
                            tpr = tpr * ((i + 1d) * (1d - eprob)) / ((n - i) * eprob);
                            i = i - 1d;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            critbinomialRet = i;
                            return critbinomialRet;
                        }
                        i = i - 1d;
                        if (i == 0d)
                        {
                            critbinomialRet = i;
                            return critbinomialRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i - temp;
                            temp2 = binomialTerm(i, n - i, eprob, 1d - eprob, n * eprob - i);
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            tpr = tpr * ((i + 1d) * (1d - eprob)) / ((n - i) * eprob);
                            pr = pr - tpr;
                            if (pr < cprob)
                            {
                                critbinomialRet = i;
                                return critbinomialRet;
                            }
                            i = i - 1d;
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr >= cprob)
                                {
                                    tpr = tpr * ((i + 1d) * (1d - eprob)) / ((n - i) * eprob);
                                    pr = pr - tpr;
                                    i = i - 1d;
                                }
                                critbinomialRet = i + 1d;
                                return critbinomialRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + 1d) * (1d - eprob) / ((n - i) * eprob)), 0);
                                i = i - temp;
                                if (i < 0d)
                                {
                                    i = 0d;
                                }
                                temp2 = binomialTerm(i, n - i, eprob, 1d - eprob, n * eprob - i);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1d) * (1d - eprob) / ((n - i) * eprob));
                                    i = i - temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        dfm = dfm - 1d;
                        tpr = binomialTerm(i, n - i, eprob, 1d - eprob, dfm);
                        pr = pr + tpr;
                    }
                    while (pr < cprob)
                    {
                        i = i + 1d;
                        tpr = tpr * ((n - i + 1d) * eprob) / (i * (1d - eprob));
                        pr = pr + tpr;
                    }
                    critbinomialRet = i;
                    return critbinomialRet;
                }
            }
        }

        private static double critcompbinomial(double n, double eprob, double cprob)
        {
            double critcompbinomialRet = default;
            // //i such that 1-Pr(binomial(n,eprob,i)) < cprob and  1-Pr(binomial(n,eprob,i-1)) >= cprob
            if (cprob > 0.5d)
            {
                critcompbinomialRet = critbinomial(n, eprob, 1d - cprob);
                return critcompbinomialRet;
            }
            double tpr, pr, dfm;
            double i;
            dfm = invcnormal(cprob) * Sqrt(n * eprob * (1d - eprob));
            i = n * eprob - dfm;
            double temp, temp2;
            while (true)
            {
                i = Conversion.Fix(i);
                if (i < 0d)
                {
                    i = 0d;
                }
                else if (i > n)
                {
                    i = n;
                }
                if (i >= max_crit)
                {
                    critcompbinomialRet = i;
                    return critcompbinomialRet;
                }
                dfm = n * eprob - i;
                pr = compbinomial(i, n - i, eprob, 1d - eprob, dfm);
                tpr = 0d;
                if (pr > cprob)
                {
                    i = i + 1d;
                    dfm = dfm - 1d;
                    tpr = binomialTerm(i, n - i, eprob, 1d - eprob, dfm);
                    if (pr < 1.00001d * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((n - i + 1d) * eprob) / (i * (1d - eprob));
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            critcompbinomialRet = i;
                            return critcompbinomialRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            temp2 = binomialTerm(i, n - i, eprob, 1d - eprob, n * eprob - i);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            i = i + 1d;
                            tpr = tpr * ((n - i + 1d) * eprob) / (i * (1d - eprob));
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                critcompbinomialRet = i;
                                return critcompbinomialRet;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * ((n - i + 1d) * eprob) / (i * (1d - eprob));
                                    pr = pr - tpr;
                                }
                                critcompbinomialRet = i;
                                return critcompbinomialRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((n - i + 1d) * eprob / (i * (1d - eprob))), 0);
                                i = i + temp;
                                if (i > n)
                                {
                                    i = n;
                                }
                                temp2 = binomialTerm(i, n - i, eprob, 1d - eprob, n * eprob - i);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((n - i + 1d) * eprob / (i * (1d - eprob)));
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        tpr = binomialTerm(i, n - i, eprob, 1d - eprob, dfm);
                        pr = pr + tpr;
                        i = i - 1d;
                        dfm = dfm + 1d;
                    }
                    while (pr <= cprob)
                    {
                        tpr = tpr * ((i + 1d) * (1d - eprob)) / ((n - i) * eprob);
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    critcompbinomialRet = i + 1d;
                    return critcompbinomialRet;
                }
            }
        }

        private static object crithyperg(double j, double K, double m, double cprob)
        {
            // //i such that Pr(hypergeometric(i,j,k,m)) >= cprob and  Pr(hypergeometric(i-1,j,k,m)) < cprob
            if (cprob > 0.5d)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                return critcomphyperg(j, K, m, 1.0d - cprob);
            }
            double tpr, pr;
            double i;
            i = j * K / m + invcnormal(cprob) * Sqrt(j * K * (m - j) * (m - K) / (m * m * (m - 1d)));
            double mx, mn;
            mx = Max(j, K);
            mn = Min(0d, j + K - m);
            double temp, temp2;
            while (true)
            {
                if (i < mn)
                {
                    i = mn;
                }
                else if (i > mx)
                {
                    i = mx;
                }
                i = Round(i, 0);
                if (i >= max_crit)
                {
                    // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i;
                }
                pr = hypergeometric(i, j - i, K - i, m - K - j + i, false);
                tpr = 0d;
                if (pr >= cprob)
                {
                    if (i == mn)
                    {
                        // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                        return mn;
                    }
                    tpr = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        tpr = tpr * ((i + 1d) * (m - j - K + i + 1d)) / ((K - i) * (j - i));
                        i = i - 1d;
                        while (tpr > cprob)
                        {
                            tpr = tpr * ((i + 1d) * (m - j - K + i + 1d)) / ((K - i) * (j - i));
                            i = i - 1d;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                            return i;
                        }
                        i = i - 1d;
                        if (i == mn)
                        {
                            // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                            return mn;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i - temp;
                            temp2 = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            tpr = tpr * ((i + 1d) * (m - j - K + i + 1d)) / ((K - i) * (j - i));
                            pr = pr - tpr;
                            if (pr < cprob)
                            {
                                // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i;
                            }
                            i = i - 1d;
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr >= cprob)
                                {
                                    tpr = tpr * ((i + 1d) * (m - j - K + i + 1d)) / ((K - i) * (j - i));
                                    pr = pr - tpr;
                                    i = i - 1d;
                                }
                                // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i + 1.0d;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + 1.0d) * (m - j - K + i + 1.0d) / ((K - i) * (j - i))), 0);
                                i = i - temp;
                                temp2 = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1.0d) * (m - j - K + i + 1.0d) / ((K - i) * (j - i)));
                                    i = i - temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        tpr = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                        pr = pr + tpr;
                    }
                    while (pr < cprob)
                    {
                        i = i + 1d;
                        tpr = tpr * ((K - i + 1d) * (j - i + 1d)) / (i * (m - j - K + i));
                        pr = pr + tpr;
                    }
                    // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i;
                }
            }

            return null;

        }

        private static object critcomphyperg(double j, double K, double m, double cprob)
        {
            // //i such that 1-Pr(hypergeometric(i,j,k,m)) < cprob and  1-Pr(hypergeometric(i-1,j,k,m)) >= cprob
            if (cprob > 0.5d)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                return crithyperg(j, K, m, 1.0d - cprob);
                return default;
            }
            double tpr, pr;
            double i;
            i = j * K / m - invcnormal(cprob) * Sqrt(j * K * (m - j) * (m - K) / (m * m * (m - 1d)));
            double mx, mn;
            mx = Max(j, K);
            mn = Min(0d, j + K - m);
            double temp, temp2;
            while (true)
            {
                if (i < mn)
                {
                    i = mn;
                }
                else if (i > mx)
                {
                    i = mx;
                }
                i = Round(i, 0);
                if (i >= max_crit)
                {
                    // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i;
                    return default;
                }
                pr = hypergeometric(i, j - i, K - i, m - K - j + i, true);
                tpr = 0d;
                if (pr > cprob)
                {
                    i = i + 1d;
                    tpr = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((K - i + 1d) * (j - i + 1d)) / (i * (m - j - K + i));
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                            return i;
                            return default;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            temp2 = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            i = i + 1d;
                            tpr = tpr * ((K - i + 1d) * (j - i + 1d)) / (i * (m - j - K + i));
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i;
                                return default;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * ((K - i + 1d) * (j - i + 1d)) / (i * (m - j - K + i));
                                    pr = pr - tpr;
                                }
                                // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i;
                                return default;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((K - i + 1d) * (j - i + 1d) / (i * (m - j - K + i))), 0);
                                i = i + temp;
                                temp2 = hypergeometricTerm(i, j - i, K, m - K);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((K - i + 1d) * (j - i + 1d) / (i * (m - j - K + i)));
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        tpr = hypergeometricTerm(i, j - i, K - i, m - K - j + i);
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    while (pr <= cprob)
                    {
                        tpr = tpr * ((i + 1d) * (m - j - K + i + 1d)) / ((K - i) * (j - i));
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i + 1.0d;
                    return default;
                }
            }

            return null;

        }


        private static double critnegbinom(double n, double eprob, double fprob, double cprob)
        {
            double critnegbinomRet = default;
            // //i such that Pr(negbinomial(n,eprob,i)) >= cprob and  Pr(negbinomial(n,eprob,i-1)) < cprob
            if (cprob > 0.5d)
            {
                critnegbinomRet = critcompnegbinom(n, eprob, fprob, 1d - cprob);
                return critnegbinomRet;
            }
            double tpr, pr, dfm;
            double i;
            i = invgamma(n * fprob, cprob) / eprob;
            double temp, temp2;
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                i = Conversion.Fix(i);
                if (i >= max_crit)
                {
                    critnegbinomRet = i;
                    return critnegbinomRet;
                }
                if (eprob <= fprob)
                {
                    pr = beta(eprob, n, i + 1d);
                }
                else
                {
                    pr = compbeta(fprob, i + 1d, n);
                }
                tpr = 0d;
                if (pr >= cprob)
                {
                    if (i == 0d)
                    {
                        critnegbinomRet = i;
                        return critnegbinomRet;
                    }
                    if (eprob <= fprob)
                    {
                        dfm = n - (n + i) * eprob;
                    }
                    else
                    {
                        dfm = (n + i) * fprob - i;
                    }
                    tpr = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        tpr = tpr * (i + 1d) / ((n + i) * fprob);
                        i = i - 1d;
                        while (tpr > cprob)
                        {
                            tpr = tpr * (i + 1d) / ((n + i) * fprob);
                            i = i - 1d;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            critnegbinomRet = i;
                            return critnegbinomRet;
                        }
                        i = i - 1d;
                        if (i == 0d)
                        {
                            critnegbinomRet = i;
                            return critnegbinomRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i - temp;
                            if (eprob <= fprob)
                            {
                                dfm = n - (n + i) * eprob;
                            }
                            else
                            {
                                dfm = (n + i) * fprob - i;
                            }
                            temp2 = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            tpr = tpr * (i + 1d) / ((n + i) * fprob);
                            pr = pr - tpr;
                            if (pr < cprob)
                            {
                                critnegbinomRet = i;
                                return critnegbinomRet;
                            }
                            i = i - 1d;
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr >= cprob)
                                {
                                    tpr = tpr * (i + 1d) / ((n + i) * fprob);
                                    pr = pr - tpr;
                                    i = i - 1d;
                                }
                                critnegbinomRet = i + 1d;
                                return critnegbinomRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + 1d) / ((n + i) * fprob)), 0);
                                i = i - temp;
                                if (eprob <= fprob)
                                {
                                    dfm = n - (n + i) * eprob;
                                }
                                else
                                {
                                    dfm = (n + i) * fprob - i;
                                }
                                temp2 = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1d) / ((n + i) * fprob));
                                    i = i - temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        if (eprob <= fprob)
                        {
                            dfm = n - (n + i) * eprob;
                        }
                        else
                        {
                            dfm = (n + i) * fprob - i;
                        }
                        tpr = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                        pr = pr + tpr;
                    }
                    while (pr < cprob)
                    {
                        i = i + 1d;
                        tpr = tpr * ((n + i - 1d) * fprob) / i;
                        pr = pr + tpr;
                    }
                    critnegbinomRet = i;
                    return critnegbinomRet;
                }
            }
        }

        private static double critcompnegbinom(double n, double eprob, double fprob, double cprob)
        {
            double critcompnegbinomRet = default;
            // //i such that 1-Pr(negbinomial(n,eprob,i)) < cprob and  1-Pr(negbinomial(n,eprob,i-1)) >= cprob
            if (cprob > 0.5d)
            {
                critcompnegbinomRet = critnegbinom(n, eprob, fprob, 1d - cprob);
                return critcompnegbinomRet;
            }
            double tpr, pr, dfm;
            double i;
            i = invcompgamma(n * fprob, cprob) / eprob;
            double temp, temp2;
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                i = Conversion.Fix(i);
                if (i >= max_crit)
                {
                    critcompnegbinomRet = i;
                    return critcompnegbinomRet;
                }
                if (eprob <= fprob)
                {
                    pr = compbeta(eprob, n, i + 1d);
                }
                else
                {
                    pr = beta(fprob, i + 1d, n);
                }
                if (pr > cprob)
                {
                    i = i + 1d;
                    if (eprob <= fprob)
                    {
                        dfm = n - (n + i) * eprob;
                    }
                    else
                    {
                        dfm = (n + i) * fprob - i;
                    }
                    tpr = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                    if (pr < 1.00001d * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((n + i - 1d) * fprob) / i;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            critcompnegbinomRet = i;
                            return critcompnegbinomRet;
                        }
                        else if (tpr < 0.000000000000001d * pr)
                        {
                            if (tpr < 1E-308d)
                            {
                                critcompnegbinomRet = i;
                            }
                            else
                            {
                                critcompnegbinomRet = i + Conversion.Fix((pr - cprob) / tpr);
                            }
                            return critcompnegbinomRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            if (eprob <= fprob)
                            {
                                dfm = n - (n + i) * eprob;
                            }
                            else
                            {
                                dfm = (n + i) * fprob - i;
                            }
                            temp2 = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            i = i + 1d;
                            tpr = tpr * ((n + i - 1d) * fprob) / i;
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                critcompnegbinomRet = i;
                                return critcompnegbinomRet;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * ((n + i - 1d) * fprob) / i;
                                    pr = pr - tpr;
                                }
                                critcompnegbinomRet = i;
                                return critcompnegbinomRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((n + i - 1d) * fprob / i), 0);
                                i = i + temp;
                                if (eprob <= fprob)
                                {
                                    dfm = n - (n + i) * eprob;
                                }
                                else
                                {
                                    dfm = (n + i) * fprob - i;
                                }
                                temp2 = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((n + i - 1d) * fprob / i);
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (eprob <= fprob)
                    {
                        dfm = n - (n + i) * eprob;
                    }
                    else
                    {
                        dfm = (n + i) * fprob - i;
                    }
                    tpr = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                    if (tpr < 0.000000000000001d * pr)
                    {
                        if (tpr < 1E-308d)
                        {
                            critcompnegbinomRet = i;
                        }
                        else
                        {
                            critcompnegbinomRet = i - Conversion.Fix((cprob - pr) / tpr);
                        }
                        return critcompnegbinomRet;
                    }
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        pr = pr + tpr;
                        i = i - 1d;
                        if (eprob <= fprob)
                        {
                            dfm = n - (n + i) * eprob;
                        }
                        else
                        {
                            dfm = (n + i) * fprob - i;
                        }
                        tpr = n / (n + i) * binomialTerm(i, n, fprob, eprob, dfm);
                    }
                    while (pr <= cprob)
                    {
                        pr = pr + tpr;
                        i = i - 1d;
                        if (i < 0d)
                        {
                            critcompnegbinomRet = 0d;
                            return critcompnegbinomRet;
                        }
                        tpr = tpr * (i + 1d) / ((n + i) * fprob);
                    }
                    critcompnegbinomRet = i + 1d;
                    return critcompnegbinomRet;
                }
            }
        }

        private static object critneghyperg(double j, double K, double m, double cprob)
        {
            // //i such that Pr(neghypergeometric(i,j,k,m)) >= cprob and  Pr(neghypergeometric(i-1,j,k,m)) < cprob
            if (cprob > 0.5d)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                return critcompneghyperg(j, K, m, 1.0d - cprob);
                return default;
            }
            double tpr, pr;
            double temp, i, temp2;
            pr = (m - K) / m;
            i = invbeta(j * pr, pr * (K - j + 1d), cprob) * (m - K);
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                else if (i > m - K)
                {
                    i = m - K;
                }
                i = Round(i, 0);
                if (i >= max_crit)
                {
                    // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i;
                    return default;
                }
                pr = hypergeometric(i, j, m - K - i, K - j, false);
                tpr = 0d;
                if (pr >= cprob)
                {
                    if (i == 0d)
                    {
                        // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                        return 0.0d;
                        return default;
                    }
                    tpr = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        tpr = tpr * ((i + 1d) * (m - j - i)) / ((j + i) * (m - i - K));
                        i = i - 1d;
                        while (tpr > cprob)
                        {
                            tpr = tpr * ((i + 1d) * (m - j - i)) / ((j + i) * (m - i - K));
                            i = i - 1d;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                            return i;
                            return default;
                        }
                        i = i - 1d;

                        if (i == 0d)
                        {
                            // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                            return 0.0d;
                            return default;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i - temp;
                            temp2 = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            tpr = tpr * ((i + 1d) * (m - j - i)) / ((j + i) * (m - i - K));
                            pr = pr - tpr;
                            if (pr < cprob)
                            {
                                // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i;
                                return default;
                            }
                            i = i - 1d;
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr >= cprob)
                                {
                                    tpr = tpr * ((i + 1d) * (m - j - i)) / ((j + i) * (m - i - K));
                                    pr = pr - tpr;
                                    i = i - 1d;
                                }
                                // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i + 1.0d;
                                return default;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + 1d) * (m - j - i) / ((j + i) * (m - i - K))), 0);
                                i = i - temp;
                                temp2 = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1d) * (m - j - i) / ((j + i) * (m - i - K)));
                                    i = i - temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        tpr = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                        pr = pr + tpr;
                    }
                    while (pr < cprob)
                    {
                        i = i + 1d;
                        tpr = tpr * ((j + i - 1d) * (m - i - K + 1d)) / (i * (m - j - i + 1d));
                        pr = pr + tpr;
                    }
                    // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i;
                    return default;
                }
            }

            return null;

        }

        private static object critcompneghyperg(double j, double K, double m, double cprob)
        {
            // //i such that 1-Pr(neghypergeometric(i,j,k,m)) < cprob and  1-Pr(neghypergeometric(i-1,j,k,m)) >= cprob
            if (cprob > 0.5d)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                return critneghyperg(j, K, m, 1.0d - cprob);
                return default;
            }
            double tpr, pr;
            double temp, i, temp2;
            pr = (m - K) / m;
            i = invcompbeta(j * pr, pr * (K - j + 1d), cprob) * (m - K);
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                else if (i > m - K)
                {
                    i = m - K;
                }
                i = Round(i, 0);
                if (i >= max_crit)
                {
                    // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i;
                    return default;
                }
                pr = hypergeometric(i, j, m - K - i, K - j, true);
                tpr = 0d;
                if (pr > cprob)
                {
                    i = i + 1d;
                    tpr = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((j + i - 1d) * (m - i - K + 1d)) / (i * (m - j - i + 1d));
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                            return i;
                            return default;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            temp2 = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            i = i + 1d;
                            tpr = tpr * ((j + i - 1d) * (m - i - K + 1d)) / (i * (m - j - i + 1d));
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i;
                                return default;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * ((j + i - 1d) * (m - i - K + 1d)) / (i * (m - j - i + 1d));
                                    pr = pr - tpr;
                                }
                                // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                                return i;
                                return default;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((j + i - 1d) * (m - i - K + 1d) / (i * (m - j - i + 1d))), 0);
                                i = i + temp;
                                temp2 = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((j + i - 1d) * (m - i - K + 1d) / (i * (m - j - i + 1d)));
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else
                {
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        tpr = hypergeometricTerm(j - 1d, i, K - j + 1d, m - K - i) * (K - j + 1d) / (m - j - i + 1d);
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    while (pr <= cprob)
                    {
                        tpr = tpr * ((i + 1d) * (m - j - i)) / ((j + i) * (m - i - K));
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    return i + 1.0d;
                    return default;
                }
            }

            return null;

        }

        public static double pdf_geometric(double failures, double success_prob)
        {
            double pdf_geometricRet = default;
            failures = Conversion.Fix(failures);
            double temp;
            if (success_prob < 0d | success_prob > 1d)
            {
                pdf_geometricRet = modConstant.gcInfinity;
            }
            else if (failures < 0d)
            {
                pdf_geometricRet = 0d;
            }
            else if (success_prob == 1d)
            {
                if (failures == 0d)
                {
                    pdf_geometricRet = 1d;
                }
                else
                {
                    pdf_geometricRet = 0d;
                }
            }
            else
            {
                temp = log0(-success_prob);
                pdf_geometricRet = success_prob * Exp(failures * temp);
            }

            return pdf_geometricRet;
        }

        public static double cdf_geometric(double failures, double success_prob)
        {
            double cdf_geometricRet = default;
            failures = Conversion.Fix(failures);
            double temp;
            if (success_prob < 0d | success_prob > 1d)
            {
                cdf_geometricRet = modConstant.gcInfinity;
            }
            else if (failures < 0d)
            {
                cdf_geometricRet = 0d;
            }
            else if (success_prob == 1d)
            {
                if (failures >= 0d)
                {
                    cdf_geometricRet = 1d;
                }
                else
                {
                    cdf_geometricRet = 0d;
                }
            }
            else
            {
                temp = log0(-success_prob);
                cdf_geometricRet = -expm1((failures + 1d) * temp);
            }

            return cdf_geometricRet;
        }

        public static double comp_cdf_geometric(double failures, double success_prob)
        {
            double comp_cdf_geometricRet = default;
            failures = Conversion.Fix(failures);
            double temp;
            if (success_prob < 0d | success_prob > 1d)
            {
                comp_cdf_geometricRet = modConstant.gcInfinity;
            }
            else if (failures < 0d)
            {
                comp_cdf_geometricRet = 1d;
            }
            else if (success_prob == 1d)
            {
                if (failures >= 0d)
                {
                    comp_cdf_geometricRet = 0d;
                }
                else
                {
                    comp_cdf_geometricRet = 1d;
                }
            }
            else
            {
                temp = log0(-success_prob);
                comp_cdf_geometricRet = Exp((failures + 1d) * temp);
            }

            return comp_cdf_geometricRet;
        }

        public static double crit_geometric(double success_prob, double crit_prob)
        {
            double crit_geometricRet = default;
            if (success_prob <= 0d | success_prob >= 1d)
            {
                crit_geometricRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_geometricRet = modConstant.gcInfinity;
            }
            else
            {
                crit_geometricRet = Conversion.Fix(log0(-crit_prob) / log0(-success_prob));
            }

            return crit_geometricRet;
        }

        public static double comp_crit_geometric(double success_prob, double crit_prob)
        {
            double comp_crit_geometricRet = default;
            if (success_prob <= 0d | success_prob >= 1d)
            {
                comp_crit_geometricRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_geometricRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_geometricRet = Conversion.Fix(Log(crit_prob) / log0(-success_prob));
            }

            return comp_crit_geometricRet;
        }

        public static double lcb_geometric(double failures, double prob)
        {
            double lcb_geometricRet = default;
            failures = Conversion.Fix(failures);
            if (prob <= 0d | prob >= 1d)
            {
                lcb_geometricRet = modConstant.gcInfinity;
            }
            else if (failures < 0d)
            {
                lcb_geometricRet = modConstant.gcInfinity;
            }
            else
            {
                lcb_geometricRet = -expm1(log0(-prob) / (failures + 1d));
            }

            return lcb_geometricRet;
        }

        public static double TInv_dist(double prob, double df)
        {
            double TInv_distRet = default;

            prob = 1d - prob / 2d;
            df = Conversion.Fix(df);

            if (df <= 0d)
            {
                TInv_distRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                TInv_distRet = modConstant.gcInfinity;
            }
            else
            {
                TInv_distRet = invtdist(prob, df);
            }

            return TInv_distRet;

        }

        public static double ucb_geometric(double failures, double prob)
        {
            double ucb_geometricRet = default;
            failures = Conversion.Fix(failures);
            if (prob <= 0d | prob >= 1d)
            {
                ucb_geometricRet = modConstant.gcInfinity;
            }
            else if (failures < 0d)
            {
                ucb_geometricRet = modConstant.gcInfinity;
            }
            else if (failures > 0d)
            {
                ucb_geometricRet = -expm1(Log(prob) / failures);
            }
            else
            {
                ucb_geometricRet = 1d;
            }

            return ucb_geometricRet;
        }

        public static double pdf_negbinomial(double failures, double success_prob, double successes_reqd)
        {
            double pdf_negbinomialRet = default;
            double q, dfm;
            failures = Conversion.Fix(failures);
            successes_reqd = Conversion.Fix(successes_reqd);
            if (success_prob < 0d | success_prob > 1d)
            {
                pdf_negbinomialRet = modConstant.gcInfinity;
            }
            else if (successes_reqd + failures > 0d)
            {
                q = 1d - success_prob;
                if (success_prob <= q)
                {
                    dfm = successes_reqd - (successes_reqd + failures) * success_prob;
                }
                else
                {
                    dfm = (successes_reqd + failures) * q - failures;
                }
                pdf_negbinomialRet = successes_reqd / (successes_reqd + failures) * binomialTerm(failures, successes_reqd, q, success_prob, dfm);
            }
            else if (failures != 0d)
            {
                pdf_negbinomialRet = 0d;
            }
            else
            {
                pdf_negbinomialRet = 1d;
            }

            return pdf_negbinomialRet;
        }

        public static double cdf_negbinomial(double failures, double success_prob, double successes_reqd)
        {
            double cdf_negbinomialRet = default;
            double q, dfm;
            failures = Conversion.Fix(failures);
            successes_reqd = Conversion.Fix(successes_reqd);
            if (success_prob < 0d | success_prob > 1d)
            {
                cdf_negbinomialRet = modConstant.gcInfinity;
            }
            else
            {
                q = 1d - success_prob;
                if (success_prob <= q)
                {
                    dfm = successes_reqd - (successes_reqd + failures) * success_prob;
                }
                else
                {
                    dfm = (successes_reqd + failures) * q - failures;
                }
                cdf_negbinomialRet = binomial(failures, successes_reqd, q, success_prob, dfm);
            }

            return cdf_negbinomialRet;
        }

        public static double comp_cdf_negbinomial(double failures, double success_prob, double successes_reqd)
        {
            double comp_cdf_negbinomialRet = default;
            double q, dfm;
            failures = Conversion.Fix(failures);
            successes_reqd = Conversion.Fix(successes_reqd);
            if (success_prob < 0d | success_prob > 1d)
            {
                comp_cdf_negbinomialRet = modConstant.gcInfinity;
            }
            else
            {
                q = 1d - success_prob;
                if (success_prob <= q)
                {
                    dfm = successes_reqd - (successes_reqd + failures) * success_prob;
                }
                else
                {
                    dfm = (successes_reqd + failures) * q - failures;
                }
                comp_cdf_negbinomialRet = compbinomial(failures, successes_reqd, q, success_prob, dfm);
            }

            return comp_cdf_negbinomialRet;
        }

        public static double crit_negbinomial(double success_prob, double successes_reqd, double crit_prob)
        {
            double crit_negbinomialRet = default;
            successes_reqd = Conversion.Fix(successes_reqd);
            if (success_prob <= 0d | success_prob >= 1d)
            {
                crit_negbinomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_negbinomialRet = modConstant.gcInfinity;
            }
            else
            {
                crit_negbinomialRet = critnegbinom(successes_reqd, success_prob, 1d - success_prob, crit_prob);
            }

            return crit_negbinomialRet;
        }

        public static double comp_crit_negbinomial(double success_prob, double successes_reqd, double crit_prob)
        {
            double comp_crit_negbinomialRet = default;
            successes_reqd = Conversion.Fix(successes_reqd);
            if (success_prob <= 0d | success_prob >= 1d)
            {
                comp_crit_negbinomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_negbinomialRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_negbinomialRet = critcompnegbinom(successes_reqd, success_prob, 1d - success_prob, crit_prob);
            }

            return comp_crit_negbinomialRet;
        }

        public static double lcb_negbinomial(double failures, double successes_reqd, double prob)
        {
            double lcb_negbinomialRet = default;
            failures = Conversion.Fix(failures);
            successes_reqd = Conversion.Fix(successes_reqd);
            double temp;
            if (prob <= 0d | prob >= 1d)
            {
                lcb_negbinomialRet = modConstant.gcInfinity;
            }
            else if (failures < 0d | successes_reqd <= 0d)
            {
                lcb_negbinomialRet = modConstant.gcInfinity;
            }
            else
            {
                temp = invbinom(failures, successes_reqd, prob);
                lcb_negbinomialRet = oneMinusP;
            }

            return lcb_negbinomialRet;
        }

        public static double ucb_negbinomial(double failures, double successes_reqd, double prob)
        {
            double ucb_negbinomialRet = default;
            failures = Conversion.Fix(failures);
            successes_reqd = Conversion.Fix(successes_reqd);
            double temp;
            if (prob <= 0d | prob >= 1d)
            {
                ucb_negbinomialRet = modConstant.gcInfinity;
            }
            else if (failures < 0d | successes_reqd <= 0d)
            {
                ucb_negbinomialRet = modConstant.gcInfinity;
            }
            else if (failures > 0d)
            {
                temp = invcompbinom(failures - 1d, successes_reqd, prob);
                ucb_negbinomialRet = oneMinusP;
            }
            else
            {
                ucb_negbinomialRet = 1d;
            }

            return ucb_negbinomialRet;
        }

        public static double pdf_binomial(double sample_size, double successes, double success_prob)
        {
            double pdf_binomialRet = default;
            double q, dfm;
            sample_size = Conversion.Fix(sample_size);
            successes = Conversion.Fix(successes);
            if (success_prob < 0d | success_prob > 1d)
            {
                pdf_binomialRet = modConstant.gcInfinity;
            }
            else
            {
                q = 1d - success_prob;
                if (success_prob <= q)
                {
                    dfm = sample_size * success_prob - successes;
                }
                else
                {
                    dfm = sample_size - successes - sample_size * q;
                }
                pdf_binomialRet = binomialTerm(successes, sample_size - successes, success_prob, q, dfm);
            }

            return pdf_binomialRet;
        }

        public static double cdf_binomial(double sample_size, double successes, double success_prob)
        {
            double cdf_binomialRet = default;
            double q, dfm;
            sample_size = Conversion.Fix(sample_size);
            successes = Conversion.Fix(successes);
            if (success_prob < 0d | success_prob > 1d)
            {
                cdf_binomialRet = modConstant.gcInfinity;
            }
            else
            {
                q = 1d - success_prob;
                if (success_prob <= q)
                {
                    dfm = sample_size * success_prob - successes;
                }
                else
                {
                    dfm = sample_size - successes - sample_size * q;
                }
                cdf_binomialRet = binomial(successes, sample_size - successes, success_prob, q, dfm);
            }

            return cdf_binomialRet;
        }

        public static double comp_cdf_binomial(double sample_size, double successes, double success_prob)
        {
            double comp_cdf_binomialRet = default;
            double q, dfm;
            sample_size = Conversion.Fix(sample_size);
            successes = Conversion.Fix(successes);
            if (success_prob < 0d | success_prob > 1d)
            {
                comp_cdf_binomialRet = modConstant.gcInfinity;
            }
            else
            {
                q = 1d - success_prob;
                if (success_prob <= q)
                {
                    dfm = sample_size * success_prob - successes;
                }
                else
                {
                    dfm = sample_size - successes - sample_size * q;
                }
                comp_cdf_binomialRet = compbinomial(successes, sample_size - successes, success_prob, q, dfm);
            }

            return comp_cdf_binomialRet;
        }

        public static double crit_binomial(double sample_size, double success_prob, double crit_prob)
        {
            double crit_binomialRet = default;
            sample_size = Conversion.Fix(sample_size);
            if (success_prob <= 0d | success_prob >= 1d)
            {
                crit_binomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_binomialRet = modConstant.gcInfinity;
            }
            else if (sample_size <= 0d)
            {
                crit_binomialRet = modConstant.gcInfinity;
            }
            else
            {
                crit_binomialRet = critbinomial(sample_size, success_prob, crit_prob);
            }

            return crit_binomialRet;
        }

        public static double comp_crit_binomial(double sample_size, double success_prob, double crit_prob)
        {
            double comp_crit_binomialRet = default;
            sample_size = Conversion.Fix(sample_size);
            if (success_prob <= 0d | success_prob >= 1d)
            {
                comp_crit_binomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_binomialRet = modConstant.gcInfinity;
            }
            else if (sample_size <= 0d)
            {
                comp_crit_binomialRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_binomialRet = critcompbinomial(sample_size, success_prob, crit_prob);
            }

            return comp_crit_binomialRet;
        }


        public static double lcb_binomial(double sample_size, double successes, double prob)
        {
            double lcb_binomialRet = default;
            sample_size = Conversion.Fix(sample_size);
            successes = Conversion.Fix(successes);
            if (prob <= 0d | prob >= 1d)
            {
                lcb_binomialRet = modConstant.gcInfinity;
            }
            else if (sample_size < successes | successes < 0d)
            {
                lcb_binomialRet = modConstant.gcInfinity;
            }
            else if (successes > 0d)
            {
                lcb_binomialRet = invcompbinom(successes - 1d, sample_size - successes + 1d, prob);
            }
            else
            {
                lcb_binomialRet = 0d;
            }

            return lcb_binomialRet;
        }

        public static double ucb_binomial(double sample_size, double successes, double prob)
        {
            double ucb_binomialRet = default;
            sample_size = Conversion.Fix(sample_size);
            successes = Conversion.Fix(successes);
            if (prob <= 0d | prob >= 1d)
            {
                ucb_binomialRet = modConstant.gcInfinity;
            }
            else if (sample_size < successes | successes < 0d)
            {
                ucb_binomialRet = modConstant.gcInfinity;
            }
            else if (successes < sample_size)
            {
                ucb_binomialRet = invbinom(successes, sample_size - successes, prob);
            }
            else
            {
                ucb_binomialRet = 1d;
            }

            return ucb_binomialRet;
        }

        public static double pdf_poisson(double mean, double i)
        {
            double pdf_poissonRet = default;
            i = Conversion.Fix(i);
            pdf_poissonRet = poissonTerm(i, mean, mean - i);
            return pdf_poissonRet;
        }

        public static double cdf_poisson(double mean, double i)
        {
            double cdf_poissonRet = default;
            i = Conversion.Fix(i);
            cdf_poissonRet = cpoisson(i, mean, mean - i);
            return cdf_poissonRet;
        }

        public static double comp_cdf_poisson(double mean, double i)
        {
            double comp_cdf_poissonRet = default;
            i = Conversion.Fix(i);
            comp_cdf_poissonRet = comppoisson(i, mean, mean - i);
            return comp_cdf_poissonRet;
        }


        public static double crit_poisson(double mean, double crit_prob)
        {
            double crit_poissonRet = default;
            if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_poissonRet = modConstant.gcInfinity;
            }
            else if (mean <= 0d)
            {
                crit_poissonRet = modConstant.gcInfinity;
            }
            else
            {
                crit_poissonRet = critpoiss(mean, crit_prob);
            }

            return crit_poissonRet;
        }

        public static double comp_crit_poisson(double mean, double crit_prob)
        {
            double comp_crit_poissonRet = default;
            if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_poissonRet = modConstant.gcInfinity;
            }
            else if (mean <= 0d)
            {
                comp_crit_poissonRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_poissonRet = critcomppoiss(mean, crit_prob);
            }

            return comp_crit_poissonRet;
        }

        public static double lcb_poisson(double i, double prob)
        {
            double lcb_poissonRet = default;
            i = Conversion.Fix(i);
            if (prob <= 0d | prob >= 1d)
            {

                lcb_poissonRet = modConstant.gcInfinity;
            }
            else if (i < 0d)
            {
                lcb_poissonRet = modConstant.gcInfinity;
            }
            else if (i > 0d)
            {
                lcb_poissonRet = invcomppoisson(i - 1d, prob);
            }
            else
            {
                lcb_poissonRet = 0d;
            }

            return lcb_poissonRet;
        }

        public static double ucb_poisson(double i, double prob)
        {
            double ucb_poissonRet = default;
            i = Conversion.Fix(i);
            if (prob <= 0d | prob >= 1d)
            {
                ucb_poissonRet = modConstant.gcInfinity;
            }
            else if (i < 0d)
            {
                ucb_poissonRet = modConstant.gcInfinity;
            }
            else
            {
                ucb_poissonRet = invpoisson(i, prob);
            }

            return ucb_poissonRet;
        }

        public static double pdf_hypergeometric(double type1s, double sample_size, double tot_type1, double pop_size)
        {
            double pdf_hypergeometricRet = default;
            type1s = Conversion.Fix(type1s);
            sample_size = Conversion.Fix(sample_size);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            pdf_hypergeometricRet = hypergeometricTerm(type1s, sample_size - type1s, tot_type1 - type1s, pop_size - tot_type1 - sample_size + type1s);
            return pdf_hypergeometricRet;
        }

        public static double cdf_hypergeometric(double type1s, double sample_size, double tot_type1, double pop_size)
        {
            double cdf_hypergeometricRet = default;
            type1s = Conversion.Fix(type1s);
            sample_size = Conversion.Fix(sample_size);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            cdf_hypergeometricRet = hypergeometric(type1s, sample_size - type1s, tot_type1 - type1s, pop_size - tot_type1 - sample_size + type1s, false);
            return cdf_hypergeometricRet;
        }

        public static double comp_cdf_hypergeometric(double type1s, double sample_size, double tot_type1, double pop_size)
        {
            double comp_cdf_hypergeometricRet = default;
            type1s = Conversion.Fix(type1s);
            sample_size = Conversion.Fix(sample_size);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            comp_cdf_hypergeometricRet = hypergeometric(type1s, sample_size - type1s, tot_type1 - type1s, pop_size - tot_type1 - sample_size + type1s, true);
            return comp_cdf_hypergeometricRet;
        }

        public static double crit_hypergeometric(double sample_size, double tot_type1, double pop_size, double crit_prob)
        {
            double crit_hypergeometricRet = default;
            sample_size = Conversion.Fix(sample_size);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (sample_size < 0d | tot_type1 < 0d)
            {
                crit_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (sample_size == 0d | tot_type1 == 0d)
            {
                crit_hypergeometricRet = 0d;
            }
            else if (sample_size > pop_size | tot_type1 > pop_size)
            {
                crit_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (sample_size == pop_size | tot_type1 == pop_size)
            {
                crit_hypergeometricRet = Min(sample_size, tot_type1);
            }
            else
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object crithyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                crit_hypergeometricRet = Conversions.ToDouble(crithyperg(sample_size, tot_type1, pop_size, crit_prob));
            }

            return crit_hypergeometricRet;
        }

        public static double comp_crit_hypergeometric(double sample_size, double tot_type1, double pop_size, double crit_prob)
        {
            double comp_crit_hypergeometricRet = default;
            sample_size = Conversion.Fix(sample_size);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (sample_size < 0d | tot_type1 < 0d)
            {
                comp_crit_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (sample_size == 0d | tot_type1 == 0d)
            {
                comp_crit_hypergeometricRet = 0d;
            }
            else if (sample_size > pop_size | tot_type1 > pop_size)
            {
                comp_crit_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (sample_size == pop_size | tot_type1 == pop_size)
            {
                comp_crit_hypergeometricRet = Min(sample_size, tot_type1);
            }
            else
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critcomphyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                comp_crit_hypergeometricRet = Conversions.ToDouble(critcomphyperg(sample_size, tot_type1, pop_size, crit_prob));
            }

            return comp_crit_hypergeometricRet;
        }

        public static double lcb_hypergeometric(double type1s, double sample_size, double pop_size, double prob)
        {
            double lcb_hypergeometricRet = default;
            type1s = Conversion.Fix(type1s);
            sample_size = Conversion.Fix(sample_size);
            pop_size = Conversion.Fix(pop_size);
            if (prob <= 0d | prob >= 1d)
            {
                lcb_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s < 0d | type1s > sample_size)
            {
                lcb_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (pop_size < sample_size)
            {
                lcb_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s > 0d & pop_size > sample_size)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                lcb_hypergeometricRet = Conversions.ToDouble(Operators.AddObject(critneghyperg(type1s, sample_size, pop_size, prob * 1.000000000001d), type1s));
            }
            else
            {
                lcb_hypergeometricRet = type1s;
            }

            return lcb_hypergeometricRet;
        }

        public static double ucb_hypergeometric(double type1s, double sample_size, double pop_size, double prob)
        {
            double ucb_hypergeometricRet = default;
            type1s = Conversion.Fix(type1s);
            sample_size = Conversion.Fix(sample_size);
            pop_size = Conversion.Fix(pop_size);
            if (prob <= 0d | prob >= 1d)
            {
                ucb_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s < 0d | type1s > sample_size)
            {
                ucb_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (pop_size < sample_size)
            {
                ucb_hypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s < sample_size & pop_size > sample_size)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                ucb_hypergeometricRet = Conversions.ToDouble(Operators.AddObject(critcompneghyperg(type1s + 1d, sample_size, pop_size, prob * (1d - 0.000000000001d)), type1s));
            }
            else
            {
                ucb_hypergeometricRet = pop_size - (sample_size - type1s);
            }

            return ucb_hypergeometricRet;
        }

        private static double pdf_neghypergeometric(double type2s, double type1s_reqd, double tot_type1, double pop_size)
        {
            double pdf_neghypergeometricRet = default;
            type1s_reqd = Conversion.Fix(type1s_reqd);
            type2s = Conversion.Fix(type2s);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            if (type1s_reqd <= 0d | type2s < 0d | type2s > pop_size - tot_type1)
            {
                if (type2s == 0d)
                {
                    pdf_neghypergeometricRet = 1d;
                }
                else
                {
                    pdf_neghypergeometricRet = 0d;
                }
            }
            else
            {
                pdf_neghypergeometricRet = hypergeometricTerm(type1s_reqd - 1d, type2s, tot_type1 - type1s_reqd + 1d, pop_size - tot_type1 - type2s) * (tot_type1 - type1s_reqd + 1d) / (pop_size - type1s_reqd - type2s + 1d);
            }

            return pdf_neghypergeometricRet;
        }

        public static double cdf_neghypergeometric(double type2s, double type1s_reqd, double tot_type1, double pop_size)
        {
            double cdf_neghypergeometricRet = default;
            type1s_reqd = Conversion.Fix(type1s_reqd);
            type2s = Conversion.Fix(type2s);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            cdf_neghypergeometricRet = hypergeometric(type2s, type1s_reqd, pop_size - tot_type1 - type2s, tot_type1 - type1s_reqd, false);
            return cdf_neghypergeometricRet;
        }

        public static double comp_cdf_neghypergeometric(double type2s, double type1s_reqd, double tot_type1, double pop_size)
        {
            double comp_cdf_neghypergeometricRet = default;
            type1s_reqd = Conversion.Fix(type1s_reqd);
            type2s = Conversion.Fix(type2s);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            comp_cdf_neghypergeometricRet = hypergeometric(type2s, type1s_reqd, pop_size - tot_type1 - type2s, tot_type1 - type1s_reqd, true);
            return comp_cdf_neghypergeometricRet;
        }

        public static double crit_neghypergeometric(double type1s_reqd, double tot_type1, double pop_size, double crit_prob)
        {
            double crit_neghypergeometricRet = default;
            type1s_reqd = Conversion.Fix(type1s_reqd);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s_reqd <= 0d | tot_type1 < type1s_reqd | tot_type1 > pop_size)
            {
                crit_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (pop_size > tot_type1)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                crit_neghypergeometricRet = Conversions.ToDouble(critneghyperg(type1s_reqd, tot_type1, pop_size, crit_prob));
            }
            else
            {
                crit_neghypergeometricRet = 0d;
            }

            return crit_neghypergeometricRet;
        }

        public static double comp_crit_neghypergeometric(double type1s_reqd, double tot_type1, double pop_size, double crit_prob)
        {
            double comp_crit_neghypergeometricRet = default;
            type1s_reqd = Conversion.Fix(type1s_reqd);
            tot_type1 = Conversion.Fix(tot_type1);
            pop_size = Conversion.Fix(pop_size);
            if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s_reqd <= 0d | tot_type1 < type1s_reqd | tot_type1 > pop_size)
            {
                comp_crit_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (pop_size > tot_type1)
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                comp_crit_neghypergeometricRet = Conversions.ToDouble(critcompneghyperg(type1s_reqd, tot_type1, pop_size, crit_prob));
            }
            else
            {
                comp_crit_neghypergeometricRet = 0d;
            }

            return comp_crit_neghypergeometricRet;
        }

        public static double lcb_neghypergeometric(double type2s, double type1s_reqd, double pop_size, double prob)
        {
            double lcb_neghypergeometricRet = default;
            type2s = Conversion.Fix(type2s);
            type1s_reqd = Conversion.Fix(type1s_reqd);
            pop_size = Conversion.Fix(pop_size);
            if (prob <= 0d | prob >= 1d)
            {
                lcb_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s_reqd < 0d | type1s_reqd > pop_size)
            {
                lcb_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (type2s > pop_size - type1s_reqd)
            {
                lcb_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (pop_size == type2s + type1s_reqd)
            {
                lcb_neghypergeometricRet = type2s;
            }
            else
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                lcb_neghypergeometricRet = Conversions.ToDouble(Operators.AddObject(critneghyperg(type1s_reqd, type2s + type1s_reqd, pop_size, prob * 1.000000000001d), type1s_reqd));
            }

            return lcb_neghypergeometricRet;
        }

        public static double ucb_neghypergeometric(double type2s, double type1s_reqd, double pop_size, double prob)
        {
            double ucb_neghypergeometricRet = default;
            type2s = Conversion.Fix(type2s);
            type1s_reqd = Conversion.Fix(type1s_reqd);
            pop_size = Conversion.Fix(pop_size);
            if (prob <= 0d | prob >= 1d)
            {
                ucb_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (type1s_reqd < 0d | type1s_reqd > pop_size)
            {
                ucb_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (type2s > pop_size - type1s_reqd)
            {
                ucb_neghypergeometricRet = modConstant.gcInfinity;
            }
            else if (pop_size == type2s + type1s_reqd)
            {
                ucb_neghypergeometricRet = type2s;
            }
            else if (type2s == 0d)
            {
                ucb_neghypergeometricRet = pop_size;
            }
            else
            {
                // UPGRADE_WARNING: Couldn't resolve default property of object critcompneghyperg(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                ucb_neghypergeometricRet = Conversions.ToDouble(Operators.SubtractObject(Operators.AddObject(critcompneghyperg(type1s_reqd, type2s + type1s_reqd - 1d, pop_size, prob * (1d - 0.000000000001d)), type1s_reqd), 1d));
            }

            return ucb_neghypergeometricRet;
        }

        public static double cdf_exponential(double x, double lambda)
        {
            double cdf_exponentialRet = default;

            if (lambda < 0d)
            {
                cdf_exponentialRet = modConstant.gcInfinity;
            }
            else if (x < 0d)
            {
                cdf_exponentialRet = 0d;
            }
            else
            {
                cdf_exponentialRet = -expm1(-lambda * x);
            }

            return cdf_exponentialRet;
        }

        public static double comp_cdf_exponential(double x, double lambda)
        {
            double comp_cdf_exponentialRet = default;
            if (lambda < 0d)
            {
                comp_cdf_exponentialRet = modConstant.gcInfinity;
            }
            else if (x < 0d)
            {
                comp_cdf_exponentialRet = 1d;
            }
            else
            {
                comp_cdf_exponentialRet = Exp(-lambda * x);
            }

            return comp_cdf_exponentialRet;
        }

        public static double inv_exponential(double prob, double lambda)
        {
            double inv_exponentialRet = default;
            if (lambda <= 0d)
            {
                inv_exponentialRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_exponentialRet = modConstant.gcInfinity;
            }
            else
            {
                inv_exponentialRet = -log0(-prob) / lambda;
            }

            return inv_exponentialRet;
        }

        public static double comp_inv_exponential(double prob, double lambda)
        {
            double comp_inv_exponentialRet = default;
            if (lambda <= 0d)
            {
                comp_inv_exponentialRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                comp_inv_exponentialRet = modConstant.gcInfinity;
            }
            else
            {
                comp_inv_exponentialRet = -Log(prob) / lambda;
            }

            return comp_inv_exponentialRet;
        }

        public static double cdf_normal(double x)
        {
            double cdf_normalRet = default;
            cdf_normalRet = cnormal(x);
            return cdf_normalRet;
        }

        public static double inv_normal(double prob)
        {
            double inv_normalRet = default;
            if (prob <= 0d | prob >= 1d)
            {
                inv_normalRet = modConstant.gcInfinity;
            }
            else
            {
                inv_normalRet = invcnormal(prob);
            }

            return inv_normalRet;
        }

        public static double cdf_chi_sq(double x, double df)
        {
            double cdf_chi_sqRet = default;
            df = Conversion.Fix(df);
            if (df <= 0d)
            {
                cdf_chi_sqRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_chi_sqRet = 0d;
            }
            else
            {
                cdf_chi_sqRet = gamma(x / 2d, df / 2d);
            }

            return cdf_chi_sqRet;
        }

        public static double comp_cdf_chi_sq(double x, double df)
        {
            double comp_cdf_chi_sqRet = default;
            df = Conversion.Fix(df);
            if (df <= 0d)
            {
                comp_cdf_chi_sqRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_chi_sqRet = 1d;
            }
            else
            {
                comp_cdf_chi_sqRet = compgamma(x / 2d, df / 2d);
            }

            return comp_cdf_chi_sqRet;
        }

        public static double inv_chi_sq(double prob, double df)
        {
            double inv_chi_sqRet = default;
            df = Conversion.Fix(df);
            if (df <= 0d)
            {
                inv_chi_sqRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_chi_sqRet = modConstant.gcInfinity;
            }
            else
            {
                inv_chi_sqRet = 2d * invgamma(df / 2d, prob);
            }

            return inv_chi_sqRet;
        }

        public static double comp_inv_chi_sq(double prob, double df)
        {
            double comp_inv_chi_sqRet = default;
            df = Conversion.Fix(df);
            if (df <= 0d)
            {
                comp_inv_chi_sqRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                comp_inv_chi_sqRet = modConstant.gcInfinity;
            }
            else
            {
                comp_inv_chi_sqRet = 2d * invcompgamma(df / 2d, prob);
            }

            return comp_inv_chi_sqRet;
        }

        public static double cdf_gamma(double x, double shape_param, double scale_param)
        {
            double cdf_gammaRet = default;
            if (shape_param <= 0d)
            {
                cdf_gammaRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_gammaRet = 0d;
            }
            else
            {
                cdf_gammaRet = gamma(x / scale_param, shape_param);
            }

            return cdf_gammaRet;
        }

        public static double comp_cdf_gamma(double x, double shape_param, double scale_param)
        {
            double comp_cdf_gammaRet = default;
            if (shape_param <= 0d)
            {
                comp_cdf_gammaRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_gammaRet = 1d;
            }
            else
            {
                comp_cdf_gammaRet = compgamma(x / scale_param, shape_param);
            }

            return comp_cdf_gammaRet;
        }

        public static double inv_gamma(double prob, double shape_param, double scale_param)
        {
            double inv_gammaRet = default;
            if (shape_param <= 0d)
            {
                inv_gammaRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_gammaRet = modConstant.gcInfinity;
            }
            else
            {
                inv_gammaRet = scale_param * invgamma(shape_param, prob);
            }

            return inv_gammaRet;
        }

        public static double comp_inv_gamma(double prob, double shape_param, double scale_param)
        {
            double comp_inv_gammaRet = default;
            if (shape_param <= 0d)
            {
                comp_inv_gammaRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                comp_inv_gammaRet = modConstant.gcInfinity;
            }
            else
            {
                comp_inv_gammaRet = scale_param * invcompgamma(shape_param, prob);
            }

            return comp_inv_gammaRet;
        }

        public static double cdf_tdist(double x, double df)
        {
            double cdf_tdistRet = default;
            df = Conversion.Fix(df);
            if (df <= 0d)
            {
                cdf_tdistRet = modConstant.gcInfinity;
            }
            else
            {
                cdf_tdistRet = tdist(x, df);
            }

            return cdf_tdistRet;
        }


        public static double inv_tdist(double prob, double df)
        {
            double inv_tdistRet = default;

            df = Conversion.Fix(df);

            if (df <= 0d)
            {
                inv_tdistRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_tdistRet = modConstant.gcInfinity;
            }
            else
            {
                inv_tdistRet = invtdist(prob, df);
            }

            return inv_tdistRet;

        }

        public static double cdf_fdist(double x, double df1, double df2)
        {
            double cdf_fdistRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double p, q;
            if (df1 <= 0d | df2 <= 0d)
            {
                cdf_fdistRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_fdistRet = 0d;
            }
            else
            {
                p = df1 * x;
                q = df2 + p;
                p = p / q;
                q = df2 / q;
                df2 = df2 / 2d;
                df1 = df1 / 2d;
                if (p < 0.5d)
                {
                    cdf_fdistRet = beta(p, df1, df2);
                }
                else
                {
                    cdf_fdistRet = compbeta(q, df2, df1);
                }
            }

            return cdf_fdistRet;
        }

        public static double comp_cdf_fdist(double x, double df1, double df2)
        {
            double comp_cdf_fdistRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double p, q;
            if (df1 <= 0d | df2 <= 0d)
            {
                comp_cdf_fdistRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_fdistRet = 1d;
            }
            else
            {
                p = df1 * x;
                q = df2 + p;
                p = p / q;
                q = df2 / q;
                df2 = df2 / 2d;
                df1 = df1 / 2d;
                if (p < 0.5d)
                {
                    comp_cdf_fdistRet = compbeta(p, df1, df2);
                }
                else
                {
                    comp_cdf_fdistRet = beta(q, df2, df1);
                }
            }

            return comp_cdf_fdistRet;
        }

        public static double inv_fdist(double prob, double df1, double df2)
        {
            double inv_fdistRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double temp;
            if (df1 <= 0d | df2 <= 0d)
            {
                inv_fdistRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_fdistRet = modConstant.gcInfinity;
            }
            else
            {
                df1 = df1 / 2d;
                df2 = df2 / 2d;
                temp = invbeta(df1, df2, prob);
                inv_fdistRet = df2 * temp / (df1 * oneMinusP);
            }

            return inv_fdistRet;
        }

        public static double comp_inv_fdist(double prob, double df1, double df2)
        {
            double comp_inv_fdistRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double temp;
            if (df1 <= 0d | df2 <= 0d)
            {
                comp_inv_fdistRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                comp_inv_fdistRet = modConstant.gcInfinity;
            }
            else
            {
                df1 = df1 / 2d;
                df2 = df2 / 2d;
                temp = invcompbeta(df1, df2, prob);
                comp_inv_fdistRet = df2 * temp / (df1 * oneMinusP);
            }

            return comp_inv_fdistRet;
        }

        public static double cdf_beta(double x, double shape_param1, double shape_param2)
        {
            double cdf_betaRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d)
            {
                cdf_betaRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_betaRet = 0d;
            }
            else if (x >= 1d)
            {
                cdf_betaRet = 1d;
            }
            else
            {
                cdf_betaRet = beta(x, shape_param1, shape_param2);
            }

            return cdf_betaRet;
        }

        public static double comp_cdf_beta(double x, double shape_param1, double shape_param2)
        {
            double comp_cdf_betaRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d)
            {
                comp_cdf_betaRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_betaRet = 1d;
            }
            else if (x >= 1d)
            {
                comp_cdf_betaRet = 0d;
            }
            else
            {
                comp_cdf_betaRet = compbeta(x, shape_param1, shape_param2);
            }

            return comp_cdf_betaRet;
        }

        public static double inv_beta(double prob, double shape_param1, double shape_param2)
        {
            double inv_betaRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d)
            {
                inv_betaRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_betaRet = modConstant.gcInfinity;
            }
            else
            {
                inv_betaRet = invbeta(shape_param1, shape_param2, prob);
            }

            return inv_betaRet;
        }

        public static double comp_inv_beta(double prob, double shape_param1, double shape_param2)
        {
            double comp_inv_betaRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d)
            {
                comp_inv_betaRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                comp_inv_betaRet = modConstant.gcInfinity;
            }
            else
            {
                comp_inv_betaRet = invcompbeta(shape_param1, shape_param2, prob);
            }

            return comp_inv_betaRet;
        }

        private static double gamma_nc1(double x, double a, double nc)
        {
            double gamma_nc1Ret = default;
            double bb, aa, nc_dtemp;
            double W, n, p, s;
            double ptnc, result, term, ptx;
            n = a + Sqrt(Pow(a, 2d) + 4d * nc * x);
            n = Conversion.Fix(2d * nc * x / n);
            aa = n + a;
            bb = n;
            ptnc = poissonTerm(bb, nc, nc - bb);
            ptx = poissonTerm(aa, x, x - aa);
            aa = aa + 1d;
            bb = bb + 1d;
            p = nc / bb * ptnc;
            nc_derivative = p * ptx;
            s = x / aa * ptx;
            W = p;
            term = s * W;
            result = term;
            while (term > 0.000000000000001d * result & p > 1E-16d * W | p * s > 1E-16d * nc_derivative)
            {
                aa = aa + 1d;
                bb = bb + 1d;
                p = nc / bb * p;
                nc_derivative = nc_derivative + p * s;
                s = x / aa * s;
                W = W + p;
                term = s * W;
                result = result + term;
            }
            s = gamma(x, aa + 1d);
            gamma_nc1Ret = result + s * W;
            nc_dtemp = 0d;
            aa = n + a;
            bb = n;
            p = ptnc;
            s = ptx;
            W = gamma(x, aa);
            term = p * W;
            result = term;
            while (bb > 0d & (term > 0.000000000000001d * result | p * s > 1E-16d * nc_dtemp))
            {
                s = aa / x * s;
                nc_dtemp = nc_dtemp + p * s;
                p = bb / nc * p;
                W = W + s;
                term = p * W;
                result = result + term;
                aa = aa - 1d;
                bb = bb - 1d;
            }
            if (bb == 0d)
                aa = a;
            nc_dtemp = nc_dtemp + p * aa / x * s;
            p = cpoisson(bb - 1d, nc, nc - bb + 1d);
            gamma_nc1Ret = gamma_nc1Ret + result + p * W;
            nc_derivative = nc_derivative + nc_dtemp;
            return gamma_nc1Ret;
        }


        private static double comp_gamma_nc1(double x, double a, double nc)
        {
            double comp_gamma_nc1Ret = default;
            double bb, aa, nc_dtemp;
            double W, n, p, s;
            double ptnc, result, term, ptx;
            n = a + Sqrt(Pow(a, 2d) + 4d * nc * x);
            n = Conversion.Fix(2d * nc * x / n);
            aa = n + a;
            bb = n;
            ptnc = poissonTerm(bb, nc, nc - bb);
            ptx = poissonTerm(aa, x, x - aa);
            nc_derivative = 0d;
            p = ptnc;
            s = ptx;
            W = compgamma(x, aa);
            term = 0d;
            result = term;
            do
            {
                W = W + s;
                aa = aa + 1d;
                bb = bb + 1d;
                p = nc / bb * p;
                nc_derivative = nc_derivative + p * s;
                s = x / aa * s;
                term = p * W;
                result = result + term;
            }
            while (term > 0.000000000000001d * result & s > 1E-16d * W | p * s > 1E-16d * nc_derivative);
            p = comppoisson(bb, nc, nc - bb);
            comp_gamma_nc1Ret = result + p * W;
            aa = n + a;
            bb = n;
            s = ptx;
            nc_dtemp = 0d;
            p = ptnc;
            W = p;
            term = 0d;
            result = term;
            while (bb > 0d & (term > 0.000000000000001d * result & p > 1E-16d * W | p * s > 1E-16d * nc_derivative))
            {
                s = aa / x * s;
                nc_dtemp = nc_dtemp + p * s;
                p = bb / nc * p;
                term = s * W;
                result = result + term;
                W = W + p;
                aa = aa - 1d;
                bb = bb - 1d;
            }
            if (bb == 0d)
                aa = a;
            nc_dtemp = nc_dtemp + p * aa / x * s;
            s = compgamma(x, aa);
            comp_gamma_nc1Ret = comp_gamma_nc1Ret + result + s * W;
            nc_derivative = nc_derivative + nc_dtemp;
            return comp_gamma_nc1Ret;
        }

        private static double inv_gamma_nc1(double prob, double a, double nc)
        {
            double inv_gamma_nc1Ret = default;
            // Uses approx in A&S 26.4.27 for to get initial estimate the modified NR to improve it.
            double dif, x, pr, temp;
            double hi, lo;
            if (prob > 0.5d)
            {
                inv_gamma_nc1Ret = comp_inv_gamma_nc1(1d - prob, a, nc);
                return inv_gamma_nc1Ret;
            }

            lo = 0d;
            hi = 1E+308d;
            pr = Exp(-nc);
            if (pr > prob)
            {
                if (2d * prob > pr)
                {
                    x = comp_inv_gamma((pr - prob) / pr, a, 1d);
                }
                else
                {
                    x = inv_gamma(prob / pr, a, 1d);
                }
                if (x == 0d)
                {
                    x = 1E-308d;
                    pr = gamma_nc1(x, a, nc);
                    if (pr > prob)
                    {
                        inv_gamma_nc1Ret = 0d;
                        return inv_gamma_nc1Ret;
                    }
                }
            }
            else
            {
                x = inv_gamma(prob, (a + nc) / (1d + nc / (a + nc)), 1d);
                x = x * (1d + nc / (a + nc));
            }
            dif = x;
            do
            {
                pr = gamma_nc1(x, a, nc);
                if (pr < 3E-308d & nc_derivative == 0d)
                {
                    lo = x;
                    dif = dif / 2d;
                    x = x - dif;
                }
                else if (nc_derivative == 0d)
                {
                    hi = x;
                    dif = dif / 2d;
                    x = x - dif;
                }
                else
                {
                    if (pr < prob)
                    {
                        lo = x;
                    }
                    else
                    {
                        hi = x;
                    }
                    temp = (pr - prob) / prob;
                    if (Abs(temp) < 0.5d)
                    {
                        dif = -(pr / nc_derivative) * log0((pr - prob) / prob);
                    }
                    else
                    {
                        dif = -(pr / nc_derivative) * Log(pr / prob);
                    }
                    if (x + dif < lo)
                    {
                        dif = (lo - x) / 2d;
                    }
                    else if (x + dif > hi)
                    {
                        dif = (hi - x) / 2d;
                    }
                    x = x + dif;
                }
            }
            while (Abs(pr - prob) > prob * 0.00000000000001d & Abs(dif) > Abs(x) * 0.0000000001d);
            inv_gamma_nc1Ret = x;
            return inv_gamma_nc1Ret;
        }

        private static double comp_inv_gamma_nc1(double prob, double a, double nc)
        {
            double comp_inv_gamma_nc1Ret = default;
            // Uses approx in A&S 26.4.27 for to get initial estimate the modified NR to improve it.
            double dif, x, pr, temp;
            double hi, lo;
            if (prob > 0.5d)
            {
                comp_inv_gamma_nc1Ret = inv_gamma_nc1(1d - prob, a, nc);
                return comp_inv_gamma_nc1Ret;
            }

            lo = 0d;
            hi = 1E+308d;
            pr = Exp(-nc);
            if (pr > prob)
            {
                x = comp_inv_gamma(prob / pr, a, 1d); // Is this as small as x could be?
            }
            else
            {
                x = comp_inv_gamma(prob, (a + nc) / (1d + nc / (a + nc)), 1d);
                x = x * (1d + nc / (a + nc));
            }
            dif = x;
            do
            {
                pr = comp_gamma_nc1(x, a, nc);
                if (pr < 3E-308d & nc_derivative == 0d)
                {
                    hi = x;
                    dif = dif / 2d;
                    x = x - dif;
                }
                else if (nc_derivative == 0d)
                {
                    lo = x;
                    dif = dif / 2d;
                    x = x - dif;
                }
                else
                {
                    if (pr < prob)
                    {
                        hi = x;
                    }
                    else
                    {
                        lo = x;
                    }
                    temp = (pr - prob) / prob;
                    if (Abs(temp) < 0.5d)
                    {
                        dif = pr / nc_derivative * log0((pr - prob) / prob);
                    }
                    else
                    {
                        dif = pr / nc_derivative * Log(pr / prob);
                    }
                    if (x + dif < lo)
                    {
                        dif = (lo - x) / 2d;
                    }
                    else if (x + dif > hi)
                    {
                        dif = (hi - x) / 2d;
                    }
                    x = x + dif;
                }
            }
            while (Abs(pr - prob) > prob * 0.00000000000001d & Abs(dif) > Abs(x) * 0.0000000001d);
            comp_inv_gamma_nc1Ret = x;
            return comp_inv_gamma_nc1Ret;
        }

        public static double cdf_gamma_nc(double x, double shape_param, double nc_param)
        {
            double cdf_gamma_ncRet = default;
            // // Calculate 1-cdf of noncentral gamma
            if (shape_param < 0d | nc_param < 0d | nc_param > nc_limit)
            {
                cdf_gamma_ncRet = modConstant.gcInfinity;
            }
            else if (x < 0d)
            {
                cdf_gamma_ncRet = 0d;
            }
            else if (shape_param + nc_param == 0d)  // limit as shape_param+nc_param->0 is degenerate point mass at zero
            {
                cdf_gamma_ncRet = 1d; // if fix central gamma, then works for degenerate poisson
            }
            else if (x == 0d & shape_param > 0d)  // needed?
            {
                cdf_gamma_ncRet = 0d;
            }
            else if (nc_param == 0d)
            {
                cdf_gamma_ncRet = gamma(x, shape_param);
            }
            // ElseIf (shape_param = 0#) Then              ' extends Ruben (1974) and Cohen (1988) recurrence
            // cdf_gamma_nc = ((x + shape_param + 2#) * gamma_nc1(x, shape_param + 2#, nc_param) + (nc_param - shape_param - 2#) * gamma_nc1(x, shape_param + 4#, nc_param) - nc_param * gamma_nc1(x, shape_param + 6#, nc_param)) / x
            else if (x < 1d | x <= shape_param + nc_param)
            {
                cdf_gamma_ncRet = gamma_nc1(x, shape_param, nc_param);
            }
            else
            {
                cdf_gamma_ncRet = 1d - comp_gamma_nc1(x, shape_param, nc_param);
            }

            return cdf_gamma_ncRet;
        }

        public static double comp_cdf_gamma_nc(double x, double shape_param, double nc_param)
        {
            double comp_cdf_gamma_ncRet = default;
            // // Calculate 1-cdf of noncentral gamma
            if (shape_param < 0d | nc_param < 0d | nc_param > nc_limit)
            {
                comp_cdf_gamma_ncRet = modConstant.gcInfinity;
            }
            else if (x < 0d)
            {
                comp_cdf_gamma_ncRet = 1d;
            }
            else if (shape_param + nc_param == 0d)  // limit as shape_param+nc_param->0 is degenerate point mass at zero
            {
                comp_cdf_gamma_ncRet = 0d; // if fix central gamma, then works for degenerate poisson
            }
            else if (x == 0d & shape_param > 0d)  // needed?
            {
                comp_cdf_gamma_ncRet = 1d;
            }
            else if (nc_param == 0d)
            {
                comp_cdf_gamma_ncRet = compgamma(x, shape_param);
            }
            // ElseIf (shape_param = 0#) Then              ' extends Ruben (1974) and Cohen (1988) recurrence
            // comp_cdf_gamma_nc = ((x + shape_param + 2#) * comp_gamma_nc1(x, shape_param + 2#, nc_param) + (nc_param - shape_param - 2#) * comp_gamma_nc1(x, shape_param + 4#, nc_param) - nc_param * comp_gamma_nc1(x, shape_param + 6#, nc_param)) / x
            else if (x < 1d | x >= shape_param + nc_param)
            {
                comp_cdf_gamma_ncRet = comp_gamma_nc1(x, shape_param, nc_param);
            }
            else
            {
                comp_cdf_gamma_ncRet = 1d - gamma_nc1(x, shape_param, nc_param);
            }

            return comp_cdf_gamma_ncRet;
        }

        public static double inv_gamma_nc(double prob, double shape_param, double nc_param)
        {
            double inv_gamma_ncRet = default;
            if (shape_param <= 0d | nc_param < 0d | nc_param > nc_limit)
            {
                inv_gamma_ncRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                inv_gamma_ncRet = modConstant.gcInfinity;
            }
            else
            {
                inv_gamma_ncRet = inv_gamma_nc1(prob, shape_param, nc_param);
            }

            return inv_gamma_ncRet;
        }

        public static double comp_inv_gamma_nc(double prob, double shape_param, double nc_param)
        {
            double comp_inv_gamma_ncRet = default;
            if (shape_param <= 0d | nc_param < 0d | nc_param > nc_limit)
            {
                comp_inv_gamma_ncRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= 1d)
            {
                comp_inv_gamma_ncRet = modConstant.gcInfinity;
            }
            else
            {
                comp_inv_gamma_ncRet = comp_inv_gamma_nc1(prob, shape_param, nc_param);
            }

            return comp_inv_gamma_ncRet;
        }

        public static double cdf_Chi2_nc(double x, double df, double nc)
        {
            double cdf_Chi2_ncRet = default;
            // // Calculate cdf of noncentral chi-square
            // //   parametrized per Johnson & Kotz, SAS, etc. so that cdf_Chi2_nc(x,df,nc) = cdf_gamma_nc(x/2,df/2,nc/2)
            // //   If Xi ~ N(Di,1) independent, then sum(Xi,i=1..n) ~ Chi2_nc(n,nc) with nc=sum(Di,i=1..n)
            // //   Note that Knusel, Graybill, etc. use a different noncentrality parameter lambda=nc/2
            // //   Need alternate approach for large nc, for example with df=1 and nc=300,
            // //      cdf_normal(Sqr(x)-Sqr(nc)) -cdf_normal(-Sqr(x)-Sqr(nc))
            // //   is accurate to 14 figures, while this approach is accurate to none.
            df = Conversion.Fix(df);
            if (df < 0d | nc < 0d | nc > 2d * nc_limit)
            {
                cdf_Chi2_ncRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_Chi2_ncRet = 0d;
            }
            else if (df + nc == 0d)  // limit as df+nc->0 is degenerate point mass at zero
            {
                cdf_Chi2_ncRet = 1d; // if fix central chi-square, then works for degenerate poisson
            }
            else if (x < 2d | x <= df + nc)
            {
                cdf_Chi2_ncRet = gamma_nc1(x / 2d, df / 2d, nc / 2d);
            }
            else
            {
                cdf_Chi2_ncRet = 1d - comp_gamma_nc1(x / 2d, df / 2d, nc / 2d);
            }

            return cdf_Chi2_ncRet;
        }

        public static double comp_cdf_Chi2_nc(double x, double df, double nc)
        {
            double comp_cdf_Chi2_ncRet = default;
            // // Calculate 1-cdf of noncentral chi-square
            // //   parametrized per Johnson & Kotz, SAS, etc. so that cdf_Chi2_nc(x,df,nc) = cdf_gamma_nc(x/2,df/2,nc/2)
            // //   If Xi ~ N(Di,1) independent, then sum(Xi,i=1..n) ~ Chi2_nc(n,nc) with nc=sum(Di,i=1..n)
            // //   Note that Knusel, Graybill, etc. use a different noncentrality parameter lambda=nc/2
            // //   Need alternate approach for x >> large nc, for example with x>1480, df=1 and nc=300,
            // //      cdf_normal(-Sqr(x)+Sqr(nc))+cdf_normal(-Sqr(x)-Sqr(nc))
            // //   is accurate to 13 figures, while this approach gives 1 figure or less.
            df = Conversion.Fix(df);
            if (df < 0d | nc < 0d | nc > 2d * nc_limit)
            {
                comp_cdf_Chi2_ncRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_Chi2_ncRet = 1d;
            }
            else if (df + nc == 0d)  // limit as df+nc->0 is degenerate point mass at zero
            {
                comp_cdf_Chi2_ncRet = 0d; // if fix central chi-square, then works for degenerate poisson
            }
            else if (x < 2d | x >= df + nc)
            {
                comp_cdf_Chi2_ncRet = comp_gamma_nc1(x / 2d, df / 2d, nc / 2d);
            }
            else
            {
                comp_cdf_Chi2_ncRet = 1d - gamma_nc1(x / 2d, df / 2d, nc / 2d);
            }

            return comp_cdf_Chi2_ncRet;
        }

        public static double inv_Chi2_nc(double prob, double df, double nc)
        {
            double inv_Chi2_ncRet = default;
            df = Conversion.Fix(df);
            inv_Chi2_ncRet = 2d * inv_gamma_nc(prob, df / 2d, nc / 2d);
            return inv_Chi2_ncRet;
        }

        public static double comp_inv_Chi2_nc(double prob, double df, double nc)
        {
            double comp_inv_Chi2_ncRet = default;
            df = Conversion.Fix(df);
            comp_inv_Chi2_ncRet = 2d * comp_inv_gamma_nc(prob, df / 2d, nc / 2d);
            return comp_inv_Chi2_ncRet;
        }

        private static double beta_nc1(double x, double y, double a, double b, double nc)
        {
            double beta_nc1Ret = default;
            // y is 1-x but held accurately to avoid possible cancellation errors
            double bb, aa, nc_dtemp;
            double W, n, p, s;
            double ptnc, result, term, ptx;
            aa = a - nc * x * (a + b);
            bb = x * nc - 1d - a;
            if (bb < 0d)
            {
                n = bb - Sqrt(Pow(bb, 2d) - 4d * aa);
                n = Conversion.Fix(2d * aa / n);
            }
            else
            {
                n = Conversion.Fix((bb + Sqrt(Pow(bb, 2d) - 4d * aa)) / 2d);
            }
            if (n < 0d)
            {
                n = 0d;
            }
            aa = n + a;
            bb = n;
            ptnc = poissonTerm(bb, nc, nc - bb);
            ptx = b * binomialTerm(aa, b, x, y, (aa + b) * x - aa); // (aa + b)*(I(x, aa, b) - I(x, aa + 1, b))
            aa = aa + 1d;
            bb = bb + 1d;
            p = nc / bb * ptnc;
            nc_derivative = p * ptx;
            s = x / aa * ptx; // I(x, aa, b) - I(x, aa + 1, b)
            W = p;
            term = s * W;
            result = term;
            while (term > 0.000000000000001d * result & p > 1E-16d * W | p * s > 1E-16d * nc_derivative)
            {
                s = (aa + b) * s;
                aa = aa + 1d;
                bb = bb + 1d;
                p = nc / bb * p;
                nc_derivative = nc_derivative + p * s;
                s = x / aa * s; // I(x, aa, b) - I(x, aa + 1, b)
                W = W + p;
                term = s * W;
                result = result + term;
            }
            if (x > y)
            {
                s = compbeta(y, b, aa + 1d);
            }
            else
            {
                s = beta(x, aa + 1d, b);
            }
            beta_nc1Ret = result + s * W;
            nc_dtemp = 0d;
            aa = n + a;
            bb = n;
            p = ptnc;
            s = ptx / (aa + b); // I(x, aa, b) - I(x, aa + 1, b)
            if (x > y)
            {
                W = compbeta(y, b, aa); // I(x, aa, b)
            }
            else
            {
                W = beta(x, aa, b);
            } // I(x, aa, b)
            term = p * W;
            result = term;
            while (bb > 0d & (term > 0.000000000000001d * result & s > 1E-16d * W | p * s > 1E-16d * nc_derivative))
            {
                s = aa / x * s;
                nc_dtemp = nc_dtemp + p * s;
                p = bb / nc * p;
                aa = aa - 1d;
                bb = bb - 1d;
                if (bb == 0d)
                    aa = a;
                s = s / (aa + b); // I(x, aa, b) - I(x, aa + 1, b)
                W = W + s; // I(x, aa, b)
                term = p * W;
                result = result + term;
            }
            nc_dtemp = nc_dtemp + p * aa / x * s;
            p = cpoisson(bb - 1d, nc, nc - bb + 1d);
            beta_nc1Ret = beta_nc1Ret + result + p * W;
            nc_derivative = (nc_derivative + nc_dtemp) / y;
            return beta_nc1Ret;
        }

        private static double comp_beta_nc1(double x, double y, double a, double b, double nc)
        {
            double comp_beta_nc1Ret = default;
            // y is 1-x but held accurately to avoid possible cancellation errors
            double bb, aa, nc_dtemp;
            double W, n, p, s;
            double ptnc, result, term, ptx;
            aa = a - nc * x * (a + b);
            bb = x * nc - 1d - a;
            if (bb < 0d)
            {
                n = bb - Sqrt(Pow(bb, 2d) - 4d * aa);
                n = Conversion.Fix(2d * aa / n);
            }
            else
            {
                n = Conversion.Fix((bb + Sqrt(Pow(bb, 2d) - 4d * aa)) / 2d);
            }
            if (n < 0d)
            {
                n = 0d;
            }
            aa = n + a;
            bb = n;
            ptnc = poissonTerm(bb, nc, nc - bb);
            ptx = b / (aa + b) * binomialTerm(aa, b, x, y, (aa + b) * x - aa); // (1 - I(x, aa + 1, b)) - (1 - I(x, aa, b))
            p = ptnc;
            nc_derivative = 0d;
            s = ptx;
            if (x > y)
            {
                W = beta(y, b, aa); // 1 - I(x, aa, b)
            }
            else
            {
                W = compbeta(x, aa, b);
            } // 1 - I(x, aa, b)
            term = 0d;
            result = term;
            do
            {
                W = W + s; // 1 - I(x, aa, b)
                s = (aa + b) * s;
                aa = aa + 1d;
                bb = bb + 1d;
                p = nc / bb * p;
                nc_derivative = nc_derivative + p * s;
                s = x / aa * s; // (1 - I(x, aa + 1, b)) - (1 - I(x, aa, b))
                term = p * W;
                result = result + term;
            }
            while (term > 0.000000000000001d * result & s > 1E-16d * W | p * s > 1E-16d * nc_derivative);
            p = comppoisson(bb, nc, nc - bb);
            comp_beta_nc1Ret = result + p * W;
            nc_dtemp = 0d;
            aa = n + a;
            bb = n;
            p = ptnc;
            s = ptx;
            W = p;
            term = 0d;
            result = term;
            while (bb > 0d & (term > 0.000000000000001d * result & p > 1E-16d * W | p * s > 1E-16d * nc_derivative))
            {
                s = aa / x * s;
                nc_dtemp = nc_dtemp + p * s;
                p = bb / nc * p;
                aa = aa - 1d;
                bb = bb - 1d;
                if (bb == 0d)
                    aa = a;
                s = s / (aa + b); // (1 - I(x, aa + 1, b)) - (1 - I(x, aa + 1, b))
                term = s * W;
                result = result + term;
                W = W + p;
            }
            nc_dtemp = nc_dtemp + p * aa / x * s;
            if (x > y)
            {
                s = beta(y, b, aa);
            }
            else
            {
                s = compbeta(x, aa, b);
            }
            comp_beta_nc1Ret = comp_beta_nc1Ret + result + s * W;
            nc_derivative = (nc_derivative + nc_dtemp) / y;
            return comp_beta_nc1Ret;
        }

        private static double inv_beta_nc1(double prob, double a, double b, double nc)
        {
            double inv_beta_nc1Ret = default;
            // Uses approx in A&S 26.6.26 for to get initial estimate the modified NR to improve it.
            double dif = default, y, x, pr, temp;
            double hip, lop;
            double hix, lox;
            if (prob > 0.5d)
            {
                inv_beta_nc1Ret = comp_inv_beta_nc1(1d - prob, a, b, nc);
                return inv_beta_nc1Ret;
            }

            lop = 0d;
            hip = 1d;
            lox = 0d;
            hix = 1d;
            pr = Exp(-nc);
            if (pr > prob)
            {
                if (2d * prob > pr)
                {
                    x = comp_inv_beta((pr - prob) / pr, a, b);
                }
                else
                {
                    x = inv_beta(prob / pr, a, b);
                }
                if (x == 0d)
                {
                    inv_beta_nc1Ret = 0d;
                    return inv_beta_nc1Ret;
                }
                else
                {
                    temp = oneMinusP;
                    y = inv_beta(prob, Pow(a + nc, 2d) / (a + 2d * nc), b);
                    oneMinusP = (a + nc) * oneMinusP / (a + nc * (1d + y));
                    if (temp > oneMinusP)
                    {
                        oneMinusP = temp;
                    }
                    else
                    {
                        x = (a + 2d * nc) * y / (a + nc * (1d + y));
                    }
                }
            }
            else
            {
                y = inv_beta(prob, Pow(a + nc, 2d) / (a + 2d * nc), b);
                x = (a + 2d * nc) * y / (a + nc * (1d + y));
                oneMinusP = (a + nc) * oneMinusP / (a + nc * (1d + y));
                if (oneMinusP < 1E-308d) // Don't think we want this want a general terminate if too small and wanting to get smaller
                {
                    oneMinusP = 1E-308d;
                    pr = beta_nc1(x, oneMinusP, a, b, nc);
                    if (pr < prob)
                    {
                        inv_beta_nc1Ret = 1d;
                        oneMinusP = 0d;
                        return inv_beta_nc1Ret;
                    }
                }
            }
            do
            {
                pr = beta_nc1(x, oneMinusP, a, b, nc);
                if (pr < 3E-308d & nc_derivative == 0d)
                {
                    hip = oneMinusP;
                    lox = x;
                    dif = dif / 2d;
                    x = x - dif;
                    oneMinusP = oneMinusP + dif;
                }
                else if (nc_derivative == 0d)
                {
                    lop = oneMinusP;
                    hix = x;
                    dif = dif / 2d;
                    x = x - dif;
                    oneMinusP = oneMinusP + dif;
                }
                else
                {
                    if (pr < prob)
                    {
                        hip = oneMinusP;
                        lox = x;
                    }
                    else
                    {
                        lop = oneMinusP;
                        hix = x;
                    }
                    temp = (pr - prob) / prob;
                    if (Abs(temp) < 0.5d)
                    {
                        dif = -(pr / nc_derivative) * log0((pr - prob) / prob);
                    }
                    else
                    {
                        dif = -(pr / nc_derivative) * Log(pr / prob);
                    }
                    if (x > oneMinusP)
                    {
                        if (oneMinusP - dif < lop)
                        {
                            dif = (oneMinusP - lop) * 0.9d;
                        }
                        else if (oneMinusP - dif > hip)
                        {
                            dif = (oneMinusP - hip) * 0.9d;
                        }
                    }
                    else if (x + dif < lox)
                    {
                        dif = (lox - x) * 0.9d;
                    }
                    else if (x + dif > hix)
                    {
                        dif = (hix - x) * 0.9d;
                    }
                    x = x + dif;
                    oneMinusP = oneMinusP - dif;
                }
            }
            while (Abs(pr - prob) > prob * 0.00000000000001d & Abs(dif) > Abs(Min(x, oneMinusP)) * 0.0000000001d);
            inv_beta_nc1Ret = x;
            return inv_beta_nc1Ret;
        }

        private static double comp_inv_beta_nc1(double prob, double a, double b, double nc)
        {
            double comp_inv_beta_nc1Ret = default;
            // Uses approx in A&S 26.6.26 for to get initial estimate the modified NR to improve it.
            double dif, y, x, pr, temp;
            double hip, lop;
            double hix, lox;
            if (prob > 0.5d)
            {
                comp_inv_beta_nc1Ret = inv_beta_nc1(1d - prob, a, b, nc);
                return comp_inv_beta_nc1Ret;
            }

            lop = 0d;
            hip = 1d;
            lox = 0d;
            hix = 1d;
            pr = Exp(-nc);
            if (pr > prob)
            {
                if (2d * prob > pr)
                {
                    x = inv_beta((pr - prob) / pr, a, b);
                }
                else
                {
                    x = comp_inv_beta(prob / pr, a, b);
                }
                if (oneMinusP == 0d)
                {
                    oneMinusP = 1E-308d;
                    pr = comp_beta_nc1(x, oneMinusP, a, b, nc);
                    if (pr > prob)
                    {
                        comp_inv_beta_nc1Ret = 1d;
                        oneMinusP = 0d;
                        return comp_inv_beta_nc1Ret;
                    }
                }
                else
                {
                    temp = oneMinusP;
                    y = comp_inv_beta(prob, Pow(a + nc, 2d) / (a + 2d * nc), b);
                    oneMinusP = (a + nc) * oneMinusP / (a + nc * (1d + y));
                    if (temp < oneMinusP)
                    {
                        oneMinusP = temp;
                    }
                    else
                    {
                        x = (a + 2d * nc) * y / (a + nc * (1d + y));
                    }
                    if (oneMinusP == 0d)
                    {
                        oneMinusP = 1E-308d;
                        pr = comp_beta_nc1(x, oneMinusP, a, b, nc);
                        if (pr > prob)
                        {
                            comp_inv_beta_nc1Ret = 1d;
                            oneMinusP = 0d;
                            return comp_inv_beta_nc1Ret;
                        }
                    }
                }
            }
            else
            {
                y = comp_inv_beta(prob, Pow(a + nc, 2d) / (a + 2d * nc), b);
                x = (a + 2d * nc) * y / (a + nc * (1d + y));
                oneMinusP = (a + nc) * oneMinusP / (a + nc * (1d + y));
                if (oneMinusP == 0d)
                {
                    oneMinusP = 1E-308d;
                    pr = comp_beta_nc1(x, oneMinusP, a, b, nc);
                    if (pr > prob)
                    {
                        comp_inv_beta_nc1Ret = 1d;
                        oneMinusP = 0d;
                        return comp_inv_beta_nc1Ret;
                    }
                }
            }
            dif = x;
            do
            {
                pr = comp_beta_nc1(x, oneMinusP, a, b, nc);
                if (pr < 3E-308d & nc_derivative == 0d)
                {
                    lop = oneMinusP;
                    hix = x;
                    dif = dif / 2d;
                    x = x - dif;
                    oneMinusP = oneMinusP + dif;
                }
                else if (nc_derivative == 0d)
                {
                    hip = oneMinusP;
                    lox = x;
                    dif = dif / 2d;
                    x = x - dif;
                    oneMinusP = oneMinusP + dif;
                }
                else
                {
                    if (pr < prob)
                    {
                        lop = oneMinusP;
                        hix = x;
                    }
                    else
                    {
                        hip = oneMinusP;
                        lox = x;
                    }
                    temp = (pr - prob) / prob;
                    if (Abs(temp) < 0.5d)
                    {
                        dif = pr / nc_derivative * log0((pr - prob) / prob);
                    }
                    else
                    {
                        dif = pr / nc_derivative * Log(pr / prob);
                    }
                    if (x > oneMinusP)
                    {
                        if (oneMinusP - dif < lop)
                        {
                            dif = (oneMinusP - lop) * 0.9d;
                        }
                        else if (oneMinusP - dif > hip)
                        {
                            dif = (oneMinusP - hip) * 0.9d;
                        }
                    }
                    else if (x + dif < lox)
                    {
                        dif = (lox - x) * 0.9d;
                    }
                    else if (x + dif > hix)
                    {
                        dif = (hix - x) * 0.9d;
                    }
                    x = x + dif;
                    oneMinusP = oneMinusP - dif;
                }
            }
            while (Abs(pr - prob) > prob * 0.00000000000001d & Abs(dif) > Abs(Min(x, oneMinusP)) * 0.0000000001d);
            comp_inv_beta_nc1Ret = x;
            return comp_inv_beta_nc1Ret;
        }

        public static double cdf_beta_nc(double x, double shape_param1, double shape_param2, double nc_param)
        {
            double cdf_beta_ncRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d | nc_param < 0d | nc_param > nc_limit)
            {
                cdf_beta_ncRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_beta_ncRet = 0d;
            }
            else if (x >= 1d)
            {
                cdf_beta_ncRet = 1d;
            }
            else if (nc_param == 0d)
            {
                cdf_beta_ncRet = beta(x, shape_param1, shape_param2);
            }
            else if (shape_param1 < 1d | x * shape_param2 <= (1d - x) * (shape_param1 + nc_param))
            {
                cdf_beta_ncRet = beta_nc1(x, 1d - x, shape_param1, shape_param2, nc_param);
            }
            else
            {
                cdf_beta_ncRet = 1d - comp_beta_nc1(x, 1d - x, shape_param1, shape_param2, nc_param);
            }

            return cdf_beta_ncRet;
        }

        public static double comp_cdf_beta_nc(double x, double shape_param1, double shape_param2, double nc_param)
        {
            double comp_cdf_beta_ncRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d | nc_param < 0d | nc_param > nc_limit)
            {
                comp_cdf_beta_ncRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_beta_ncRet = 1d;
            }
            else if (x >= 1d)
            {
                comp_cdf_beta_ncRet = 0d;
            }
            else if (nc_param == 0d)
            {
                comp_cdf_beta_ncRet = compbeta(x, shape_param1, shape_param2);
            }
            else if (shape_param1 < 1d | x * shape_param2 >= (1d - x) * (shape_param1 + nc_param))
            {
                comp_cdf_beta_ncRet = comp_beta_nc1(x, 1d - x, shape_param1, shape_param2, nc_param);
            }
            else
            {
                comp_cdf_beta_ncRet = 1d - beta_nc1(x, 1d - x, shape_param1, shape_param2, nc_param);
            }

            return comp_cdf_beta_ncRet;
        }

        public static double inv_beta_nc(double prob, double shape_param1, double shape_param2, double nc_param)
        {
            double inv_beta_ncRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d | nc_param < 0d | nc_param > nc_limit | prob <= 0d | prob >= 1d)
            {
                inv_beta_ncRet = modConstant.gcInfinity;
            }
            else if (nc_param == 0d)
            {
                inv_beta_ncRet = inv_beta(prob, shape_param1, shape_param2);
            }
            else
            {
                inv_beta_ncRet = inv_beta_nc1(prob, shape_param1, shape_param2, nc_param);
            }

            return inv_beta_ncRet;
        }

        public static double comp_inv_beta_nc(double prob, double shape_param1, double shape_param2, double nc_param)
        {
            double comp_inv_beta_ncRet = default;
            if (shape_param1 <= 0d | shape_param2 <= 0d | nc_param < 0d | nc_param > nc_limit | prob <= 0d | prob >= 1d)
            {
                comp_inv_beta_ncRet = modConstant.gcInfinity;
            }
            else if (nc_param == 0d)
            {
                comp_inv_beta_ncRet = comp_inv_beta(prob, shape_param1, shape_param2);
            }
            else
            {
                comp_inv_beta_ncRet = comp_inv_beta_nc1(prob, shape_param1, shape_param2, nc_param);
            }

            return comp_inv_beta_ncRet;
        }

        public static double cdf_fdist_nc(double x, double df1, double df2, double nc)
        {
            double cdf_fdist_ncRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double p, q;
            if (df1 <= 0d | df2 <= 0d | nc < 0d | nc > 2d * nc_limit)
            {
                cdf_fdist_ncRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                cdf_fdist_ncRet = 0d;
            }
            else
            {
                p = df1 * x;
                q = df2 + p;
                p = p / q;
                q = df2 / q;
                df2 = df2 / 2d;
                df1 = df1 / 2d;
                nc = nc / 2d;
                if (nc == 0d & p <= q)
                {
                    cdf_fdist_ncRet = beta(p, df1, df2);
                }
                else if (nc == 0d)
                {
                    cdf_fdist_ncRet = compbeta(q, df2, df1);
                }
                else if (df1 < 1d | p * df2 <= q * (df1 + nc))
                {
                    cdf_fdist_ncRet = beta_nc1(p, q, df1, df2, nc);
                }
                else
                {
                    cdf_fdist_ncRet = 1d - comp_beta_nc1(p, q, df1, df2, nc);
                }
            }

            return cdf_fdist_ncRet;
        }

        public static double comp_cdf_fdist_nc(double x, double df1, double df2, double nc)
        {
            double comp_cdf_fdist_ncRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double p, q;
            if (df1 <= 0d | df2 <= 0d | nc < 0d | nc > 2d * nc_limit)
            {
                comp_cdf_fdist_ncRet = modConstant.gcInfinity;
            }
            else if (x <= 0d)
            {
                comp_cdf_fdist_ncRet = 1d;
            }
            else
            {
                p = df1 * x;
                q = df2 + p;
                p = p / q;
                q = df2 / q;
                df2 = df2 / 2d;
                df1 = df1 / 2d;
                nc = nc / 2d;
                if (nc == 0d & p <= q)
                {
                    comp_cdf_fdist_ncRet = compbeta(p, df1, df2);
                }
                else if (nc == 0d)
                {
                    comp_cdf_fdist_ncRet = beta(q, df2, df1);
                }
                else if (df1 < 1d | p * df2 >= q * (df1 + nc))
                {
                    comp_cdf_fdist_ncRet = comp_beta_nc1(p, q, df1, df2, nc);
                }
                else
                {
                    comp_cdf_fdist_ncRet = 1d - beta_nc1(p, q, df1, df2, nc);
                }
            }

            return comp_cdf_fdist_ncRet;
        }

        public static double inv_fdist_nc(double prob, double df1, double df2, double nc)
        {
            double inv_fdist_ncRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double temp;
            if (df1 <= 0d | df2 <= 0d | nc < 0d | nc > 2d * nc_limit | prob <= 0d | prob >= 1d)
            {
                inv_fdist_ncRet = modConstant.gcInfinity;
            }
            else
            {
                df1 = df1 / 2d;
                df2 = df2 / 2d;
                if (nc == 0d)
                {
                    temp = invbeta(df1, df2, prob);
                }
                else
                {
                    temp = inv_beta_nc1(prob, df1, df2, nc / 2d);
                }
                inv_fdist_ncRet = df2 * temp / (df1 * oneMinusP);
            }

            return inv_fdist_ncRet;
        }

        public static double comp_inv_fdist_nc(double prob, double df1, double df2, double nc)
        {
            double comp_inv_fdist_ncRet = default;
            df1 = Conversion.Fix(df1);
            df2 = Conversion.Fix(df2);
            double temp;
            if (df1 <= 0d | df2 <= 0d | nc < 0d | nc > 2d * nc_limit | prob <= 0d | prob >= 1d)
            {
                comp_inv_fdist_ncRet = modConstant.gcInfinity;
            }
            else
            {
                df1 = df1 / 2d;
                df2 = df2 / 2d;
                if (nc == 0d)
                {
                    temp = invcompbeta(df1, df2, prob);
                }
                else
                {
                    temp = comp_inv_beta_nc1(prob, df1, df2, nc / 2d);
                }
                comp_inv_fdist_ncRet = df2 * temp / (df1 * oneMinusP);
            }

            return comp_inv_fdist_ncRet;
        }

        private static double t_nc1(double t, double df, double nct)
        {
            double t_nc1Ret = default;
            // y is 1-x but held accurately to avoid possible cancellation errors
            double bb, aa, nc_dtemp;
            double r, W, p, n, q, V, s;
            double ptx, ptnc, term1, result1, result2, term2, qtnc, qtx;
            double y, b, a, x, nc;
            double save_result2, save_result1, phi;
            phi = cnormal(-Abs(nct));
            a = 0.5d;
            b = df / 2d;
            x = t * t;
            y = x + df;
            x = x / y;
            y = df / y;
            nc = nct * nct / 2d;
            aa = a - nc * x * (a + b);
            bb = x * nc - 1d - a;
            if (bb < 0d)
            {
                n = bb - Sqrt(Pow(bb, 2d) - 4d * aa);
                n = Conversion.Fix(2d * aa / n);
            }
            else
            {
                n = Conversion.Fix((bb + Sqrt(Pow(bb, 2d) - 4d * aa)) / 2d);
            }
            if (n < 0d)
            {
                n = 0d;
            }
            aa = n + a;
            bb = n + 0.5d;
            qtnc = poissonTerm(bb, nc, nc - bb);
            bb = n;
            ptnc = poissonTerm(bb, nc, nc - bb);
            ptx = b / (aa + b) * binomialTerm(aa, b, x, y, (aa + b) * x - aa); // I(x, aa, b) - I(x, aa+1, b)
            qtx = b / (aa + b + 0.5d) * binomialTerm(aa + 0.5d, b, x, y, (aa + b + 0.5d) * x - aa - 0.5d); // I(x, aa+1/2, b) - I(x, aa+3/2, b)
            s = (aa + b) * ptx;
            r = (aa + b + 0.5d) * qtx;
            aa = aa + 1d;
            bb = bb + 1d;
            p = nc / bb * ptnc;
            q = nc / (bb + 0.5d) * qtnc;
            nc_derivative = p * s + q * r;
            s = x / aa * s; // I(x, aa, b) - I(x, aa+1, b)
            r = x / (aa + 0.5d) * r; // I(x, aa+1/2, b) - I(x, aa+3/2, b)
            W = p;
            V = q;
            term1 = s * W;
            term2 = r * V;
            result1 = term1;
            result2 = term2;
            while (term1 + term2 > 0.000000000000001d * (result1 + result2) & p > 1E-16d * W | p * s > 1E-16d * nc_derivative)
            {
                s = (aa + b) * s;
                r = (aa + b + 0.5d) * r;
                aa = aa + 1d;
                bb = bb + 1d;
                p = nc / bb * p;
                q = nc / (bb + 0.5d) * q;
                nc_derivative = nc_derivative + p * s + q * r;
                s = x / aa * s; // I(x, aa, b) - I(x, aa+1, b)
                r = x / (aa + 0.5d) * r; // I(x, aa+1/2, b) - I(x, aa+3/2, b)
                W = W + p;
                V = V + q;
                term1 = s * W;
                term2 = r * V;
                result1 = result1 + term1;
                result2 = result2 + term2;
            }
            if (x > y)
            {
                s = compbeta(y, b, aa + 1d);
                r = compbeta(y, b, aa + 1.5d);
            }
            else
            {
                s = beta(x, aa + 1d, b);
                r = beta(x, aa + 1.5d, b);
            }
            save_result1 = result1 + s * W;
            save_result2 = result2 + r * V;

            nc_dtemp = 0d;
            aa = n + a;
            bb = n;
            p = ptnc;
            q = qtnc;
            s = ptx; // I(x, aa, b) - I(x, aa+1, b)
            r = qtx; // I(x, aa+1/2, b) - I(x, aa+3/2, b)
            if (x > y)
            {
                W = compbeta(y, b, aa); // I(x, aa, b)
                V = compbeta(y, b, aa + 0.5d); // I(x, aa+1/2, b)
            }
            else
            {
                W = beta(x, aa, b); // I(x, aa, b)
                V = beta(x, aa + 0.5d, b);
            } // I(x, aa+1/2, b)
            term1 = p * W;
            term2 = q * V;
            result1 = term1;
            result2 = term2;
            while (bb > 0d & (term1 + term2 > 0.000000000000001d * (result1 + result2) & s > 1E-16d * W | p * s > 1E-16d * nc_derivative))
            {
                s = aa / x * s;
                r = (aa + 0.5d) / x * r;
                nc_dtemp = nc_dtemp + p * s + q * r;
                p = bb / nc * p;
                q = (bb + 0.5d) / nc * q;
                aa = aa - 1d;
                bb = bb - 1d;
                if (bb == 0d)
                    aa = a;
                s = s / (aa + b); // I(x, aa, b) - I(x, aa+1, b)
                r = r / (aa + b + 0.5d); // I(x, aa+1/2, b) - I(x, aa+3/2, b)
                W = W + s; // I(x, aa, b)
                V = V + r; // I(x, aa+0.5, b)
                term1 = p * W;
                term2 = q * V;
                result1 = result1 + term1;
                result2 = result2 + term2;
            }
            nc_dtemp = x * nc_dtemp + p * aa * s + q * (aa + 0.5d) * r;
            p = cpoisson(bb - 1d, nc, nc - bb + 1d);
            q = cpoisson(bb - 0.5d, nc, nc - bb + 0.5d) - 2d * phi;
            result1 = save_result1 + result1 + p * W;
            result2 = save_result2 + result2 + q * V;
            if (t > 0d)
            {
                t_nc1Ret = phi + 0.5d * (result1 + result2);
                nc_derivative = (x * nc_derivative + nc_dtemp) / t;
            }
            else
            {
                t_nc1Ret = phi - 0.5d * (result1 - result2);
            }

            return t_nc1Ret;
        }

        private static double comp_t_nc1(double t, double df, double nct)
        {
            double comp_t_nc1Ret = default;
            // y is 1-x but held accurately to avoid possible cancellation errors
            double bb, aa, nc_dtemp;
            double r, W, p, n, q, V, s;
            double ptx, ptnc, term1, result1, result2, term2, qtnc, qtx;
            double y, b, a, x, nc;
            double save_result1, save_result2;
            a = 0.5d;
            b = df / 2d;
            x = t * t;
            y = x + df;
            x = x / y;
            y = df / y;
            nc = nct * nct / 2d;
            aa = a - nc * x * (a + b);
            bb = x * nc - 1d - a;
            if (bb < 0d)
            {
                n = bb - Sqrt(Pow(bb, 2d) - 4d * aa);
                n = Conversion.Fix(2d * aa / n);
            }
            else
            {
                n = Conversion.Fix((bb + Sqrt(Pow(bb, 2d) - 4d * aa)) / 2d);
            }
            if (n < 0d)
            {
                n = 0d;
            }
            aa = n + a;
            bb = n + 0.5d;
            qtnc = poissonTerm(bb, nc, nc - bb);
            bb = n;
            ptnc = poissonTerm(bb, nc, nc - bb);
            ptx = b / (aa + b) * binomialTerm(aa, b, x, y, (aa + b) * x - aa); // (1 - I(x, aa+1, b)) - (1 - I(x, aa, b))
            qtx = b / (aa + b + 0.5d) * binomialTerm(aa + 0.5d, b, x, y, (aa + b + 0.5d) * x - aa - 0.5d); // (1 - I(x, aa+3/2, b)) - (1 - I(x, aa+1/2, b))
            p = ptnc;
            q = qtnc;
            nc_derivative = 0d;
            s = ptx;
            r = qtx;
            if (x > y)
            {
                V = beta(y, b, aa + 0.5d); // 1 - I(x, aa+1/2, b)
                W = beta(y, b, aa); // 1 - I(x, aa, b)
            }
            else
            {
                V = compbeta(x, aa + 0.5d, b); // 1 - I(x, aa+1/2, b)
                W = compbeta(x, aa, b);
            } // 1 - I(x, aa, b)
            term1 = 0d;
            term2 = 0d;
            result1 = term1;
            result2 = term2;
            do
            {
                W = W + s; // 1 - I(x, aa, b)
                V = V + r; // 1 - I(x, aa+1/2, b)
                s = (aa + b) * s;
                r = (aa + b + 0.5d) * r;
                aa = aa + 1d;
                bb = bb + 1d;
                p = nc / bb * p;
                q = nc / (bb + 0.5d) * q;
                nc_derivative = nc_derivative + p * s + q * r;
                s = x / aa * s; // (1 - I(x, aa+1, b)) - (1 - I(x, aa, b))
                r = x / (aa + 0.5d) * r; // (1 - I(x, aa+3/2, b)) - (1 - I(x, aa+1/2, b))
                term1 = p * W;
                term2 = q * V;
                result1 = result1 + term1;
                result2 = result2 + term2;
            }
            while (term1 + term2 > 0.000000000000001d * (result1 + result2) & s > 1E-16d * W | p * s > 1E-16d * nc_derivative);
            p = comppoisson(bb, nc, nc - bb);
            bb = bb + 0.5d;
            q = comppoisson(bb, nc, nc - bb);
            save_result1 = result1 + p * W;
            save_result2 = result2 + q * V;
            nc_dtemp = 0d;
            aa = n + a;
            bb = n;
            p = ptnc;
            q = qtnc;
            r = qtx;
            s = ptx;
            W = p;
            V = q;
            term1 = 0d;
            term2 = 0d;
            result1 = term1;
            result2 = term2;
            while (bb > 0d & (term1 + term2 > 0.000000000000001d * (result1 + result2) & p > 1E-16d * W | p * s > 1E-16d * nc_derivative))
            {
                r = (aa + 0.5d) / x * r;
                s = aa / x * s;
                nc_dtemp = nc_dtemp + p * s + q * r;
                p = bb / nc * p;
                q = (bb + 0.5d) / nc * q;
                aa = aa - 1d;
                bb = bb - 1d;
                if (bb == 0d)
                    aa = a;
                r = r / (aa + b + 0.5d); // (1 - I(x, aa+3/2, b)) - (1 - I(x, aa+1/2, b))
                s = s / (aa + b); // (1 - I(x, aa + 1, b)) - (1 - I(x, aa, b))
                term1 = s * W;
                term2 = r * V;
                result1 = result1 + term1;
                result2 = result2 + term2;
                W = W + p;
                V = V + q;
            }
            nc_dtemp = x * nc_dtemp + p * aa * s + q * (aa + 0.5d) * r;
            if (x > y)
            {
                r = beta(y, b, aa + 0.5d);
                s = beta(y, b, aa);
            }
            else
            {
                r = compbeta(x, aa + 0.5d, b);
                s = compbeta(x, aa, b);
            }
            result1 = save_result1 + result1 + s * W;
            result2 = save_result2 + result2 + r * V;
            if (t > 0d)
            {
                comp_t_nc1Ret = 0.5d * (result1 + result2);
                nc_derivative = (x * nc_derivative + nc_dtemp) / t;
            }
            else
            {
                comp_t_nc1Ret = 1d - 0.5d * (result1 - result2);
            }

            return comp_t_nc1Ret;
        }

        private static double inv_t_nc1(double prob, double df, double nc)
        {
            double inv_t_nc1Ret = default;
            // Uses approximations in A&S 26.6.26 and 26.7.10 for to get initial estimate, the modified NR to improve it.
            double temp, pr, x, y, dif = default, nc_beta_param;
            double lox, hix, test;
            if (prob > 0.5d)
            {
                inv_t_nc1Ret = comp_inv_t_nc1(1d - prob, df, nc);
                return inv_t_nc1Ret;
            }
            nc_beta_param = Pow(nc, 2d) / 2d;
            lox = 0d;
            hix = 1E+308d;
            pr = Exp(-nc_beta_param);
            if (pr > prob)
            {
                if (2d * prob > pr)
                {
                    x = comp_inv_beta((pr - prob) / pr, 0.5d, df / 2d);
                }
                else
                {
                    x = inv_beta(prob / pr, 0.5d, df / 2d);
                }
                if (x == 0d)
                {
                    inv_t_nc1Ret = 0d;
                    return inv_t_nc1Ret;
                }
                else
                {
                    temp = oneMinusP;
                    y = inv_beta(prob, Pow(0.5d + nc_beta_param, 2d) / (0.5d + 2d * nc_beta_param), df / 2d);
                    oneMinusP = (0.5d + nc_beta_param) * oneMinusP / (0.5d + nc_beta_param * (1d + y));
                    if (temp > oneMinusP)
                    {
                        oneMinusP = temp;
                    }
                    else
                    {
                        x = (0.5d + 2d * nc_beta_param) * y / (0.5d + nc_beta_param * (1d + y));
                    }
                }
            }
            else
            {
                y = inv_beta(prob, Pow(0.5d + nc_beta_param, 2d) / (0.5d + 2d * nc_beta_param), df / 2d);
                x = (0.5d + 2d * nc_beta_param) * y / (0.5d + nc_beta_param * (1d + y));
                oneMinusP = (0.5d + nc_beta_param) * oneMinusP / (0.5d + nc_beta_param * (1d + y));
                if (oneMinusP <= df * 1E-308d) // Don't think we want this want a general terminate if too small and wanting to get smaller
                {
                    oneMinusP = df * 1E-308d;
                    pr = beta_nc1(x, oneMinusP, 0.5d, df / 2d, nc_beta_param);
                    if (pr < prob)
                    {
                        inv_t_nc1Ret = modConstant.gcInfinity;
                        oneMinusP = 0d;
                        return inv_t_nc1Ret;
                    }
                }
            }
            test = Sqrt(df * x / oneMinusP);
            do
            {
                pr = t_nc1(test, df, nc);
                if (pr < 3E-308d & nc_derivative == 0d)
                {
                    lox = test;
                    dif = dif / 2d;
                    test = test - dif;
                }
                else if (nc_derivative == 0d)
                {
                    hix = test;
                    dif = dif / 2d;
                    test = test - dif;
                }
                else
                {
                    if (pr < prob)
                    {
                        lox = test;
                    }
                    else
                    {
                        hix = test;
                    }
                    temp = (pr - prob) / prob;
                    if (Abs(temp) < 0.5d)
                    {
                        dif = -(pr / nc_derivative) * log0((pr - prob) / prob);
                    }
                    else
                    {
                        dif = -(pr / nc_derivative) * Log(pr / prob);
                    }
                    if (test + dif < lox)
                    {
                        dif = (lox - test) * 0.9d;
                    }
                    else if (test + dif > hix)
                    {
                        dif = (hix - test) * 0.9d;
                    }
                    test = test + dif;
                }
            }
            while (Abs(pr - prob) > prob * 0.00000000000001d & Abs(dif) > test * 0.0000000001d);
            inv_t_nc1Ret = test;
            return inv_t_nc1Ret;
        }

        private static double comp_inv_t_nc1(double prob, double df, double nc)
        {
            double comp_inv_t_nc1Ret = default;
            // Uses approximations in A&S 26.6.26 and 26.7.10 for to get initial estimate, the modified NR to improve it.
            double temp, pr, x, y, dif, nc_beta_param;
            double lox, hix, test;
            if (prob > 0.5d)
            {
                comp_inv_t_nc1Ret = inv_t_nc1(1d - prob, df, nc);
                return comp_inv_t_nc1Ret;
            }
            nc_beta_param = Pow(nc, 2d) / 2d;
            lox = 0d;
            hix = 1E+308d;
            pr = Exp(-nc_beta_param);
            if (pr > prob)
            {
                if (2d * prob > pr)
                {
                    x = inv_beta((pr - prob) / pr, 0.5d, df / 2d);
                }
                else
                {
                    x = comp_inv_beta(prob / pr, 0.5d, df / 2d);
                }
                if (oneMinusP == 0d)
                {
                    oneMinusP = 1E-308d;
                    pr = comp_beta_nc1(x, oneMinusP, 0.5d, df / 2d, nc_beta_param);
                    if (pr > prob)
                    {
                        comp_inv_t_nc1Ret = modConstant.gcInfinity;
                        oneMinusP = 0d;
                        return comp_inv_t_nc1Ret;
                    }
                }
                else
                {
                    temp = oneMinusP;
                    y = comp_inv_beta(prob, Pow(0.5d + nc_beta_param, 2d) / (0.5d + 2d * nc_beta_param), df / 2d);
                    oneMinusP = (0.5d + nc_beta_param) * oneMinusP / (0.5d + nc_beta_param * (1d + y));
                    if (temp < oneMinusP)
                    {
                        oneMinusP = temp;
                    }
                    else
                    {
                        x = (0.5d + 2d * nc_beta_param) * y / (0.5d + nc_beta_param * (1d + y));
                    }
                    if (oneMinusP <= df * 1E-308d)
                    {
                        oneMinusP = df * 1E-308d;
                        pr = comp_beta_nc1(x, oneMinusP, 0.5d, df / 2d, nc_beta_param);
                        if (pr > prob)
                        {
                            comp_inv_t_nc1Ret = modConstant.gcInfinity;
                            oneMinusP = 0d;
                            return comp_inv_t_nc1Ret;
                        }
                    }
                }
            }
            else
            {
                y = comp_inv_beta(prob, Pow(0.5d + nc_beta_param, 2d) / (0.5d + 2d * nc_beta_param), df / 2d);
                x = (0.5d + 2d * nc_beta_param) * y / (0.5d + nc_beta_param * (1d + y));
                oneMinusP = (0.5d + nc_beta_param) * oneMinusP / (0.5d + nc_beta_param * (1d + y));
                if (oneMinusP <= df * 1E-308d)
                {
                    oneMinusP = df * 1E-308d;
                    pr = comp_beta_nc1(x, oneMinusP, 0.5d, df / 2d, nc_beta_param);
                    if (pr > prob)
                    {
                        comp_inv_t_nc1Ret = modConstant.gcInfinity;
                        oneMinusP = 0d;
                        return comp_inv_t_nc1Ret;
                    }
                }
            }
            test = Sqrt(df * x / oneMinusP);
            dif = test;
            do
            {
                pr = comp_t_nc1(test, df, nc);
                if (pr < 3E-308d & nc_derivative == 0d)
                {
                    hix = test;
                    dif = dif / 2d;
                    test = test - dif;
                }
                else if (nc_derivative == 0d)
                {
                    lox = test;
                    dif = dif / 2d;
                    test = test - dif;
                }
                else
                {
                    if (pr < prob)
                    {
                        hix = test;
                    }
                    else
                    {
                        lox = test;
                    }
                    temp = (pr - prob) / prob;
                    if (Abs(temp) < 0.5d)
                    {
                        dif = pr / nc_derivative * log0((pr - prob) / prob);
                    }
                    else
                    {
                        dif = pr / nc_derivative * Log(pr / prob);
                    }
                    if (test + dif < lox)
                    {
                        dif = (lox - test) * 0.9d;
                    }
                    else if (test + dif > hix)
                    {
                        dif = (hix - test) * 0.9d;
                    }
                    test = test + dif;
                }
            }
            while (Abs(pr - prob) > prob * 0.00000000000001d & Abs(dif) > test * 0.0000000001d);
            comp_inv_t_nc1Ret = test;
            return comp_inv_t_nc1Ret;
        }

        public static double cdf_t_nc(double x, double df, double nc_param)
        {
            double cdf_t_ncRet = default;
            // // Calculate 1-cdf of noncentral t
            // // Deliberately set not to calculate for x < 0 or nc_param < 0 as the algorith used is prone to cancellation error in these circumstances.
            // // The user can access t_nc1,comp_t_nc1 directly and check on the accuracy of the results, if required
            if (df < 0d | nc_param < 0d | nc_param > Sqrt(2d * nc_limit))
            {
                cdf_t_ncRet = modConstant.gcInfinity;
            }
            else if (x < 0d | x > 1E+154d)
            {
                cdf_t_ncRet = modConstant.gcInfinity;
            }
            else if (nc_param == 0d)
            {
                cdf_t_ncRet = tdist(x, df);
            }
            else if (x < 1d | x <= nc_param)
            {
                cdf_t_ncRet = t_nc1(x, df, nc_param);
            }
            else
            {
                cdf_t_ncRet = 1d - comp_t_nc1(x, df, nc_param);
            }

            return cdf_t_ncRet;
        }

        public static double comp_cdf_t_nc(double x, double df, double nc_param)
        {
            double comp_cdf_t_ncRet = default;
            // // Calculate 1-cdf of noncentral t
            // // Deliberately set not to calculate for x < 0 or nc_param < 0 as the algorith used is prone to cancellation error in these circumstances.
            // // The user can access t_nc1,comp_t_nc1 directly and check on the accuracy of the results, if required
            if (df < 0d | nc_param < 0d | nc_param > Sqrt(2d * nc_limit))
            {
                comp_cdf_t_ncRet = modConstant.gcInfinity;
            }
            else if (x < 0d | x > 1E+154d)
            {
                comp_cdf_t_ncRet = modConstant.gcInfinity;
            }
            else if (nc_param == 0d)
            {
                comp_cdf_t_ncRet = tdist(-x, df);
            }
            else if (x < 1d | x >= nc_param)
            {
                comp_cdf_t_ncRet = comp_t_nc1(x, df, nc_param);
            }
            else
            {
                comp_cdf_t_ncRet = 1d - t_nc1(x, df, nc_param);
            }

            return comp_cdf_t_ncRet;
        }

        public static double inv_t_nc(double prob, double df, double nc_param)
        {
            double inv_t_ncRet = default;
            if (df <= 0d | nc_param < 0d | nc_param > Sqrt(2d * nc_limit))
            {
                inv_t_ncRet = modConstant.gcInfinity;
            }
            else if (prob <= cnormal(-nc_param) | prob >= 1d)
            {
                inv_t_ncRet = modConstant.gcInfinity;
            }
            else
            {
                inv_t_ncRet = inv_t_nc1(prob, df, nc_param);
            }

            return inv_t_ncRet;
        }

        public static double comp_inv_t_nc(double prob, double df, double nc_param)
        {
            double comp_inv_t_ncRet = default;
            if (df <= 0d | nc_param < 0d | nc_param > Sqrt(2d * nc_limit))
            {
                comp_inv_t_ncRet = modConstant.gcInfinity;
            }
            else if (prob <= 0d | prob >= cnormal(nc_param))
            {
                comp_inv_t_ncRet = modConstant.gcInfinity;
            }
            else
            {
                comp_inv_t_ncRet = comp_inv_t_nc1(prob, df, nc_param);
            }

            return comp_inv_t_ncRet;
        }

        public static double pdf_GammaPoisson(ref double i, ref double gamma_shape, ref double gamma_scale)
        {
            double pdf_GammaPoissonRet = default;
            double p, q;
            p = gamma_scale / (1d + gamma_scale);
            q = 1d / (1d + gamma_scale);
            i = Conversion.Fix(i);
            if (gamma_shape < 0d | gamma_scale < 0d)
            {
                pdf_GammaPoissonRet = modConstant.gcInfinity;
            }
            else if (gamma_shape + i > 0d)
            {
                pdf_GammaPoissonRet = gamma_shape / (gamma_shape + i) * binomialTerm(i, gamma_shape, q, p, gamma_shape - (gamma_shape + i) * p);
            }
            else if (i != 0d)
            {
                pdf_GammaPoissonRet = 0d;
            }
            else
            {
                pdf_GammaPoissonRet = 1d;
            }

            return pdf_GammaPoissonRet;
        }

        public static double cdf_GammaPoisson(ref double i, ref double gamma_shape, ref double gamma_scale)
        {
            double cdf_GammaPoissonRet = default;
            double p, q;
            p = gamma_scale / (1d + gamma_scale);
            q = 1d / (1d + gamma_scale);
            i = Conversion.Fix(i);
            if (gamma_shape < 0d | gamma_scale < 0d)
            {
                cdf_GammaPoissonRet = modConstant.gcInfinity;
            }
            else if (p <= q)
            {
                cdf_GammaPoissonRet = beta(p, gamma_shape, i + 1d);
            }
            else
            {
                cdf_GammaPoissonRet = compbeta(q, i + 1d, gamma_shape);
            }

            return cdf_GammaPoissonRet;
        }

        public static double comp_cdf_GammaPoisson(ref double i, ref double gamma_shape, ref double gamma_scale)
        {
            double comp_cdf_GammaPoissonRet = default;
            double p, q;
            p = gamma_scale / (1d + gamma_scale);
            q = 1d / (1d + gamma_scale);
            i = Conversion.Fix(i);
            if (gamma_shape < 0d | gamma_scale < 0d)
            {
                comp_cdf_GammaPoissonRet = modConstant.gcInfinity;
            }
            else if (p <= q)
            {
                comp_cdf_GammaPoissonRet = compbeta(p, gamma_shape, i + 1d);
            }
            else
            {
                comp_cdf_GammaPoissonRet = beta(q, i + 1d, gamma_shape);
            }

            return comp_cdf_GammaPoissonRet;
        }

        public static double crit_GammaPoisson(ref double gamma_shape, ref double gamma_scale, ref double crit_prob)
        {
            double crit_GammaPoissonRet = default;
            double p, q;
            p = gamma_scale / (1d + gamma_scale);
            q = 1d / (1d + gamma_scale);
            if (gamma_shape < 0d | gamma_scale < 0d)
            {
                crit_GammaPoissonRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_GammaPoissonRet = modConstant.gcInfinity;
            }
            else
            {
                crit_GammaPoissonRet = critnegbinom(gamma_shape, p, q, crit_prob);
            }

            return crit_GammaPoissonRet;
        }

        public static double comp_crit_GammaPoisson(ref double gamma_shape, ref double gamma_scale, ref double crit_prob)
        {
            double comp_crit_GammaPoissonRet = default;
            double p, q;
            p = gamma_scale / (1d + gamma_scale);
            q = 1d / (1d + gamma_scale);
            if (gamma_shape < 0d | gamma_scale < 0d)
            {
                comp_crit_GammaPoissonRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_GammaPoissonRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_GammaPoissonRet = critcompnegbinom(gamma_shape, p, q, crit_prob);
            }

            return comp_crit_GammaPoissonRet;
        }

        public static double PBB(double i, double ssmi, double beta_shape1, double beta_shape2)
        {
            double PBBRet = default;
            PBBRet = beta_shape1 / (i + beta_shape1) * (beta_shape2 / (beta_shape1 + beta_shape2)) * ((i + ssmi + beta_shape1 + beta_shape2) / (ssmi + beta_shape2)) * hypergeometricTerm(i, ssmi, beta_shape1, beta_shape2);
            return PBBRet;
        }

        public static double pdf_BetaNegativeBinomial(double i, double r, double beta_shape1, double beta_shape2)
        {
            double pdf_BetaNegativeBinomialRet = default;
            i = Conversion.Fix(i);
            if (r <= 0d | beta_shape1 <= 0d | beta_shape2 <= 0d)
            {
                pdf_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                pdf_BetaNegativeBinomialRet = beta_shape2 / (beta_shape1 + beta_shape2) * (r / (beta_shape1 + r)) * beta_shape1 * (i + beta_shape1 + r + beta_shape2) / ((i + r) * (i + beta_shape2)) * hypergeometricTerm(i, r, beta_shape2, beta_shape1);
            }

            return pdf_BetaNegativeBinomialRet;
        }

        public static double CBNB0(double i, double r, double beta_shape1, double beta_shape2, ref double toBeAdded)
        {
            double CBNB0Ret = default;
            double other, mrb2, temp;
            if (r < 2d | beta_shape2 < 2d)
            {
                // Assumption here that i is integral or greater than 4.
                mrb2 = Max(r, beta_shape2);
                other = Min(r, beta_shape2);
                CBNB0Ret = PBB(i, other, mrb2, beta_shape1);
                if (i == 0d)
                    return CBNB0Ret;
                CBNB0Ret = CBNB0Ret * (1d + i * (other + beta_shape1) / ((i - 1d + mrb2) * (other + 1d)));
                if (i == 1d)
                    return CBNB0Ret;
                i = i - 2d;
                other = other + 2d;
                temp = PBB(i, mrb2, other, beta_shape1);
                if (i == 0d)
                {
                    CBNB0Ret = CBNB0Ret + temp;
                    return CBNB0Ret;
                }
                CBNB0Ret = CBNB0Ret + temp * (1d + i * (mrb2 + beta_shape1) / ((i - 1d + other) * (mrb2 + 1d)));
                if (i == 1d)
                    return CBNB0Ret;
                i = i - 2d;
                mrb2 = mrb2 + 2d;
                CBNB0Ret = CBNB0Ret + CBNB0(i, mrb2, beta_shape1, other, ref CBNB0Ret);
            }
            else if (r >= 1d & beta_shape2 >= 1d & beta_shape1 < 1d)
            {
                mrb2 = Max(r, beta_shape2);
                other = Min(r, beta_shape2);
                CBNB0Ret = hypergeometric(i, mrb2 - 1d, other, beta_shape1, false);
                if (hswap)
                {
                    temp = PBB(mrb2 - 1d, beta_shape1, i + 1d, other);
                    if (toBeAdded + (CBNB0Ret - temp) < 0.1d * (toBeAdded + (CBNB0Ret + temp)))
                    {
                        CBNB0Ret = CBNB2(i, mrb2, beta_shape1, other);
                    }
                    else
                    {
                        CBNB0Ret = CBNB0Ret - temp;
                    }
                }
                else if (ha1 < -0.9d * beta_shape1 / (beta_shape1 + other))
                {
                    CBNB0Ret = modConstant.gcInfinity;
                }
                else
                {
                    CBNB0Ret = hprob * (beta_shape1 / (beta_shape1 + other) + ha1);
                }
            }
            else
            {
                CBNB0Ret = hypergeometric(i, r, beta_shape2, beta_shape1 - 1d, false);
            }

            return CBNB0Ret;
        }

        public static double CBNB2(double i, double r, double beta_shape1, double beta_shape2)
        {
            double CBNB2Ret = default;
            double d_count, d1, bs2, j, ss, temp, d2, pbbval;
            // In general may be a good idea to take Min(i, beta_shape1) down to just above 0 and then work on Max(i, beta_shape1)
            ss = Min(r, beta_shape2);
            bs2 = Max(r, beta_shape2);
            r = ss;
            beta_shape2 = bs2;
            d1 = (i + 0.5d) * (beta_shape1 + 0.5d) - (r - 0.5d) * (beta_shape2 - 0.5d);
            if (d1 < 0d)
            {
                CBNB2Ret = cdf_BetaNegativeBinomial(i, ss, beta_shape1, bs2);
                return CBNB2Ret;
            }
            d1 = Conversion.Fix(d1 / (bs2 + beta_shape1)) + 1d;
            if (ss + d1 > bs2)
                d1 = Conversion.Fix(bs2 - ss);
            ss = ss + d1;
            j = i - d1;
            d2 = (j + 0.5d) * (beta_shape1 + 0.5d) - (ss - 0.5d) * (bs2 - 0.5d);
            if (d2 < 0d)
            {
                d2 = 2d;
            }
            else
            {
                // Could make this smaller
                d2 = Conversion.Fix(Sqrt(d2)) + 2d;
            }
            if (2d * d2 > i)
            {
                d2 = Conversion.Fix(i / 2d);
            }
            pbbval = PBB(i, r, beta_shape2, beta_shape1);
            ss = ss + d2;
            bs2 = bs2 + d2;
            j = j - 2d * d2;
            double argtoBeAdded = 0d;
            CBNB2Ret = CBNB0(j, ss, beta_shape1, bs2, ref argtoBeAdded);
            temp = 1d;
            d_count = d2 - 2d;
            j = j + 1d;
            while (d_count >= 0d)
            {
                j = j + 1d;
                bs2 = beta_shape2 + d_count;
                d_count = d_count - 1d;
                temp = 1d + j * (bs2 + beta_shape1) / ((j + ss - 1d) * (bs2 + 1d)) * temp;
            }
            j = i - d2 - d1;
            temp = ss * (j + bs2) / (bs2 * (j + ss)) * temp;
            d_count = d1 + d2 - 1d;
            while (d_count >= 0d)
            {
                j = j + 1d;
                ss = r + d_count;
                d_count = d_count - 1d;
                temp = 1d + j * (ss + beta_shape1) / ((j + bs2 - 1d) * (ss + 1d)) * temp;
            }
            CBNB2Ret = CBNB2Ret + temp * pbbval;
            return CBNB2Ret;
        }

        public static double cdf_BetaNegativeBinomial(double i, double r, double beta_shape1, double beta_shape2)
        {
            double cdf_BetaNegativeBinomialRet = default;
            i = Conversion.Fix(i);
            if (r <= 0d | beta_shape1 <= 0d | beta_shape2 <= 0d)
            {
                cdf_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                double argtoBeAdded = 0d;
                cdf_BetaNegativeBinomialRet = CBNB0(i, r, beta_shape1, beta_shape2, ref argtoBeAdded);
            }

            return cdf_BetaNegativeBinomialRet;
        }

        public static double comp_cdf_BetaNegativeBinomial(double i, double r, double beta_shape1, double beta_shape2)
        {
            double comp_cdf_BetaNegativeBinomialRet = default;
            double temp, mrb2, other, ctemp;
            i = Conversion.Fix(i);
            mrb2 = Max(r, beta_shape2);
            other = Min(r, beta_shape2);
            if (other <= 0d | beta_shape1 <= 0d)
            {
                comp_cdf_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else if (mrb2 > 100d)
            {
                double argtoBeAdded = 0d;
                comp_cdf_BetaNegativeBinomialRet = CBNB0(mrb2 - 1d, i + 1d, other, beta_shape1, ref argtoBeAdded);
            }
            else if (other < 1d | beta_shape1 < 1d)
            {
                if (i + beta_shape1 < 60d)
                {
                    i = i + 1d;
                    temp = pdf_BetaNegativeBinomial(i, r, beta_shape1, beta_shape2);
                    ctemp = temp;
                    while (i + beta_shape1 < 60d)
                    {
                        temp = temp * (i + r) * (i + beta_shape2) / ((i + 1d) * (i + beta_shape1 + r + beta_shape2));
                        ctemp = ctemp + temp;
                        i = i + 1d;
                    }
                }
                else
                {
                    ctemp = 0d;
                }
                if (other >= 1d)
                {
                    comp_cdf_BetaNegativeBinomialRet = hypergeometric(mrb2, i, beta_shape1, other - 1d, false);
                }
                else
                {
                    comp_cdf_BetaNegativeBinomialRet = hypergeometric(mrb2, i, beta_shape1, -other, false);
                }
                if (hswap)
                {
                    temp = PBB(i, mrb2, other, beta_shape1); // N.B. subtraction of PBB term can be done exactly from hypergeometric one if hswap false
                    if (temp > 0.9d * comp_cdf_BetaNegativeBinomialRet)
                    {
                        comp_cdf_BetaNegativeBinomialRet = modConstant.gcInfinity;
                    }
                    else
                    {
                        comp_cdf_BetaNegativeBinomialRet = comp_cdf_BetaNegativeBinomialRet - temp + ctemp;
                    }
                }
                else if (ha1 < -0.9d * mrb2 / (beta_shape1 + mrb2))
                {
                    comp_cdf_BetaNegativeBinomialRet = modConstant.gcInfinity;
                }
                else
                {
                    comp_cdf_BetaNegativeBinomialRet = hprob * (mrb2 / (beta_shape1 + mrb2) + ha1) + ctemp;
                }
            }
            else
            {
                comp_cdf_BetaNegativeBinomialRet = hypergeometric(i, r, beta_shape2, beta_shape1 - 1d, true);
            }

            return comp_cdf_BetaNegativeBinomialRet;
        }

        private static double critbetanegbinomial(double a, double b, double r, double cprob)
        {
            double critbetanegbinomialRet = default;
            // //i such that Pr(betanegbinomial(i,r,a,b)) >= cprob and  Pr(betanegbinomial(i-1,r,a,b)) < cprob
            if (cprob > 0.5d)
            {
                critbetanegbinomialRet = critcompbetanegbinomial(a, b, r, 1d - cprob);
                return critbetanegbinomialRet;
            }
            double tpr, pr;
            double temp, i, temp2;
            if (b > r)
            {
                i = b;
                b = r;
                r = i;
            }
            if (a < 10d | b < 10d)
            {
                if (r < a & a < 1d)
                {
                    pr = cprob * a / r;
                }
                else
                {
                    pr = cprob;
                }
                i = invcompbeta(a, b, pr);
            }
            else
            {
                pr = r / (r + a + b - 1d);
                i = invcompbeta(a * pr, b * pr, cprob);
            }
            if (i == 0d)
            {
                i = max_crit / 2d;
            }
            else
            {
                i = r * (oneMinusP / i);
                if (i >= max_crit)
                {
                    i = max_crit - 1d;
                }
            }
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                i = Round(i, 0);
                if (i >= max_crit)
                {
                    critbetanegbinomialRet = modConstant.gcInfinity;
                    return critbetanegbinomialRet;
                }
                double argtoBeAdded = 0d;
                pr = CBNB0(i, r, a, b, ref argtoBeAdded);
                tpr = 0d;
                if (pr > cprob * (1d + cfSmall))
                {
                    if (i == 0d)
                    {
                        critbetanegbinomialRet = 0d;
                        return critbetanegbinomialRet;
                    }
                    tpr = pdf_BetaNegativeBinomial(i, r, a, b);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        tpr = tpr * ((i + 1d) * (i + a + r + b) / ((i + r) * (i + b)));
                        i = i - 1d;
                        while (tpr > cprob)
                        {
                            tpr = tpr * ((i + 1d) * (i + a + r + b) / ((i + r) * (i + b)));
                            i = i - 1d;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            critbetanegbinomialRet = i;
                            return critbetanegbinomialRet;
                        }
                        i = i - 1d;
                        if (i == 0d)
                        {
                            critbetanegbinomialRet = 0d;
                            return critbetanegbinomialRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            if (temp > i)
                            {
                                i = i / 10d;
                            }
                            else
                            {
                                i = i - temp;
                                temp2 = pdf_BetaNegativeBinomial(i, r, a, b);
                                i = i - temp * (tpr - temp2) / (2d * temp2);
                            }
                        }
                        else
                        {
                            tpr = tpr * ((i + 1d) * (i + a + r + b) / ((i + r) * (i + b)));
                            pr = pr - tpr;
                            if (pr < cprob)
                            {
                                critbetanegbinomialRet = i;
                                return critbetanegbinomialRet;
                            }
                            i = i - 1d;
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr >= cprob)
                                {
                                    tpr = tpr * ((i + 1d) * (i + a + r + b) / ((i + r) * (i + b)));
                                    pr = pr - tpr;
                                    i = i - 1d;
                                }
                                critbetanegbinomialRet = i + 1d;
                                return critbetanegbinomialRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + 1d) * (i + a + r + b) / ((i + r) * (i + b))), 0);
                                i = i - temp;
                                temp2 = pdf_BetaNegativeBinomial(i, r, a, b);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1d) * (i + a + r + b) / ((i + r) * (i + b)));
                                    i = i - temp;
                                }
                            }
                        }
                    }
                }
                else if ((1d + cfSmall) * pr < cprob)
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        tpr = pdf_BetaNegativeBinomial(i, r, a, b);
                        pr = pr + tpr;
                    }
                    temp = (cprob - pr) / tpr;
                    if (temp <= 0d)
                    {
                        critbetanegbinomialRet = i;
                        return critbetanegbinomialRet;
                    }
                    else if (temp < 10d)
                    {
                        while (pr < cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((i + r - 1d) * (i + b - 1d) / (i * (i + a + r + b - 1d)));
                            pr = pr + tpr;
                        }
                        critbetanegbinomialRet = i;
                        return critbetanegbinomialRet;
                    }
                    else if (i + temp > max_crit)
                    {
                        critbetanegbinomialRet = modConstant.gcInfinity;
                        return critbetanegbinomialRet;
                    }
                    else
                    {
                        i = i + temp;
                        temp2 = pdf_BetaNegativeBinomial(i, r, a, b);
                        if (temp2 > 0d)
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                    }
                }
                else
                {
                    critbetanegbinomialRet = i;
                    return critbetanegbinomialRet;
                }
            }
        }

        private static double critcompbetanegbinomial(double a, double b, double r, double cprob)
        {
            double critcompbetanegbinomialRet = default;
            // //i such that 1-Pr(betanegbinomial(i,r,a,b)) < cprob and  1-Pr(betanegbinomial(i-1,r,a,b)) >= cprob
            if (cprob > 0.5d)
            {
                critcompbetanegbinomialRet = critbetanegbinomial(a, b, r, 1d - cprob);
                return critcompbetanegbinomialRet;
            }
            double tpr, pr;
            double temp, i, temp2;
            if (b > r)
            {
                i = b;
                b = r;
                r = i;
            }
            if (a < 10d | b < 10d)
            {
                if (r < a & a < 1d)
                {
                    pr = cprob * a / r;
                }
                else
                {
                    pr = cprob;
                }
                i = invbeta(a, b, pr);
            }
            else
            {
                pr = r / (r + a + b - 1d);
                i = invbeta(a * pr, b * pr, cprob);
            }
            if (i == 0d)
            {
                i = max_crit / 2d;
            }
            else
            {
                i = r * (oneMinusP / i);
                if (i >= max_crit)
                {
                    i = max_crit - 1d;
                }
            }
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                i = Round(i, 0);
                if (i >= max_crit)
                {
                    critcompbetanegbinomialRet = modConstant.gcInfinity;
                    return critcompbetanegbinomialRet;
                }
                pr = comp_cdf_BetaNegativeBinomial(i, r, a, b);
                tpr = 0d;
                if (pr > cprob * (1d + cfSmall))
                {
                    i = i + 1d;
                    tpr = pdf_BetaNegativeBinomial(i, r, a, b);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((i + r - 1d) * (i + b - 1d) / (i * (i + a + r + b - 1d)));
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            critcompbetanegbinomialRet = i;
                            return critcompbetanegbinomialRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            temp2 = pdf_BetaNegativeBinomial(i, r, a, b);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            i = i + 1d;
                            tpr = tpr * ((i + r - 1d) * (i + b - 1d) / (i * (i + a + r + b - 1d)));
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                critcompbetanegbinomialRet = i;
                                return critcompbetanegbinomialRet;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * ((i + r - 1d) * (i + b - 1d) / (i * (i + a + r + b - 1d)));
                                    pr = pr - tpr;
                                }
                                critcompbetanegbinomialRet = i;
                                return critcompbetanegbinomialRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + r - 1d) * (i + b - 1d) / (i * (i + a + r + b - 1d))), 0);
                                i = i + temp;
                                temp2 = pdf_BetaNegativeBinomial(i, r, a, b);
                                if (temp2 > nearly_zero)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + r - 1d) * (i + b - 1d) / (i * (i + a + r + b - 1d)));
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else if ((1d + cfSmall) * pr < cprob)
                {
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        tpr = pdf_BetaNegativeBinomial(i, r, a, b);
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    temp = (cprob - pr) / tpr;
                    if (temp <= 0d)
                    {
                        critcompbetanegbinomialRet = i + 1d;
                        return critcompbetanegbinomialRet;
                    }
                    else if (temp < 100d | i < 1000d)
                    {
                        while (pr <= cprob)
                        {
                            tpr = tpr * ((i + 1d) * (i + a + r + b) / ((i + r) * (i + b)));
                            pr = pr + tpr;
                            i = i - 1d;
                        }
                        critcompbetanegbinomialRet = i + 1d;
                        return critcompbetanegbinomialRet;
                    }
                    else if (temp > i)
                    {
                        i = i / 10d;
                    }
                    else
                    {
                        i = i - temp;
                        temp2 = pdf_BetaNegativeBinomial(i, r, a, b);
                        if (temp2 > 0d)
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                    }
                }
                else
                {
                    critcompbetanegbinomialRet = i;
                    return critcompbetanegbinomialRet;
                }
            }
        }

        public static double crit_BetaNegativeBinomial(double r, double beta_shape1, double beta_shape2, double crit_prob)
        {
            double crit_BetaNegativeBinomialRet = default;
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | r <= 0d)
            {
                crit_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                crit_BetaNegativeBinomialRet = critbetanegbinomial(beta_shape1, beta_shape2, r, crit_prob);
            }

            return crit_BetaNegativeBinomialRet;
        }


        public static double comp_crit_BetaNegativeBinomial(double r, double beta_shape1, double beta_shape2, double crit_prob)
        {
            double comp_crit_BetaNegativeBinomialRet = default;
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | r <= 0d)
            {
                comp_crit_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_BetaNegativeBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_BetaNegativeBinomialRet = critcompbetanegbinomial(beta_shape1, beta_shape2, r, crit_prob);
            }

            return comp_crit_BetaNegativeBinomialRet;
        }

        public static double pdf_BetaBinomial(double i, double sample_size, double beta_shape1, double beta_shape2)
        {
            double pdf_BetaBinomialRet = default;
            i = Conversion.Fix(i);
            sample_size = Conversion.Fix(sample_size);
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | sample_size <= 0d)
            {
                pdf_BetaBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                pdf_BetaBinomialRet = beta_shape1 / (i + beta_shape1) * (beta_shape2 / (beta_shape1 + beta_shape2)) * ((sample_size + beta_shape1 + beta_shape2) / (sample_size - i + beta_shape2)) * hypergeometricTerm(i, sample_size - i, beta_shape1, beta_shape2);
            }

            return pdf_BetaBinomialRet;
        }

        public static double cdf_BetaBinomial(double i, double sample_size, double beta_shape1, double beta_shape2)
        {
            double cdf_BetaBinomialRet = default;
            i = Conversion.Fix(i);
            sample_size = Conversion.Fix(sample_size);
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | sample_size <= 0d)
            {
                cdf_BetaBinomialRet = modConstant.gcInfinity;
            }
            else if (i < 0d)
            {
                cdf_BetaBinomialRet = 0d;
            }
            else if (i >= sample_size)
            {
                cdf_BetaBinomialRet = 1d;
            }
            else
            {
                cdf_BetaBinomialRet = cdf_BetaNegativeBinomial(i, sample_size - i, beta_shape2, beta_shape1);
            }

            return cdf_BetaBinomialRet;
        }

        public static double comp_cdf_BetaBinomial(double i, double sample_size, double beta_shape1, double beta_shape2)
        {
            double comp_cdf_BetaBinomialRet = default;
            i = Conversion.Fix(i);
            sample_size = Conversion.Fix(sample_size);
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | sample_size <= 0d)
            {
                comp_cdf_BetaBinomialRet = modConstant.gcInfinity;
            }
            else if (i < 0d)
            {
                comp_cdf_BetaBinomialRet = 1d;
            }
            else if (i >= sample_size)
            {
                comp_cdf_BetaBinomialRet = 0d;
            }
            else
            {
                comp_cdf_BetaBinomialRet = cdf_BetaNegativeBinomial(sample_size - i - 1d, i + 1d, beta_shape1, beta_shape2);
            }

            return comp_cdf_BetaBinomialRet;
        }


        private static double critbetabinomial(double a, double b, double ss, double cprob)
        {
            double critbetabinomialRet = default;
            // //i such that Pr(betabinomial(i,ss,a,b)) >= cprob and  Pr(betabinomial(i-1,ss,a,b)) < cprob
            if (cprob > 0.5d)
            {
                critbetabinomialRet = critcompbetabinomial(a, b, ss, 1d - cprob);
                return critbetabinomialRet;
            }
            double tpr, pr;
            double temp, i, temp2;
            if (a + b < 1d)
            {
                i = invbeta(a, b, cprob) * ss;
            }
            else
            {
                pr = ss / (ss + a + b - 1d);
                i = invbeta(a * pr, b * pr, cprob) * ss;
            }
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                else if (i > ss)
                {
                    i = ss;
                }
                i = Round(i, 0);
                if (i >= max_discrete)
                {
                    critbetabinomialRet = i;
                    return critbetabinomialRet;
                }
                pr = cdf_BetaBinomial(i, ss, a, b);
                tpr = 0d;
                if (pr >= cprob * (1d + cfSmall))
                {
                    if (i == 0d)
                    {
                        critbetabinomialRet = 0d;
                        return critbetabinomialRet;
                    }
                    tpr = pdf_BetaBinomial(i, ss, a, b);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        tpr = tpr * ((i + 1d) * (ss + b - i - 1d)) / ((a + i) * (ss - i));
                        i = i - 1d;
                        while (tpr > cprob)
                        {
                            tpr = tpr * ((i + 1d) * (ss + b - i - 1d)) / ((a + i) * (ss - i));
                            i = i - 1d;
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr < cprob)
                        {
                            critbetabinomialRet = i;
                            return critbetabinomialRet;
                        }
                        i = i - 1d;
                        if (i == 0d)
                        {
                            critbetabinomialRet = 0d;
                            return critbetabinomialRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i - temp;
                            temp2 = pdf_BetaBinomial(i, ss, a, b);
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            tpr = tpr * ((i + 1d) * (ss + b - i - 1d)) / ((a + i) * (ss - i));
                            pr = pr - tpr;
                            if (pr < cprob)
                            {
                                critbetabinomialRet = i;
                                return critbetabinomialRet;
                            }
                            i = i - 1d;
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr >= cprob)
                                {
                                    tpr = tpr * ((i + 1d) * (ss + b - i - 1d)) / ((a + i) * (ss - i));
                                    pr = pr - tpr;
                                    i = i - 1d;
                                }
                                critbetabinomialRet = i + 1d;
                                return critbetabinomialRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((i + 1d) * (ss + b - i - 1d) / ((a + i) * (ss - i))), 0);
                                i = i - temp;
                                temp2 = pdf_BetaBinomial(i, ss, a, b);
                                if (temp2 > 9.99999983659714E-317d)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((i + 1d) * (ss + b - i - 1d) / ((a + i) * (ss - i)));
                                    i = i - temp;
                                }
                            }
                        }
                    }
                }
                else if ((1d + cfSmall) * pr < cprob)
                {
                    while (tpr < 1E-308d & pr < cprob)
                    {
                        i = i + 1d;
                        tpr = pdf_BetaBinomial(i, ss, a, b);
                        pr = pr + tpr;
                    }
                    temp = (cprob - pr) / tpr;
                    if (temp <= 0d)
                    {
                        critbetabinomialRet = i;
                        return critbetabinomialRet;
                    }
                    else if (temp < 10d)
                    {
                        while (pr < cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((a + i - 1d) * (ss - i + 1d)) / (i * (ss + b - i));
                            pr = pr + tpr;
                        }
                        critbetabinomialRet = i;
                        return critbetabinomialRet;
                    }
                    else if (temp > 4E+15d)
                    {
                        i = 4E+15d;
                    }
                    else
                    {
                        i = i + temp;
                        temp2 = pdf_BetaBinomial(i, ss, a, b);
                        if (temp2 > 0d)
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                    }
                }
                else
                {
                    critbetabinomialRet = i;
                    return critbetabinomialRet;
                }
            }
        }

        private static double critcompbetabinomial(double a, double b, double ss, double cprob)
        {
            double critcompbetabinomialRet = default;
            // //i such that 1-Pr(betabinomial(i,ss,a,b)) < cprob and  1-Pr(betabinomial(i-1,ss,a,b)) >= cprob
            if (cprob > 0.5d)
            {
                critcompbetabinomialRet = critbetabinomial(a, b, ss, 1d - cprob);
                return critcompbetabinomialRet;
            }
            double tpr, pr;
            double temp, i, temp2;
            if (a + b < 1d)
            {
                i = invcompbeta(a, b, cprob) * ss;
            }
            else
            {
                pr = ss / (ss + a + b - 1d);
                i = invcompbeta(a * pr, b * pr, cprob) * ss;
            }
            while (true)
            {
                if (i < 0d)
                {
                    i = 0d;
                }
                else if (i > ss)
                {
                    i = ss;
                }
                i = Round(i, 0);
                if (i >= max_discrete)
                {
                    critcompbetabinomialRet = i;
                    return critcompbetabinomialRet;
                }
                pr = comp_cdf_BetaBinomial(i, ss, a, b);
                tpr = 0d;
                if (pr >= cprob * (1d + cfSmall))
                {
                    i = i + 1d;
                    tpr = pdf_BetaBinomial(i, ss, a, b);
                    if (pr < (1d + 0.00001d) * tpr)
                    {
                        while (tpr > cprob)
                        {
                            i = i + 1d;
                            tpr = tpr * ((a + i - 1d) * (ss - i + 1d)) / (i * (ss + b - i));
                        }
                    }
                    else
                    {
                        pr = pr - tpr;
                        if (pr <= cprob)
                        {
                            critcompbetabinomialRet = i;
                            return critcompbetabinomialRet;
                        }
                        temp = (pr - cprob) / tpr;
                        if (temp > 10d)
                        {
                            temp = Round(temp, 0);
                            i = i + temp;
                            temp2 = pdf_BetaBinomial(i, ss, a, b);
                            i = i + temp * (tpr - temp2) / (2d * temp2);
                        }
                        else
                        {
                            i = i + 1d;
                            tpr = tpr * ((a + i - 1d) * (ss - i + 1d)) / (i * (ss + b - i));
                            pr = pr - tpr;
                            if (pr <= cprob)
                            {
                                critcompbetabinomialRet = i;
                                return critcompbetabinomialRet;
                            }
                            temp2 = (pr - cprob) / tpr;
                            if (temp2 < temp - 0.9d)
                            {
                                while (pr > cprob)
                                {
                                    i = i + 1d;
                                    tpr = tpr * ((a + i - 1d) * (ss - i + 1d)) / (i * (ss + b - i));
                                    pr = pr - tpr;
                                }
                                critcompbetabinomialRet = i;
                                return critcompbetabinomialRet;
                            }
                            else
                            {
                                temp = Round(Log(cprob / pr) / Log((a + i - 1d) * (ss - i + 1d) / (i * (ss + b - i))), 0);
                                i = i + temp;
                                temp2 = pdf_BetaBinomial(i, ss, a, b);
                                if (temp2 > 9.99999983659714E-317d)
                                {
                                    temp = Log(cprob / pr * (tpr / temp2)) / Log((a + i - 1d) * (ss - i + 1d) / (i * (ss + b - i)));
                                    i = i + temp;
                                }
                            }
                        }
                    }
                }
                else if ((1d + cfSmall) * pr < cprob)
                {
                    while (tpr < 1E-308d & pr <= cprob)
                    {
                        tpr = pdf_BetaBinomial(i, ss, a, b);
                        pr = pr + tpr;
                        i = i - 1d;
                    }
                    temp = (cprob - pr) / tpr;
                    if (temp <= 0d)
                    {
                        critcompbetabinomialRet = i + 1d;
                        return critcompbetabinomialRet;
                    }
                    else if (temp < 100d | i < 1000d)
                    {
                        while (pr <= cprob)
                        {
                            tpr = tpr * ((i + 1d) * (ss + b - i - 1d)) / ((a + i) * (ss - i));
                            pr = pr + tpr;
                            i = i - 1d;
                        }
                        critcompbetabinomialRet = i + 1d;
                        return critcompbetabinomialRet;
                    }
                    else if (temp > i)
                    {
                        i = i / 10d;
                    }
                    else
                    {
                        i = i - temp;
                        temp2 = pdf_BetaNegativeBinomial(i, ss, a, b);
                        if (temp2 > 0d)
                            i = i - temp * (tpr - temp2) / (2d * temp2);
                    }
                }
                else
                {
                    critcompbetabinomialRet = i + 1d;
                    return critcompbetabinomialRet;
                }
            }
        }

        public static double crit_BetaBinomial(double sample_size, double beta_shape1, double beta_shape2, double crit_prob)
        {
            double crit_BetaBinomialRet = default;
            sample_size = Conversion.Fix(sample_size);
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | sample_size <= 0d)
            {
                crit_BetaBinomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                crit_BetaBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                crit_BetaBinomialRet = critbetabinomial(beta_shape1, beta_shape2, sample_size, crit_prob);
            }

            return crit_BetaBinomialRet;
        }

        public static double comp_crit_BetaBinomial(double sample_size, double beta_shape1, double beta_shape2, double crit_prob)
        {
            double comp_crit_BetaBinomialRet = default;
            sample_size = Conversion.Fix(sample_size);
            if (beta_shape1 <= 0d | beta_shape2 <= 0d | sample_size <= 0d)
            {
                comp_crit_BetaBinomialRet = modConstant.gcInfinity;
            }
            else if (crit_prob <= 0d | crit_prob >= 1d)
            {
                comp_crit_BetaBinomialRet = modConstant.gcInfinity;
            }
            else
            {
                comp_crit_BetaBinomialRet = critcompbetabinomial(beta_shape1, beta_shape2, sample_size, crit_prob);
            }

            return comp_crit_BetaBinomialRet;
        }
    }
}