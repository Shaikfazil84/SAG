using System;
using static System.Math;
using Microsoft.VisualBasic;

namespace Cazandra
{

    public class clsCazandra
    {
        //TODO: Suhail - Depends on VB
        //Replaced Environment.NewLine => Environment.NewLine
        private const int mcRowsForCalcs = 5;
        // Private Const mcRowsForCentreCalcs = 7
        private const int mcDepthForCentreCalcs = 3;

        private enum cInput
        {
            Flag = 0,
            DateTime = 1,
            Depth = 2,
            Gx = 3,
            Gy = 4,
            Gz = 5,
            Bx = 6,
            By = 7,
            Bz = 8,
            Dipe = 9,
            Be = 10,
            Decle = 11
        }

        private enum cRaw
        {
            Flag = 100,
            Depth = 101,
            Gx = 102,
            Gy = 103,
            Gz = 104,
            Bx = 105,
            By = 106,
            Bz = 107,
            dBzSc = 108,
            dBzMAv = 109,
            Inclination = 110,
            Highside = 111,
            HsSpread = 112,
            ScAz = 113,
            LcAz = 114,
            LcAzMav = 115,
            Gt = 119,
            Bc = 120,
            Dipc = 121,
            BcMav = 122,
            DipcMav = 123,
            dB = 124,
            dDip = 125,
            dBMav = 126,
            dDipMav = 127,
            dBgmMav = 128,
            dInstSxy = 129,
            SxyMav = 130
        }

        private enum cTfc
        {
            Flag = 200,
            Depth = 201,
            dBx = 202,
            dBy = 203,
            dBz = 204,
            dBxAcc = 205,
            dByAcc = 206,
            dBzAcc = 207,
            dBzSc = 208,
            BzMav = 209,
            ScAz = 210,
            LcAz = 211,
            LcAzMav = 212,
            dDip = 221,
            dDipMav = 223
        }

        private enum cTxy
        {
            Flag = 300,
            Depth = 301,
            dBx = 302,
            dBy = 303,
            dBz = 304,
            dBxAcc = 305,
            dByAcc = 306,
            dBzAcc = 307,
            dBzSc = 308,
            BzMav = 309,
            ScAz = 310,
            LcAz = 311,
            LcAzMav = 312,
            dDip = 321,
            dDipMav = 323
        }

        private enum cSfe
        {
            Flag = 400,
            Depth = 401,
            dBx = 402,
            dBy = 403,
            dBz = 404,
            Sx = 405,
            Sy = 406,
            dBxAcc = 407,
            dByAcc = 408,
            dBzAcc = 409,
            SxAcc = 410,
            SyAcc = 411,
            ScAz = 414,
            LcAz = 415,
            LcAzMav = 416,
            dDip = 425,
            dDipMav = 427
        }

        private enum cDiy
        {
            Flag = 500,
            Depth = 501,
            dBx = 502,
            dBy = 503,
            dBz = 504,
            Sx = 505,
            Sy = 506,
            dBzSc = 507,
            dBMav = 508,
            ScAz = 509,
            LcAz = 510,
            LcAzMav = 511,
            dDip = 520,
            dDipMav = 522
        }

        private enum eCazFlags
        {
            dBxError = 1,
            dByError = 2,
            SxError = 3,
            SyError = 4,
            dBzError = 5,
            QuadCalc = 10,
            QuadMin = 11,
            QuadNorth = 12,
            QuadSouth = 13
        }

        public collInputData InputData;
        public collRawData RawData;
        public collTfcData TfcData;
        public collTxyData TxyData;
        public collSfeData SfeData;
        public collDiyData DiyData;
        public collCentreData CentreData;
        public collCentres Centres;

        public clsRaw Raw;
        public clsTfc Tfc;
        public clsTxy Txy;
        public clsSfe Sfe;
        public clsDiy Diy;

        private bool mbError;
        private bool mbIgnoreMessages;


        // ----- type of license (0=Cazandra Standard, 1=Cazandra Professional, 2=Icarus Professional
        private int mlLicense;

        private double[] mdTfcBxCorr;
        private double[] mdTfcByCorr;
        private double[] mdTfcBzCorr;

        private double[] mdTxyBxCorr;
        private double[] mdTxyByCorr;
        private double[] mdTxyBzCorr;

        private double[] mdSfeBxCorr;
        private double[] mdSfeByCorr;
        private double[] mdSfeBzCorr;

        private double[] mdDiyBxCorr;
        private double[] mdDiyByCorr;
        private double[] mdDiyBzCorr;

        private int mnValidTfcdBx;
        private int mnValidTfcdBy;
        private int mnValidTfcdBz;

        private int mnValidTxydBx;
        private int mnValidTxydBy;

        private int mnValidSfedBx;
        private int mnValidSfedBy;
        private int mnValidSfedBz;
        private int mnValidSfeSx;
        private int mnValidSfeSy;

        public bool DebugMode
        {
            set
            {
                modGlobal.gbDebugMode = value;
            }
        }

        public bool SilentMode
        {
            set
            {
                modGlobal.gbSilentMode = value;
            }
        }

        // UPGRADE_NOTE: Error was upgraded to Error_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        public bool Error_Renamed
        {
            get
            {
                bool Error_RenamedRet = default;
                Error_RenamedRet = mbError | modGlobal.gbError;
                return Error_RenamedRet;
            }
            set
            {
                mbError = value;
                modGlobal.gbError = value;
            }
        }

        public int ErrorNumber
        {
            get
            {
                int ErrorNumberRet = default;
                ErrorNumberRet = modGlobal.glErrorNumber;
                return ErrorNumberRet;
            }
        }

        public string ErrorMessage
        {
            get
            {
                string ErrorMessageRet = default;
                ErrorMessageRet = modGlobal.gsErrorMessage;
                return ErrorMessageRet;
            }
        }

        private bool mbCancelled;
        public bool Cancelled
        {
            get
            {
                bool CancelledRet = default;
                CancelledRet = mbCancelled;
                return CancelledRet;
            }
        }

        private double mdDiydBx;
        public double DiydBx
        {
            get
            {
                double DiydBxRet = default;
                DiydBxRet = mdDiydBx;
                return DiydBxRet;
            }
            set
            {
                mdDiydBx = value;
            }
        }

        private double mdDiydBy;
        public double DiydBy
        {
            get
            {
                double DiydByRet = default;
                DiydByRet = mdDiydBy;
                return DiydByRet;
            }
            set
            {
                mdDiydBy = value;
            }
        }

        private double mdDiydBz;
        public double DiydBz
        {
            get
            {
                double DiydBzRet = default;
                DiydBzRet = mdDiydBz;
                return DiydBzRet;
            }
            set
            {
                mdDiydBz = value;
            }
        }

        private double mdDiySx;
        public double DiySx
        {
            get
            {
                double DiySxRet = default;
                DiySxRet = mdDiySx;
                return DiySxRet;
            }
            set
            {
                mdDiySx = value;
            }
        }

        private double mdDiySy;
        public double DiySy
        {
            get
            {
                double DiySyRet = default;
                DiySyRet = mdDiySy;
                return DiySyRet;
            }
            set
            {
                mdDiySy = value;
            }
        }

        private double mdConvergence;
        public double Convergence
        {
            get
            {
                double ConvergenceRet = default;
                ConvergenceRet = mdConvergence;
                return ConvergenceRet;
            }
            set
            {
                mdConvergence = value;
            }
        }

        private double mdBGMis;
        public double BGMis
        {
            get
            {
                double BGMisRet = default;
                BGMisRet = mdBGMis;
                return BGMisRet;
            }
            set
            {
                mdBGMis = value;
            }
        }

        private double mdBzOffset;
        public double BzOffset
        {
            get
            {
                double BzOffsetRet = default;
                BzOffsetRet = mdBzOffset;
                return BzOffsetRet;
            }
            set
            {
                mdBzOffset = value;
            }
        }

        private double mdDiyBzMisAng;
        public double DiyBzMisAng
        {
            get
            {
                double DiyBzMisAngRet = default;
                DiyBzMisAngRet = mdDiyBzMisAng;
                return DiyBzMisAngRet;
            }
            set
            {
                mdDiyBzMisAng = value;
            }
        }

        private double mdDiyBzMisDir;
        public double DiyBzMisDir
        {
            get
            {
                double DiyBzMisDirRet = default;
                DiyBzMisDirRet = mdDiyBzMisDir;
                return DiyBzMisDirRet;
            }
            set
            {
                mdDiyBzMisDir = value;
            }
        }

        private bool mbDoBGMisCalcs;
        public bool DoBGMisCalcs
        {
            set
            {
                mbDoBGMisCalcs = value;
            }
        }

        private bool mbDoBzMisCalcs;
        public bool DoBzMisCalcs
        {
            get
            {
                bool DoBzMisCalcsRet = default;
                DoBzMisCalcsRet = mbDoBzMisCalcs;
                return DoBzMisCalcsRet;
            }
            set
            {
                mbDoBzMisCalcs = value;
            }
        }

        private bool mbIfrData;
        public bool IFRData
        {
            get
            {
                bool IFRDataRet = default;
                IFRDataRet = mbIfrData;
                return IFRDataRet;
            }
            set
            {
                mbIfrData = value;
            }
        }

        private int mnNorthRef;
        public int NorthRef
        {
            get
            {
                int NorthRefRet = default;
                NorthRefRet = mnNorthRef;
                return NorthRefRet;
            }
            set
            {
                mnNorthRef = value;
            }
        }

        private int mnRowsForSpread;
        public int RowsForSpread
        {
            get
            {
                int RowsForSpreadRet = default;
                RowsForSpreadRet = mnRowsForSpread;
                return RowsForSpreadRet;
            }
            set
            {
                mnRowsForSpread = value;
            }
        }

        private int mnMinSpreadCount;
        public int MinSpreadCount
        {
            get
            {
                int MinSpreadCountRet = default;
                MinSpreadCountRet = mnMinSpreadCount;
                return MinSpreadCountRet;
            }
        }

        private double mdGtMax;
        public double GtMax
        {
            set
            {
                mdGtMax = value;
            }
        }

        private double mdGtMin;
        public double GtMin
        {
            set
            {
                mdGtMin = value;
            }
        }

        private double mdBcMax;
        public double BcMax
        {
            set
            {
                mdBcMax = value;
            }
        }

        private double mdBcMin;
        public double BcMin
        {
            set
            {
                mdBcMin = value;
            }
        }

        private int mnMinBzStations;
        public int MinBzStations
        {
            set
            {
                mnMinBzStations = value;
            }
        }

        private double mdDipcMin;
        public double DipcMin
        {
            set
            {
                mdDipcMin = value;
            }
        }

        private double mdDipcMax;
        public double DipcMax
        {
            set
            {
                mdDipcMax = value;
            }
        }

        private bool mbBtUnits;
        public bool BtUnits
        {
            get
            {
                bool BtUnitsRet = default;
                BtUnitsRet = mbBtUnits;
                return BtUnitsRet;
            }
        }

        public string Version
        {
            get
            {
                var oVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                return Strings.Format(oVersion.Major, "0") + "." + Strings.Format(oVersion.Minor, "00") + "." + Strings.Format(oVersion.MajorRevision, "00") + "." + Strings.Format(oVersion.MinorRevision, "000");
            }
        }

        private double CalcScAzmSeed(ref double dBx, ref double dBy, ref double dBz, ref double dHsd, ref double dInc, ref double dDipe, ref double dBe, double dSeed)
        {

            const double cConvLimit = 0.000001d;

            bool bConverged;

            int nCount;
            int nIterations;

            double dBxp;
            double dByp;
            // Dim dBres3 As Double
            double dBen;
            double dBev;
            double dPsi1;
            double dPsi2;
            double dPsiLast;
            var dPsiNext = default(double);
            // Dim dSeed As Double
            double dSin;
            double dCos;


            double dDenom;
            double dBzi;
            double dPsiOut;
            double deltapsi;
            double dGrad;
            double dGradTop;

            // On Error GoTo ErrorHandler

            dBxp = dBx * Cos(dHsd) - dBy * Sin(dHsd);
            dByp = dBx * Sin(dHsd) + dBy * Cos(dHsd);
            // dBres3 = (dBz)

            // UPGRADE_WARNING: Couldn't resolve default property of object dDipe. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
            dBen = dBe * Cos(dDipe);
            // UPGRADE_WARNING: Couldn't resolve default property of object dDipe. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
            dBev = dBe * Sin(dDipe);

            if (dSeed > modConstant.gcPi)
            {
                dSeed = dSeed - modConstant.gcTwoPi;
            }
            else if (dSeed < -modConstant.gcPi)
            {
                dSeed = dSeed + modConstant.gcTwoPi;
                // Else
                // dSeed = dSeed
            }

            if (dSeed < -modConstant.gcPiOver2)
            {
                dPsi1 = -135 * modConstant.gcDeg2Rad;
                dPsi2 = -45 * modConstant.gcDeg2Rad;
            }
            else if (dSeed < 0d)
            {
                dPsi1 = -45 * modConstant.gcDeg2Rad;
                dPsi2 = -135 * modConstant.gcDeg2Rad;
            }
            else if (dSeed >= modConstant.gcPiOver2)
            {
                dPsi1 = 135d * modConstant.gcDeg2Rad;
                dPsi2 = 45d * modConstant.gcDeg2Rad;
            }
            else
            {
                dPsi1 = 45d * modConstant.gcDeg2Rad;
                dPsi2 = 135d * modConstant.gcDeg2Rad;
            }

            dSin = Sin(dInc);
            dCos = Cos(dInc);

            nCount = 1;
            bConverged = false;
            while (nCount <= 2 & !bConverged)
            {
                if (nCount == 1)
                {
                    dPsiLast = dPsi1;
                }
                else
                {
                    dPsiLast = dPsi2;
                }

                nIterations = 0;
                do
                {
                    dBzi = dBen * Cos(dPsiLast) * dSin + dBev * dCos;
                    dDenom = dBxp * dCos + dBzi * dSin;
                    dPsiOut = modSupport.Angle(dDenom, -dByp);
                    deltapsi = dPsiOut - dPsiLast;
                    dGradTop = dBen * Sin(dInc) * Sin(dInc) * Sin(dPsiLast) * Sin(dPsiOut) * Cos(dPsiOut);
                    if (dDenom == 0d)
                    {
                        dPsiNext = dPsiOut;
                    }
                    else
                    {
                        dGrad = dGradTop / dDenom - 1d;
                        dPsiNext = dPsiLast - deltapsi / dGrad;
                    }

                    if (Abs(dPsiNext - dPsiLast) > cConvLimit)
                    {
                        bConverged = false;
                        dPsiLast = dPsiNext;
                        nIterations = nIterations + 1;
                    }
                    else
                    {
                        bConverged = true;
                    }
                }
                while (!bConverged & nIterations < 20);

                if (!bConverged)
                {
                    nCount = nCount + 1;
                }
            }

            if (bConverged)
            {
                return modCalculations.AzmVal(dPsiNext);
            }
            else
            {
                return 0d;
            }

        }

        public void CalculateCtrValues()
        {

            int nElement;
            int nElements;

            double dStartDepth;
            int nCount;
            int nStartRow;
            var nEndRow = default(int);

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;
            nElements = InputData.Count;

            // nElement = 1
            // mbBtUnits = Sqr(InputData(nElement).Bx ^ 2 + InputData(nElement).By ^ 2 + InputData(nElement).Bz ^ 2) > 1000

            // ----- calculate any rotational shots
            nCount = 1;
            nStartRow = 0;
            dStartDepth = InputData[nStartRow].Depth;
            var loopTo = nElements - 1;
            for (nElement = 1; nElement <= loopTo; nElement++)
            {

                if (Abs(InputData[nElement].Depth - dStartDepth) < mcDepthForCentreCalcs)
                {
                    nCount += 1;
                    nEndRow = nElement;
                }
                else
                {
                    if (nCount > mnMinBzStations)
                    {
                        CalcCentres(ref nStartRow, ref nEndRow);
                    }
                    nCount = 1;
                    nStartRow = nElement;
                    nEndRow = nStartRow;
                    dStartDepth = InputData[nStartRow].Depth;
                }

            }

            // ----- if the rotational shots are right at the end, we need to calculate them
            if (nCount > mnMinBzStations)
            {
                CalcCentres(ref nStartRow, ref nEndRow);
            }

        }

        public bool CalculateTfcValues()
        {

            int nElement;
            int nElements;
            int nRows;
            int nRow;
            int nIndex;
            int nQuadType;

            double dSumTfcAzLc;
            double dSeed;
            double dAltSeed;
            double dAltAzSc;

            double dBxCorr;
            double dByCorr;

            double dBx1;
            double dBy1;
            double dBz1;
            double dBx2;
            double dBy2;
            double dBz2;

            double dBc1;
            double dDipc1;
            double ddB1;
            double ddDip1;
            double dBtDip1;

            double dBc2;
            double dDipc2;
            double ddB2;
            double ddDip2;
            double dBtDip2;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                TfcData.add(new clsTfcData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                TfcData[nElement].Flag = RawData[nElement].Flag;
                TfcData[nElement].Depth = RawData[nElement].Depth;

            }

            CalcTfc(ref nElements);

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dBx1 = 0d;
            dBy1 = 0d;
            dBz1 = 0d;
            dBx2 = 0d;
            dBy2 = 0d;
            dBz2 = 0d;

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(TfcData[nElement].Flag, 0))
                {
                    if (TfcData[nElement].dBx + TfcData[nElement].dBy + TfcData[nElement].dBz != 0d)
                    {
                        nRows = nRows + 1;
                        dBx1 = dBx1 + TfcData[nElement].dBx;
                        dBy1 = dBy1 + TfcData[nElement].dBy;
                        dBz1 = dBz1 + TfcData[nElement].dBz;
                        dBx2 = dBx2 + Pow(TfcData[nElement].dBx, 2d);
                        dBy2 = dBy2 + Pow(TfcData[nElement].dBy, 2d);
                        dBz2 = dBz2 + Pow(TfcData[nElement].dBz, 2d);
                    }
                }

            }

            // ----- average
            if (nRows > 0)
            {
                Tfc.dBxAve = dBx1 / nRows;
                Tfc.dByAve = dBy1 / nRows;
                Tfc.dBzAve = dBz1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Tfc.dBxStd = Sqrt((dBx2 - Pow(dBx1, 2d) / nRows) / (nRows - 1));
                Tfc.dByStd = Sqrt((dBy2 - Pow(dBy1, 2d) / nRows) / (nRows - 1));
                Tfc.dBzStd = Sqrt((dBz2 - Pow(dBz1, 2d) / nRows) / (nRows - 1));
            }
            else
            {
                Tfc.dBxStd = 0d;
                Tfc.dByStd = 0d;
                Tfc.dBzStd = 0d;
            }

            if (Tfc.dBxStdx >= Abs(Tfc.dBxAvex) | mnValidTfcdBx <= 1)
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eCazFlags.dBxError, true);
                dBxCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eCazFlags.dBxError, false);
                dBxCorr = Tfc.dBxAvex;
            }

            if (Tfc.dByStdx >= Abs(Tfc.dByAvex) | mnValidTfcdBy <= 1)
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eCazFlags.dByError, true);
                dByCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eCazFlags.dByError, false);
                dByCorr = Tfc.dByAvex;
            }

            // UPGRADE_WARNING: Lower bound of array mdTfcBxCorr was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            mdTfcBxCorr = new double[nElements + 1];
            // UPGRADE_WARNING: Lower bound of array mdTfcByCorr was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            mdTfcByCorr = new double[nElements + 1];
            // UPGRADE_WARNING: Lower bound of array mdTfcBzCorr was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            mdTfcBzCorr = new double[nElements + 1];

            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {
                mdTfcBxCorr[nElement] = RawData[nElement].Bx - dBxCorr; // Tfc.dBxAvex   '-36983.123334663 = -36886 - 97.1233346630183
                mdTfcByCorr[nElement] = RawData[nElement].By - dByCorr; // Tfc.dByAvex
                mdTfcBzCorr[nElement] = RawData[nElement].Bz - Tfc.dBzAve;
            }

            // ----- use dAzLc2AzSc() to store the running difference between long collar and short collar azimuths
            // UPGRADE_WARNING: Lower bound of array dAzLc2AzSc was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            var dAzLc2AzSc = new double[nElements + 1];

            nRow = 1;
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
            {

                // ----- calculate the raw long collar correction
                TfcData[nElement].AzLc = CalcLcAzm(mdTfcBxCorr[nElement], mdTfcByCorr[nElement], mdTfcBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination);

                // ----- if Flag(0) is set then ignore this station
                if (!modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dSeed = TfcData[nElement].AzLc;
                }
                else
                {
                    if (nRow > 1)
                    {
                        nRows = Min(mnRowsForSpread, nRow - 1);
                        dSumTfcAzLc = 0d;
                        var loopTo4 = nRow - 1;
                        for (nIndex = nRow - nRows; nIndex <= loopTo4; nIndex++)
                            dSumTfcAzLc = dSumTfcAzLc + dAzLc2AzSc[nIndex];
                        dSeed = TfcData[nElement].AzLc + dSumTfcAzLc / nRows;
                    }
                    else
                    {
                        dSeed = TfcData[nElement].AzLc;
                    }
                    nRow = nRow + 1;
                }

                // ----- Use the quadrant that minimises the difference between SC azimuth and the LC azimuth
                if (modSupport.BitGet(Tfc.Flag, (int)eCazFlags.QuadMin))
                {

                    // ----- calculate the raw short collar correction
                    TfcData[nElement].AzSc = CalcScAzmSeed(ref mdTfcBxCorr[nElement], ref mdTfcByCorr[nElement], ref mdTfcBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                    if (dSeed < modConstant.gcPi)
                    {
                        dAltSeed = modConstant.gcPiOver2 + (modConstant.gcPiOver2 - dSeed);
                    }
                    else
                    {
                        dAltSeed = modConstant.gc3PiOver2 + (modConstant.gc3PiOver2 - dSeed);
                    }

                    dAltAzSc = CalcScAzm(mdTfcBxCorr[nElement], mdTfcByCorr[nElement], mdTfcBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dAltSeed);

                    if (Abs(TfcData[nElement].AzLc - TfcData[nElement].AzSc) > Abs(TfcData[nElement].AzLc - dAltAzSc))
                    {
                        TfcData[nElement].AzSc = dAltAzSc;
                    }
                }

                else
                {

                    // ----- calculate the raw short collar correction
                    TfcData[nElement].AzSc = CalcScAzm(mdTfcBxCorr[nElement], mdTfcByCorr[nElement], mdTfcBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                    // ----- forced quadrant correction (+1 = North, -1 = South)
                    if (modSupport.BitGet(Tfc.Flag, (int)eCazFlags.QuadNorth))
                    {
                        nQuadType = 1;
                    }
                    else if (modSupport.BitGet(Tfc.Flag, (int)eCazFlags.QuadSouth))
                    {
                        nQuadType = -1;
                    }
                    else    // If BitGet(Tfc.Flag, eCazFlags.QuadCalc) Then
                    {
                        nQuadType = 0;
                    }

                    if (nQuadType != 0)
                    {
                        if (!modCalculations.IsSameQuadrant(TfcData[nElement].AzSc, nQuadType))
                        {

                            modSupport.BitSet(ref TfcData[nElement].Flag, 8, true);
                            dSeed = modCalculations.SelectSeed(TfcData[nElement].AzSc, nQuadType);

                            // ----- recalculate the tfc short collar correction
                            TfcData[nElement].AzSc = CalcScAzmSeed(ref mdTfcBxCorr[nElement], ref mdTfcByCorr[nElement], ref mdTfcBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                        }
                    }

                }

                // ----- if the row hasn't been set to ignore...
                // dAzLc2AzSc stores the difference between short collar and long collar azimuths
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dAzLc2AzSc[nRow - 1] = TfcData[nElement].AzSc - TfcData[nElement].AzLc;
                }

            }

            // UPGRADE_NOTE: Erase was upgraded to System.Array.Clear. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            Array.Clear(dAzLc2AzSc, 0, dAzLc2AzSc.Length);

            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- calculate each Bc value. This code is derived from the calc_B_dip module
                TfcData[nElement].Bc = CalcBc(ref mdTfcBxCorr[nElement], ref mdTfcByCorr[nElement], ref mdTfcBzCorr[nElement]);

                // ----- calculate each Dipc value. This code is derived from the calc_B_dip module
                TfcData[nElement].Dipc = CalcDipc(ref mdTfcBxCorr[nElement], ref mdTfcByCorr[nElement], ref mdTfcBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref TfcData[nElement].Bc);

                TfcData[nElement].dB = TfcData[nElement].Bc - InputData[nElement].Be;

                TfcData[nElement].dDip = TfcData[nElement].Dipc - InputData[nElement].Dipe;

                // ----- calculate the BtDip value, which is a QC measure combing the accuracy of the measured dip and Btotal values
                TfcData[nElement].BtDip = Sqrt(Pow(TfcData[nElement].dB, 2d) + Pow(TfcData[nElement].dDip * TfcData[nElement].Bc, 2d));

            }

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dBc1 = 0d;
            dDipc1 = 0d;
            ddB1 = 0d;
            ddDip1 = 0d;
            dBtDip1 = 0d;

            dBc2 = 0d;
            dDipc2 = 0d;
            ddB2 = 0d;
            ddDip2 = 0d;
            dBtDip2 = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(TfcData[nElement].Flag, 0))
                {
                    nRows = nRows + 1;
                    dBc1 = dBc1 + TfcData[nElement].Bc;
                    dDipc1 = dDipc1 + TfcData[nElement].Dipc;
                    ddB1 = ddB1 + TfcData[nElement].dB;
                    ddDip1 = ddDip1 + TfcData[nElement].dDip;
                    dBtDip1 = dBtDip1 + TfcData[nElement].BtDip;

                    dBc2 = dBc2 + Pow(TfcData[nElement].Bc, 2d);
                    dDipc2 = dDipc2 + Pow(TfcData[nElement].Dipc, 2d);
                    ddB2 = ddB2 + Pow(TfcData[nElement].dB, 2d);
                    ddDip2 = ddDip2 + Pow(TfcData[nElement].dDip, 2d);
                    dBtDip2 = dBtDip2 + Pow(TfcData[nElement].BtDip, 2d);
                }

            }

            // ----- average
            if (nRows > 0)
            {
                Tfc.BcAve = dBc1 / nRows;
                Tfc.DipcAve = dDipc1 / nRows;
                Tfc.dBAve = ddB1 / nRows;
                Tfc.dDipAve = ddDip1 / nRows;
                Tfc.BtDipAve = dBtDip1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Tfc.BcStd = Sqrt((dBc2 - dBc1 * dBc1 / nRows) / (nRows - 1));
                Tfc.DipcStd = Sqrt((dDipc2 - dDipc1 * dDipc1 / nRows) / (nRows - 1));
                Tfc.dBStd = Sqrt((ddB2 - ddB1 * ddB1 / nRows) / (nRows - 1));
                Tfc.dDipStd = Sqrt((ddDip2 - ddDip1 * ddDip1 / nRows) / (nRows - 1));
                Tfc.BtDipStd = Sqrt((dBtDip2 - dBtDip1 * dBtDip1 / nRows) / (nRows - 1));
            }
            else
            {
                Tfc.BcStd = 0d;
                Tfc.DipcStd = 0d;
                Tfc.dBStd = 0d;
                Tfc.dDipStd = 0d;
                Tfc.BtDipStd = 0d;
            }

            CalcTfcMav(ref nElements);

            if (mbDoBGMisCalcs)
            {
                CalcTfcBGMis(ref nElements);
            }

            // Call xCalcTfcInstSxy(nElements)
            CalcTfcSxy(ref nElements);

            // ----- apply north corrections
            switch (mnNorthRef)
            {

                // ----- magnetic north reference
                case (int)modGlobal.eNorthRef.MagneticNorth:
                    {
                        var loopTo7 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo7; nElement++)
                        {
                            TfcData[nElement].AzScTrue = TfcData[nElement].AzSc;
                            TfcData[nElement].AzLcTrue = TfcData[nElement].AzLc;
                            TfcData[nElement].AzLcMavTrue = TfcData[nElement].AzLcMAv;
                        }

                        break;
                    }

                // ----- true north reference
                case (int)modGlobal.eNorthRef.TrueNorth:
                    {
                        var loopTo8 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo8; nElement++)
                        {
                            TfcData[nElement].AzScTrue = modCalculations.AzmVal(TfcData[nElement].AzSc + InputData[nElement].Decle);
                            TfcData[nElement].AzLcTrue = modCalculations.AzmVal(TfcData[nElement].AzLc + InputData[nElement].Decle);
                            TfcData[nElement].AzLcMavTrue = modCalculations.AzmVal(TfcData[nElement].AzLcMAv + InputData[nElement].Decle);

                            // ----- grid north reference
                        }

                        break;
                    }

                default:
                    {
                        var loopTo9 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo9; nElement++)
                        {
                            TfcData[nElement].AzScTrue = modCalculations.AzmVal(TfcData[nElement].AzSc + InputData[nElement].Decle - mdConvergence);
                            TfcData[nElement].AzLcTrue = modCalculations.AzmVal(TfcData[nElement].AzLc + InputData[nElement].Decle - mdConvergence);
                            TfcData[nElement].AzLcMavTrue = modCalculations.AzmVal(TfcData[nElement].AzLcMAv + InputData[nElement].Decle - mdConvergence);
                        }

                        break;
                    }

            }

            // ----- calculate the maximum and minimum limits
            var loopTo10 = nElements - 1;
            for (nElement = 0; nElement <= loopTo10; nElement++)
            {
                TfcData[nElement].dBxMax = TfcData[nElement].dBx + TfcData[nElement].dBxAcc;
                TfcData[nElement].dBxMin = TfcData[nElement].dBx - TfcData[nElement].dBxAcc;
                TfcData[nElement].dByMax = TfcData[nElement].dBy + TfcData[nElement].dByAcc;
                TfcData[nElement].dByMin = TfcData[nElement].dBy - TfcData[nElement].dByAcc;
            }

            return default;

        }

        public bool CalculateDiyValues()
        {

            int nElement;
            int nElements;
            int nRow;
            int nRows;
            int nIndex;
            int nQuadType;

            double dSumDiyAzLc;
            double dSeed;
            double dAltSeed;
            double dAltAzSc;

            double dBc1;
            double dDipc1;
            double ddB1;
            double ddDip1;
            double dBtDip1;

            double dBc2;
            double dDipc2;
            double ddB2;
            double ddDip2;
            double dBtDip2;

            double dAlpha;
            double dBeta;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            mdDiyBxCorr = new double[nElements + 1];
            mdDiyByCorr = new double[nElements + 1];
            mdDiyBzCorr = new double[nElements + 1];

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                DiyData.add(new clsDiyData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                DiyData[nElement].Flag = RawData[nElement].Flag;
                DiyData[nElement].Depth = RawData[nElement].Depth;

            }

            // '------------------------------------------------------------------
            // 
            // For nElement = 1 To nElements
            // mdDiyBxCorr(nElement) = (RawData(nElement).Bx - mdDiydBx) / (1 + 0.01 * mdDiySx)
            // mdDiyByCorr(nElement) = (RawData(nElement).By - mdDiydBy) / (1 + 0.01 * mdDiySy)
            // mdDiyBzCorr(nElement) = RawData(nElement).Bz - mdDiydBz
            // Next nElement
            // 
            // '------------------------------------------------------------------

            // ------ this is where we adjust for DIY Bz misalignment corrections
            dAlpha = 0d;
            dBeta = 0d;
            if (mbDoBzMisCalcs)
            {
                dAlpha = mdDiyBzMisAng * Cos(mdDiyBzMisDir);
                dBeta = mdDiyBzMisAng * Sin(mdDiyBzMisDir);
            }

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {
                mdDiyBxCorr[nElement] = (InputData[nElement].Bx * Cos(mdBGMis) + InputData[nElement].By * Sin(mdBGMis) - mdDiydBx + dAlpha * InputData[nElement].Bz) / (1d + 0.01d * mdDiySx);
                mdDiyByCorr[nElement] = (-InputData[nElement].Bx * Sin(mdBGMis) + InputData[nElement].By * Cos(mdBGMis) - mdDiydBy + dBeta * InputData[nElement].Bz) / (1d + 0.01d * mdDiySy);
                mdDiyBzCorr[nElement] = InputData[nElement].Bz - mdBzOffset - mdDiydBz - dAlpha * InputData[nElement].Bx - dBeta * InputData[nElement].By;
            }

            // ----- use dAzLc2AzSc() to store the running difference between long collar and short collar azimuths
            var dAzLc2AzSc = new double[nElements + 1];

            nRow = 1;
            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {

                // ----- calculate the raw long collar correction
                DiyData[nElement].AzLc = CalcLcAzm(mdDiyBxCorr[nElement], mdDiyByCorr[nElement], mdDiyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination);

                // ----- if Flag(0) is set then ignore this station
                if (!modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dSeed = DiyData[nElement].AzLc;
                }
                else
                {
                    if (nRow > 1)
                    {
                        nRows = Min(mnRowsForSpread, nRow - 1);
                        dSumDiyAzLc = 0d;
                        var loopTo3 = nRow - 1;
                        for (nIndex = nRow - nRows; nIndex <= loopTo3; nIndex++)
                            dSumDiyAzLc = dSumDiyAzLc + dAzLc2AzSc[nIndex];
                        dSeed = DiyData[nElement].AzLc + dSumDiyAzLc / nRows;
                    }
                    else
                    {
                        dSeed = DiyData[nElement].AzLc;
                    }
                    nRow = nRow + 1;
                }

                // ----- Use the quadrant that minimises the difference between SC azimuth and the LC azimuth
                if (modSupport.BitGet(Diy.Flag, (int)eCazFlags.QuadMin))
                {

                    // ----- calculate the raw short collar correction
                    DiyData[nElement].AzSc = CalcScAzmSeed(ref mdDiyBxCorr[nElement], ref mdDiyByCorr[nElement], ref mdDiyBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                    if (dSeed < modConstant.gcPi)
                    {
                        dAltSeed = modConstant.gcPiOver2 + (modConstant.gcPiOver2 - dSeed);
                    }
                    else
                    {
                        dAltSeed = modConstant.gc3PiOver2 + (modConstant.gc3PiOver2 - dSeed);
                    }

                    dAltAzSc = CalcScAzm(mdDiyBxCorr[nElement], mdDiyByCorr[nElement], mdDiyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dAltSeed);

                    if (Abs(DiyData[nElement].AzLc - DiyData[nElement].AzSc) > Abs(DiyData[nElement].AzLc - dAltAzSc))
                    {
                        DiyData[nElement].AzSc = dAltAzSc;
                    }
                }

                else
                {

                    // ----- calculate the raw short collar correction
                    DiyData[nElement].AzSc = CalcScAzm(mdDiyBxCorr[nElement], mdDiyByCorr[nElement], mdDiyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                    // ----- forced quadrant correction (+1 = North, -1 = South)
                    if (modSupport.BitGet(Diy.Flag, (int)eCazFlags.QuadNorth))
                    {
                        nQuadType = 1;
                    }
                    else if (modSupport.BitGet(Diy.Flag, (int)eCazFlags.QuadSouth))
                    {
                        nQuadType = -1;
                    }
                    else    // If BitGet(Diy.Flag, eCazFlags.QuadCalc) Then
                    {
                        nQuadType = 0;
                    }

                    if (nQuadType != 0)
                    {
                        if (!modCalculations.IsSameQuadrant(DiyData[nElement].AzSc, nQuadType))
                        {

                            modSupport.BitSet(ref DiyData[nElement].Flag, 8, true);
                            dSeed = modCalculations.SelectSeed(DiyData[nElement].AzSc, nQuadType);

                            // ----- recalculate the sfe short collar correction
                            DiyData[nElement].AzSc = CalcScAzm(mdDiyBxCorr[nElement], mdDiyByCorr[nElement], mdDiyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                        }
                    }

                }

                // ----- if the row hasn't been set to ignore...
                // dAzLc2AzSc stores the difference between short collar and long collar azimuths
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dAzLc2AzSc[nRow - 1] = DiyData[nElement].AzSc - DiyData[nElement].AzLc;
                }

            }

            // UPGRADE_NOTE: Erase was upgraded to System.Array.Clear. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            Array.Clear(dAzLc2AzSc, 0, dAzLc2AzSc.Length);

            var loopTo4 = nElements - 1;
            for (nElement = 0; nElement <= loopTo4; nElement++)
            {

                // ----- calculate each Bc value. This code is derived from the calc_B_dip module
                DiyData[nElement].Bc = CalcBc(ref mdDiyBxCorr[nElement], ref mdDiyByCorr[nElement], ref mdDiyBzCorr[nElement]);

                // ----- calculate each Dipc value. This code is derived from the calc_B_dip module
                DiyData[nElement].Dipc = CalcDipc(ref mdDiyBxCorr[nElement], ref mdDiyByCorr[nElement], ref mdDiyBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref DiyData[nElement].Bc);

                DiyData[nElement].dB = DiyData[nElement].Bc - InputData[nElement].Be;

                DiyData[nElement].dDip = DiyData[nElement].Dipc - InputData[nElement].Dipe;

                // ----- calculate the BtDip value, which is a QC measure combing the accuracy of the measured dip and Btotal values
                DiyData[nElement].BtDip = Sqrt(Pow(DiyData[nElement].dB, 2d) + Pow(DiyData[nElement].dDip * DiyData[nElement].Bc, 2d));

            }

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dBc1 = 0d;
            dDipc1 = 0d;
            ddB1 = 0d;
            ddDip1 = 0d;
            dBtDip1 = 0d;

            dBc2 = 0d;
            dDipc2 = 0d;
            ddB2 = 0d;
            ddDip2 = 0d;
            dBtDip2 = 0d;

            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(DiyData[nElement].Flag, 0))
                {
                    nRows = nRows + 1;
                    dBc1 = dBc1 + DiyData[nElement].Bc;
                    dDipc1 = dDipc1 + DiyData[nElement].Dipc;
                    ddB1 = ddB1 + DiyData[nElement].dB;
                    ddDip1 = ddDip1 + DiyData[nElement].dDip;
                    dBtDip1 = dBtDip1 + DiyData[nElement].BtDip;

                    dBc2 = dBc2 + Pow(DiyData[nElement].Bc, 2d);
                    dDipc2 = dDipc2 + Pow(DiyData[nElement].Dipc, 2d);
                    ddB2 = ddB2 + Pow(DiyData[nElement].dB, 2d);
                    ddDip2 = ddDip2 + Pow(DiyData[nElement].dDip, 2d);
                    dBtDip2 = dBtDip2 + Pow(DiyData[nElement].BtDip, 2d);
                }

            }

            // ----- average
            if (nRows > 0)
            {
                Diy.BcAve = dBc1 / nRows;
                Diy.DipcAve = dDipc1 / nRows;
                Diy.dBAve = ddB1 / nRows;
                Diy.dDipAve = ddDip1 / nRows;
                Diy.BtDipAve = dBtDip1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Diy.BcStd = Sqrt((dBc2 - dBc1 * dBc1 / nRows) / (nRows - 1));
                Diy.DipcStd = Sqrt((dDipc2 - dDipc1 * dDipc1 / nRows) / (nRows - 1));
                Diy.dBStd = Sqrt((ddB2 - ddB1 * ddB1 / nRows) / (nRows - 1));
                Diy.dDipStd = Sqrt((ddDip2 - ddDip1 * ddDip1 / nRows) / (nRows - 1));
                Diy.BtDipStd = Sqrt((dBtDip2 - dBtDip1 * dBtDip1 / nRows) / (nRows - 1));
            }
            else
            {
                Diy.BcStd = 0d;
                Diy.DipcStd = 0d;
                Diy.dBStd = 0d;
                Diy.dDipStd = 0d;
                Diy.BtDipStd = 0d;
            }

            CalcDiyMav(ref nElements);

            if (mbDoBGMisCalcs)
            {
                CalcDiyBGMis(ref nElements);
            }

            CalcDiySxy(ref nElements);

            // ----- apply north corrections
            switch (mnNorthRef)
            {

                // ----- magnetic north reference
                case (int)modGlobal.eNorthRef.MagneticNorth:
                    {
                        var loopTo6 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo6; nElement++)
                        {
                            DiyData[nElement].AzScTrue = DiyData[nElement].AzSc;
                            DiyData[nElement].AzLcTrue = DiyData[nElement].AzLc;
                            DiyData[nElement].AzLcMavTrue = DiyData[nElement].AzLcMAv;
                        }

                        break;
                    }

                // ----- true north reference
                case (int)modGlobal.eNorthRef.TrueNorth:
                    {
                        var loopTo7 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo7; nElement++)
                        {
                            DiyData[nElement].AzScTrue = modCalculations.AzmVal(DiyData[nElement].AzSc + InputData[nElement].Decle);
                            DiyData[nElement].AzLcTrue = modCalculations.AzmVal(DiyData[nElement].AzLc + InputData[nElement].Decle);
                            DiyData[nElement].AzLcMavTrue = modCalculations.AzmVal(DiyData[nElement].AzLcMAv + InputData[nElement].Decle);

                            // ----- grid north reference
                        }

                        break;
                    }

                default:
                    {
                        var loopTo8 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo8; nElement++)
                        {
                            DiyData[nElement].AzScTrue = modCalculations.AzmVal(DiyData[nElement].AzSc + InputData[nElement].Decle - mdConvergence);
                            DiyData[nElement].AzLcTrue = modCalculations.AzmVal(DiyData[nElement].AzLc + InputData[nElement].Decle - mdConvergence);
                            DiyData[nElement].AzLcMavTrue = modCalculations.AzmVal(DiyData[nElement].AzLcMAv + InputData[nElement].Decle - mdConvergence);
                        }

                        break;
                    }

            }

            return default;

        }

        private void CalcDiySxy(ref int nElements)
        {

            int nCount;
            int nElement;
            int nRow;
            int nRows;
            int nValidElement;
            int nValidElements;
            int nValidCount;
            var nRowOffset = default(int);
            int nIndex;

            double Bxp, Bc2, Bzc;
            double Bvc, Bnc, dDip;
            double sDip, cDip;
            double sInc, cInc;
            double sAzSC, cAzSC;
            double denom;

            double dAveSxy;
            double dAveSxyMav;
            double dStdSxy;
            double dSxyEst;

            if (mbIfrData)
            {

                nCount = 0;
                dAveSxy = 0d;
                dStdSxy = 0d;
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {
                    Bzc = mdDiyBzCorr[nElement] - DiyData[nElement].dBzSc;
                    Bc2 = Pow(mdDiyBxCorr[nElement], 2d) + Pow(mdDiyByCorr[nElement], 2d) + Pow(Bzc, 2d);
                    Bxp = mdDiyBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdDiyByCorr[nElement] * Sin(RawData[nElement].Highside);
                    sDip = Sin(InputData[nElement].Dipe);
                    cDip = Cos(InputData[nElement].Dipe);
                    sInc = Sin(RawData[nElement].Inclination);
                    cInc = Cos(RawData[nElement].Inclination);
                    sAzSC = Sin(RawData[nElement].AzSc);
                    cAzSC = Cos(RawData[nElement].AzSc);
                    Bvc = -Bxp * sInc + Bzc * cInc;
                    Bnc = Sqrt(Bc2 - Bvc * Bvc);
                    dDip = modSupport.Angle(Bnc, Bvc) - InputData[nElement].Dipe;
                    denom = cDip * cInc - sDip * sInc * cAzSC;
                    denom = denom * (cDip * sInc * cAzSC + sDip * cInc);
                    if (Abs(denom) < 0.01d)
                    {
                        modSupport.BitSet(ref DiyData[nElement].Flag, 4, true);
                        DiyData[nElement].Sxy = modConstant.gcInfinity;
                    }
                    else
                    {
                        modSupport.BitSet(ref DiyData[nElement].Flag, 4, false);
                        DiyData[nElement].Sxy = (Pow(sInc * sAzSC, 2d) - 1d) * modConstant.gcPi * dDip / (1.8d * denom);
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nCount = nCount + 1;
                            dAveSxy = dAveSxy + DiyData[nElement].Sxy;
                            dStdSxy = dStdSxy + Pow(DiyData[nElement].Sxy, 2d);
                        }
                    }
                }

                if (nCount == 0)
                {
                    Diy.SxyAve = 0d;
                }
                else
                {
                    Diy.SxyAve = dAveSxy / nCount;
                }

                if (nCount < 2)
                {
                    Diy.SxyStd = 0d;
                }
                else
                {
                    Diy.SxyStd = Sqrt((dStdSxy - dAveSxy * dAveSxy / nCount) / (nCount - 1));
                }

                nValidElements = CountValidElements();
                if (nValidElements != 0)
                {

                    var ValidStations = new int[nValidElements];
                    nValidCount = 0;
                    var loopTo1 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo1; nElement++)
                    {
                        if (modSupport.BitGet(RawData[nElement].Flag, 0))
                        {
                            if (!modSupport.BitGet(DiyData[nElement].Flag, 4))
                            {
                                ValidStations[nValidCount] = nElement;
                                nValidCount = nValidCount + 1;
                            }
                        }
                    }

                    nRows = nValidCount - mnRowsForSpread;
                    if (nValidCount == 0)
                    {
                        nRowOffset = Conversion.Int(nElements / 2);
                        DiyData[nRowOffset].SxyMav = 0d;
                    }
                    else if (nRows < 1)
                    {
                        nCount = 0;
                        dAveSxyMav = 0d;
                        nRowOffset = Conversion.Int(nElements / 2);
                        var loopTo4 = nValidElements - 1;
                        for (nValidElement = 0; nValidElement <= loopTo4; nValidElement++)
                        {
                            if (ValidStations[nValidElement] != 0)
                            {
                                if (!modSupport.BitGet(DiyData[ValidStations[nValidElement]].Flag, 4))
                                {
                                    nCount = nCount + 1;
                                    dAveSxyMav = dAveSxyMav + DiyData[ValidStations[nValidElement]].Sxy;
                                }
                            }
                        }
                        DiyData[nRowOffset].SxyMav = dAveSxyMav / nValidCount;
                    }
                    else
                    {
                        var dSxyMav = new double[mnRowsForSpread + 1];
                        var loopTo2 = nRows;
                        for (nRow = 0; nRow <= loopTo2; nRow++)
                        {
                            nCount = 0;
                            dAveSxyMav = 0d;
                            var loopTo3 = mnRowsForSpread - 1;
                            for (nIndex = 0; nIndex <= loopTo3; nIndex++)
                            {
                                if (!modSupport.BitGet(DiyData[ValidStations[nRow + nIndex]].Flag, 4))
                                {
                                    dSxyMav[nIndex] = DiyData[ValidStations[nRow + nIndex]].Sxy;
                                }
                                else
                                {
                                    dSxyMav[nIndex] = 0d;
                                }
                                nCount = nCount + 1;
                                dAveSxyMav = dAveSxyMav + dSxyMav[nIndex];
                            }
                            nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                            nValidElement = ValidStations[nRow + nRowOffset];
                            DiyData[nValidElement].SxyMav = dAveSxyMav / nCount;
                        }
                    }

                    if (nValidCount == 0)
                    {
                        dSxyEst = 0d;
                    }
                    else if (nRows < 1)
                    {
                        dSxyEst = Diy.SxyAve;
                    }
                    else
                    {
                        dSxyEst = DiyData[ValidStations[nRowOffset]].SxyMav;
                    }

                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (DiyData[nElement].SxyMav == 0d)
                        {
                            DiyData[nElement].SxyMav = dSxyEst;
                        }
                        else
                        {
                            dSxyEst = DiyData[nElement].SxyMav;
                        }
                    }

                }
            }

            else
            {

                var loopTo6 = nElements - 1;
                for (nElement = 0; nElement <= loopTo6; nElement++)
                {
                    DiyData[nElement].Sxy = 0d;
                    DiyData[nElement].SxyMav = 0d;
                }

            }

        }

        private void CalcDiyBGMis(ref int nElements)
        {

            int nElement;
            int nBgmCount;
            int nBgmMavCount;

            double dValue;

            nBgmCount = 0;
            nBgmMavCount = 0;

            Diy.BGmAve = 0d;
            Diy.BGmMavAve = 0d;
            Diy.BGmStd = 0d;
            Diy.BGmMavStd = 0d;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                if (mbIfrData)
                {

                    dValue = Sin(RawData[nElement].Inclination) * Sin(DiyData[nElement].AzLc);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref DiyData[nElement].Flag, 5, true);
                        DiyData[nElement].BGm = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref DiyData[nElement].Flag, 5, false);
                        DiyData[nElement].BGm = -DiyData[nElement].dDip / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmCount = nBgmCount + 1;
                            Diy.BGmAve = Diy.BGmAve + DiyData[nElement].BGm;
                            Diy.BGmStd = Diy.BGmStd + Pow(DiyData[nElement].BGm, 2d);
                        }
                    }

                    dValue = Sin(RawData[nElement].Inclination) * Sin(DiyData[nElement].AzLcMAv);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref DiyData[nElement].Flag, 6, true);
                        DiyData[nElement].BGmMav = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref DiyData[nElement].Flag, 6, false);
                        DiyData[nElement].BGmMav = -DiyData[nElement].dDipMav / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmMavCount = nBgmMavCount + 1;
                            Diy.BGmMavAve = Diy.BGmMavAve + DiyData[nElement].BGmMav;
                            Diy.BGmMavStd = Diy.BGmMavStd + Pow(DiyData[nElement].BGmMav, 2d);
                        }
                    }
                }

                else
                {

                    modSupport.BitSet(ref DiyData[nElement].Flag, 5, true);
                    DiyData[nElement].BGm = -modConstant.gcInfinity; // "no IFR"
                    modSupport.BitSet(ref DiyData[nElement].Flag, 6, true);
                    DiyData[nElement].BGmMav = -modConstant.gcInfinity;

                } // "no IFR"

            }

            if (nBgmCount == 0)
            {
                Diy.BGmAve = 0d;
                Diy.BGmStd = 0d;
            }
            else if (nBgmCount == 1)
            {
                Diy.BGmStd = 0d;
                Diy.BGmAve = Diy.BGmAve;
            }
            else
            {
                Diy.BGmStd = Sqrt((Diy.BGmStd - Diy.BGmAve * Diy.BGmAve / nBgmCount) / (nBgmCount - 1));
                Diy.BGmAve = Diy.BGmAve / nBgmCount;
            }

            if (nBgmMavCount == 0)
            {
                Diy.BGmMavAve = 0d;
                Diy.BGmMavStd = 0d;
            }
            else if (nBgmMavCount == 1)
            {
                Diy.BGmMavStd = 0d;
                Diy.BGmMavAve = Diy.BGmMavAve;
            }
            else
            {
                Diy.BGmMavStd = Sqrt((Diy.BGmMavStd - Diy.BGmMavAve * Diy.BGmMavAve / nBgmMavCount) / (nBgmMavCount - 1));
                Diy.BGmMavAve = Diy.BGmMavAve / nBgmMavCount;
            }

        }

        public bool CalculateTxyValues()
        {

            int nElement;
            int nElements;
            int nRows;
            int nRow;
            int nIndex;
            int nQuadType;

            double dSumTxyAzLc;
            double dSeed;
            double dAltSeed;
            double dAltAzSc;

            double dBx1;
            double dBy1;
            double dBz1;
            double dBx2;
            double dBy2;
            double dBz2;

            double dBxCorr;
            double dByCorr;

            double dBc1;
            double dDipc1;
            double ddB1;
            double ddDip1;
            double dBtDip1;

            double dBc2;
            double dDipc2;
            double ddB2;
            double ddDip2;
            double dBtDip2;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                TxyData.add(new clsTxyData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                TxyData[nElement].Flag = RawData[nElement].Flag;
                TxyData[nElement].Depth = RawData[nElement].Depth;

            }

            CalcTxy(ref nElements);

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dBx1 = 0d;
            dBy1 = 0d;
            dBz1 = 0d;
            dBx2 = 0d;
            dBy2 = 0d;
            dBz2 = 0d;

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(TxyData[nElement].Flag, 0))
                {
                    if (TxyData[nElement].dBx + TxyData[nElement].dBy + TxyData[nElement].K != 0d)
                    {
                        nRows = nRows + 1;
                        dBx1 = dBx1 + TxyData[nElement].dBx;
                        dBy1 = dBy1 + TxyData[nElement].dBy;
                        dBz1 = dBz1 + TxyData[nElement].K;
                        dBx2 = dBx2 + Pow(TxyData[nElement].dBx, 2d);
                        dBy2 = dBy2 + Pow(TxyData[nElement].dBy, 2d);
                        dBz2 = dBz2 + Pow(TxyData[nElement].K, 2d);
                    }
                }

            }

            if (nRows == 0)
            {
                return default;
            }

            // ----- average
            Txy.dBxAve = dBx1 / nRows;
            Txy.dByAve = dBy1 / nRows;
            Txy.KAve = dBz1 / nRows;

            // ----- standard deviation
            if (nRows > 1)
            {
                Txy.dBxStd = Sqrt((dBx2 - dBx1 * dBx1 / nRows) / (nRows - 1));
                Txy.dByStd = Sqrt((dBy2 - dBy1 * dBy1 / nRows) / (nRows - 1));
                Txy.KStd = Sqrt((dBz2 - dBz1 * dBz1 / nRows) / (nRows - 1));
            }
            else
            {
                Txy.dBxStd = 0d;
                Txy.dByStd = 0d;
                Txy.KStd = 0d;
            }

            if (Txy.dBxStdx >= Abs(Txy.dBxAvex) | mnValidTxydBx <= 1)
            {
                modSupport.BitSet(ref Txy.Flag, (int)eCazFlags.dBxError, true);
                dBxCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Txy.Flag, (int)eCazFlags.dBxError, false);
                dBxCorr = Txy.dBxAvex;
            }

            if (Txy.dByStdx >= Abs(Txy.dByAvex) | mnValidTxydBy <= 1)
            {
                modSupport.BitSet(ref Txy.Flag, (int)eCazFlags.dByError, true);
                dByCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Txy.Flag, (int)eCazFlags.dByError, false);
                dByCorr = Txy.dByAvex;
            }

            mdTxyBxCorr = new double[nElements + 1];
            mdTxyByCorr = new double[nElements + 1];
            mdTxyBzCorr = new double[nElements + 1];

            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {
                mdTxyBxCorr[nElement] = RawData[nElement].Bx - dBxCorr; // Txy.dBxAvex
                mdTxyByCorr[nElement] = RawData[nElement].By - dByCorr; // Txy.dByAvex
                mdTxyBzCorr[nElement] = RawData[nElement].Bz;
            }

            // ----- use dAzLc2AzSc() to store the running difference between long collar and short collar azimuths
            var dAzLc2AzSc = new double[nElements + 1];

            nRow = 1;
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
            {

                // ----- calculate the raw long collar correction
                TxyData[nElement].AzLc = CalcLcAzm(mdTxyBxCorr[nElement], mdTxyByCorr[nElement], mdTxyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination);

                // ----- if Flag(0) is set then ignore this station
                if (!modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dSeed = TxyData[nElement].AzLc;
                }
                else
                {
                    if (nRow > 1)
                    {
                        nRows = Min(mnRowsForSpread, nRow - 1);
                        dSumTxyAzLc = 0d;
                        var loopTo4 = nRow - 1;
                        for (nIndex = nRow - nRows; nIndex <= loopTo4; nIndex++)
                            dSumTxyAzLc = dSumTxyAzLc + dAzLc2AzSc[nIndex];
                        dSeed = TxyData[nElement].AzLc + dSumTxyAzLc / nRows;
                    }
                    else
                    {
                        dSeed = TxyData[nElement].AzLc;
                    }
                    nRow = nRow + 1;
                }

                // ----- Use the quadrant that minimises the difference between SC azimuth and the LC azimuth
                if (modSupport.BitGet(Txy.Flag, (int)eCazFlags.QuadMin))
                {

                    // ----- calculate the Txy short collar correction
                    TxyData[nElement].AzSc = CalcScAzmSeed(ref mdTxyBxCorr[nElement], ref mdTxyByCorr[nElement], ref mdTxyBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                    if (dSeed < modConstant.gcPi)
                    {
                        dAltSeed = modConstant.gcPiOver2 + (modConstant.gcPiOver2 - dSeed);
                    }
                    else
                    {
                        dAltSeed = modConstant.gc3PiOver2 + (modConstant.gc3PiOver2 - dSeed);
                    }

                    dAltAzSc = CalcScAzm(mdTxyBxCorr[nElement], mdTxyByCorr[nElement], mdTxyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dAltSeed);

                    if (Abs(TxyData[nElement].AzLc - TxyData[nElement].AzSc) > Abs(TxyData[nElement].AzLc - dAltAzSc))
                    {
                        TxyData[nElement].AzSc = dAltAzSc;
                    }
                }

                else
                {

                    // ----- calculate the Txy short collar correction
                    TxyData[nElement].AzSc = CalcScAzm(mdTxyBxCorr[nElement], mdTxyByCorr[nElement], mdTxyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                    // ----- forced quadrant correction (+1 = North, -1 = South)
                    if (modSupport.BitGet(Txy.Flag, (int)eCazFlags.QuadNorth))
                    {
                        nQuadType = 1;
                    }
                    else if (modSupport.BitGet(Txy.Flag, (int)eCazFlags.QuadSouth))
                    {
                        nQuadType = -1;
                    }
                    else    // If BitGet(Txy.Flag, eCazFlags.QuadCalc) Then
                    {
                        nQuadType = 0;
                    }

                    if (nQuadType != 0)
                    {
                        if (!modCalculations.IsSameQuadrant(TxyData[nElement].AzSc, nQuadType))
                        {

                            modSupport.BitSet(ref TxyData[nElement].Flag, 8, true);
                            dSeed = modCalculations.SelectSeed(TxyData[nElement].AzSc, nQuadType);

                            // ----- recalculate the txy short collar correction
                            TxyData[nElement].AzSc = CalcScAzm(mdTxyBxCorr[nElement], mdTxyByCorr[nElement], mdTxyBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                        }
                    }

                }

                // ----- if the row hasn't been set to ignore...
                // dAzLc2AzSc stores the difference between short collar and long collar azimuths
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dAzLc2AzSc[nRow - 1] = TxyData[nElement].AzSc - TxyData[nElement].AzLc;
                }

            }

            // UPGRADE_NOTE: Erase was upgraded to System.Array.Clear. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            Array.Clear(dAzLc2AzSc, 0, dAzLc2AzSc.Length);

            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- calculate each Bc value. This code is derived from the calc_B_dip module
                TxyData[nElement].Bc = CalcBc(ref mdTxyBxCorr[nElement], ref mdTxyByCorr[nElement], ref mdTxyBzCorr[nElement]);

                // ----- calculate each Dipc value. This code is derived from the calc_B_dip module
                TxyData[nElement].Dipc = CalcDipc(ref mdTxyBxCorr[nElement], ref mdTxyByCorr[nElement], ref mdTxyBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref TxyData[nElement].Bc);

                TxyData[nElement].dB = TxyData[nElement].Bc - InputData[nElement].Be;
                TxyData[nElement].dDip = TxyData[nElement].Dipc - InputData[nElement].Dipe;

                // ----- calculate the BtDip value, which is a QC measure combing the accuracy of the measured dip and Btotal values
                TxyData[nElement].BtDip = Sqrt(Pow(TxyData[nElement].dB, 2d) + Pow(TxyData[nElement].dDip * TxyData[nElement].Bc, 2d));

            }

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dBc1 = 0d;
            dDipc1 = 0d;
            ddB1 = 0d;
            ddDip1 = 0d;
            dBtDip1 = 0d;

            dBc2 = 0d;
            dDipc2 = 0d;
            ddB2 = 0d;
            ddDip2 = 0d;
            dBtDip2 = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(TxyData[nElement].Flag, 0))
                {
                    nRows = nRows + 1;
                    dBc1 = dBc1 + TxyData[nElement].Bc;
                    dDipc1 = dDipc1 + TxyData[nElement].Dipc;
                    ddB1 = ddB1 + TxyData[nElement].dB;
                    ddDip1 = ddDip1 + TxyData[nElement].dDip;
                    dBtDip1 = dBtDip1 + TxyData[nElement].BtDip;

                    dBc2 = dBc2 + Pow(TxyData[nElement].Bc, 2d);
                    dDipc2 = dDipc2 + Pow(TxyData[nElement].Dipc, 2d);
                    ddB2 = ddB2 + Pow(TxyData[nElement].dB, 2d);
                    ddDip2 = ddDip2 + Pow(TxyData[nElement].dDip, 2d);
                    dBtDip2 = dBtDip2 + Pow(TxyData[nElement].BtDip, 2d);
                }

            }

            // ----- average
            Txy.BcAve = dBc1 / nRows;
            Txy.DipcAve = dDipc1 / nRows;
            Txy.dBAve = ddB1 / nRows;
            Txy.dDipAve = ddDip1 / nRows;
            Txy.BtDipAve = dBtDip1 / nRows;

            // ----- standard deviation
            if (nRows > 1)
            {
                Txy.BcStd = Sqrt((dBc2 - dBc1 * dBc1 / nRows) / (nRows - 1));
                Txy.DipcStd = Sqrt((dDipc2 - dDipc1 * dDipc1 / nRows) / (nRows - 1));
                Txy.dBStd = Sqrt((ddB2 - ddB1 * ddB1 / nRows) / (nRows - 1));
                Txy.dDipStd = Sqrt((ddDip2 - ddDip1 * ddDip1 / nRows) / (nRows - 1));
                Txy.BtDipStd = Sqrt((dBtDip2 - dBtDip1 * dBtDip1 / nRows) / (nRows - 1));
            }
            else
            {
                Txy.BcStd = 0d;
                Txy.DipcStd = 0d;
                Txy.dBStd = 0d;
                Txy.dDipStd = 0d;
                Txy.BtDipStd = 0d;
            }

            CalcTxyMav(ref nElements);

            if (mbDoBGMisCalcs)
            {
                CalcTxyBGMis(ref nElements);
            }

            CalcTxySxy(ref nElements);

            // ----- apply north corrections
            switch (mnNorthRef)
            {

                // ----- magnetic north reference
                case (int)modGlobal.eNorthRef.MagneticNorth:
                    {
                        var loopTo7 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo7; nElement++)
                        {
                            TxyData[nElement].AzScTrue = TxyData[nElement].AzSc;
                            TxyData[nElement].AzLcTrue = TxyData[nElement].AzLc;
                            TxyData[nElement].AzLcMavTrue = TxyData[nElement].AzLcMAv;
                        }

                        break;
                    }

                // ----- true north reference
                case (int)modGlobal.eNorthRef.TrueNorth:
                    {
                        var loopTo8 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo8; nElement++)
                        {
                            TxyData[nElement].AzScTrue = modCalculations.AzmVal(TxyData[nElement].AzSc + InputData[nElement].Decle);
                            TxyData[nElement].AzLcTrue = modCalculations.AzmVal(TxyData[nElement].AzLc + InputData[nElement].Decle);
                            TxyData[nElement].AzLcMavTrue = modCalculations.AzmVal(TxyData[nElement].AzLcMAv + InputData[nElement].Decle);

                            // ----- grid north reference
                        }

                        break;
                    }

                default:
                    {
                        var loopTo9 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo9; nElement++)
                        {
                            TxyData[nElement].AzScTrue = modCalculations.AzmVal(TxyData[nElement].AzSc + InputData[nElement].Decle - mdConvergence);
                            TxyData[nElement].AzLcTrue = modCalculations.AzmVal(TxyData[nElement].AzLc + InputData[nElement].Decle - mdConvergence);
                            TxyData[nElement].AzLcMavTrue = modCalculations.AzmVal(TxyData[nElement].AzLcMAv + InputData[nElement].Decle - mdConvergence);
                        }

                        break;
                    }

            }

            // ----- calculate the maximum and minimum limits
            var loopTo10 = nElements - 1;
            for (nElement = 0; nElement <= loopTo10; nElement++)
            {
                TxyData[nElement].dBxMax = TxyData[nElement].dBx + TxyData[nElement].dBxAcc;
                TxyData[nElement].dBxMin = TxyData[nElement].dBx - TxyData[nElement].dBxAcc;
                TxyData[nElement].dByMax = TxyData[nElement].dBy + TxyData[nElement].dByAcc;
                TxyData[nElement].dByMin = TxyData[nElement].dBy - TxyData[nElement].dByAcc;
            }

            return default;

        }

        public bool CalculateSfeValues()
        {

            int nElement;
            int nElements;
            int nRow;
            int nRows;
            int nIndex;
            int nQuadType;

            double dSumSfeAzLc;
            double dSeed;
            double dAltSeed;
            double dAltAzSc;

            double dBx1;
            double dBy1;
            double dBz1;
            double Sx1;
            double Sy1;

            double dBx2;
            double dBy2;
            double dBz2;
            double Sx2;
            double Sy2;

            double dBc1;
            double dDipc1;
            double ddB1;
            double ddDip1;
            double dBtDip1;

            double dBc2;
            double dDipc2;
            double ddB2;
            double ddDip2;
            double dBtDip2;

            double dBxCorr;
            double dByCorr;
            double dSxCorr;
            double dSyCorr;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            if (mbIfrData)
            {

                nElements = RawData.Count;

                // ----- for each element in the array...
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {

                    // ----- transfer the values from the Input array to the Raw array
                    SfeData.add(new clsSfeData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                    SfeData[nElement].Flag = RawData[nElement].Flag;
                    SfeData[nElement].Depth = RawData[nElement].Depth;

                }

                CalcSfe(ref nElements);
                if (mbCancelled)
                    return default;

                // ----- calculate the average and standard deviation values for each column
                nRows = 0;
                dBx1 = 0d;
                dBy1 = 0d;
                dBz1 = 0d;
                Sx1 = 0d;
                Sy1 = 0d;

                dBx2 = 0d;
                dBy2 = 0d;
                dBz2 = 0d;
                Sx2 = 0d;
                Sy2 = 0d;

                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {

                    // ----- if Flag(0) is set then ignore this station
                    if (modSupport.BitGet(SfeData[nElement].Flag, 0))
                    {
                        if (SfeData[nElement].dBx + SfeData[nElement].dBy + SfeData[nElement].dBz != 0d)
                        {
                            nRows = nRows + 1;
                            dBx1 = dBx1 + SfeData[nElement].dBx;
                            dBy1 = dBy1 + SfeData[nElement].dBy;
                            dBz1 = dBz1 + SfeData[nElement].dBz;
                            Sx1 = Sx1 + SfeData[nElement].Sx;
                            Sy1 = Sy1 + SfeData[nElement].Sy;
                            dBx2 = dBx2 + Pow(SfeData[nElement].dBx, 2d);
                            dBy2 = dBy2 + Pow(SfeData[nElement].dBy, 2d);
                            dBz2 = dBz2 + Pow(SfeData[nElement].dBz, 2d);
                            Sx2 = Sx2 + Pow(SfeData[nElement].Sx, 2d);
                            Sy2 = Sy2 + Pow(SfeData[nElement].Sy, 2d);
                        }
                    }

                }

                if (nRows == 0)
                {
                    mbIfrData = false;
                    return default;
                }

                // ----- average
                Sfe.dBxAve = dBx1 / nRows;
                Sfe.dByAve = dBy1 / nRows;
                Sfe.dBzAve = dBz1 / nRows;
                Sfe.SxAve = Sx1 / nRows;
                Sfe.SyAve = Sy1 / nRows;

                // ----- standard deviation
                if (nRows > 1)
                {
                    Sfe.dBxStd = Sqrt((dBx2 - Pow(dBx1, 2d) / nRows) / (nRows - 1));
                    Sfe.dByStd = Sqrt((dBy2 - Pow(dBy1, 2d) / nRows) / (nRows - 1));
                    Sfe.dBzStd = Sqrt((dBz2 - Pow(dBz1, 2d) / nRows) / (nRows - 1));
                    Sfe.SxStd = Sqrt((Sx2 - Pow(Sx1, 2d) / nRows) / (nRows - 1));
                    Sfe.SyStd = Sqrt((Sy2 - Pow(Sy1, 2d) / nRows) / (nRows - 1));
                }
                else
                {
                    Sfe.dBxStd = 0d;
                    Sfe.dByStd = 0d;
                    Sfe.dBzStd = 0d;
                    Sfe.SxStd = 0d;
                    Sfe.SyStd = 0d;
                }

                if (Sfe.dBxStdx >= Abs(Sfe.dBxAvex) | mnValidSfedBx <= 1)
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.dBxError, true);
                    dBxCorr = 0d;
                }
                else
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.dBxError, false);
                    dBxCorr = Sfe.dBxAvex;
                }

                if (Sfe.dByStdx >= Abs(Sfe.dByAvex) | mnValidSfedBy <= 1)
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.dByError, true);
                    dByCorr = 0d;
                }
                else
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.dByError, false);
                    dByCorr = Sfe.dByAvex;
                }

                if (Sfe.SxStdx >= Abs(Sfe.SxAvex) | mnValidSfeSx <= 1)
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.SxError, true);
                    dSxCorr = 0d;
                }
                else
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.SxError, false);
                    dSxCorr = Sfe.SxAvex;
                }

                if (Sfe.SyStdx >= Abs(Sfe.SyAvex) | mnValidSfeSy <= 1)
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.SyError, true);
                    dSyCorr = 0d;
                }
                else
                {
                    modSupport.BitSet(ref Sfe.Flag, (int)eCazFlags.SyError, false);
                    dSyCorr = Sfe.SyAvex;
                }

                mdSfeBxCorr = new double[nElements + 1];
                mdSfeByCorr = new double[nElements + 1];
                mdSfeBzCorr = new double[nElements + 1];

                var loopTo2 = nElements - 1;
                for (nElement = 0; nElement <= loopTo2; nElement++)
                {
                    mdSfeBxCorr[nElement] = (RawData[nElement].Bx - dBxCorr) / (1d + 0.01d * dSxCorr);
                    mdSfeByCorr[nElement] = (RawData[nElement].By - dByCorr) / (1d + 0.01d * dSyCorr);
                    mdSfeBzCorr[nElement] = RawData[nElement].Bz - Sfe.dBzAve;
                }

                // ----- use dAzLc2AzSc() to store the running difference between long collar and short collar azimuths
                var dAzLc2AzSc = new double[nElements + 1];

                nRow = 1;
                var loopTo3 = nElements - 1;
                for (nElement = 0; nElement <= loopTo3; nElement++)
                {

                    // ----- calculate the raw long collar correction
                    SfeData[nElement].AzLc = CalcLcAzm(mdSfeBxCorr[nElement], mdSfeByCorr[nElement], mdSfeBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination); // =  150.127847136719

                    // ----- if Flag(0) is set then ignore this station
                    if (!modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        dSeed = SfeData[nElement].AzLc;
                    }
                    else
                    {
                        if (nRow > 1)
                        {
                            nRows = Min(mnRowsForSpread, nRow - 1);
                            dSumSfeAzLc = 0d;
                            var loopTo4 = nRow - 1;
                            for (nIndex = nRow - nRows; nIndex <= loopTo4; nIndex++)
                                dSumSfeAzLc = dSumSfeAzLc + dAzLc2AzSc[nIndex];
                            dSeed = SfeData[nElement].AzLc + dSumSfeAzLc / nRows;
                        }
                        else
                        {
                            dSeed = SfeData[nElement].AzLc;
                        }
                        nRow = nRow + 1;
                    }

                    // ----- Use the quadrant that minimises the difference between SC azimuth and the LC azimuth
                    if (modSupport.BitGet(Sfe.Flag, (int)eCazFlags.QuadMin))
                    {

                        // ----- calculate the SFE short collar correction
                        SfeData[nElement].AzSc = CalcScAzmSeed(ref mdSfeBxCorr[nElement], ref mdSfeByCorr[nElement], ref mdSfeBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                        if (dSeed < modConstant.gcPi)
                        {
                            dAltSeed = modConstant.gcPiOver2 + (modConstant.gcPiOver2 - dSeed);
                        }
                        else
                        {
                            dAltSeed = modConstant.gc3PiOver2 + (modConstant.gc3PiOver2 - dSeed);
                        }

                        dAltAzSc = CalcScAzm(mdSfeBxCorr[nElement], mdSfeByCorr[nElement], mdSfeBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dAltSeed);

                        if (Abs(SfeData[nElement].AzLc - SfeData[nElement].AzSc) > Abs(SfeData[nElement].AzLc - dAltAzSc))
                        {
                            SfeData[nElement].AzSc = dAltAzSc;
                        }
                    }

                    else
                    {

                        // ----- calculate the SFE short collar correction
                        SfeData[nElement].AzSc = CalcScAzm(mdSfeBxCorr[nElement], mdSfeByCorr[nElement], mdSfeBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                        // ----- forced quadrant correction (+1 = North, -1 = South)
                        if (modSupport.BitGet(Sfe.Flag, (int)eCazFlags.QuadNorth))
                        {
                            nQuadType = 1;
                        }
                        else if (modSupport.BitGet(Sfe.Flag, (int)eCazFlags.QuadSouth))
                        {
                            nQuadType = -1;
                        }
                        else
                        {
                            nQuadType = 0;
                        }

                        if (nQuadType != 0)
                        {
                            if (!modCalculations.IsSameQuadrant(SfeData[nElement].AzSc, nQuadType))
                            {

                                modSupport.BitSet(ref SfeData[nElement].Flag, 8, true);
                                dSeed = modCalculations.SelectSeed(SfeData[nElement].AzSc, nQuadType);

                                // ----- recalculate the sfe short collar correction
                                SfeData[nElement].AzSc = CalcScAzm(mdSfeBxCorr[nElement], mdSfeByCorr[nElement], mdSfeBzCorr[nElement], RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                            }
                        }

                    }

                    // ----- if the row hasn't been set to ignore...
                    // dAzLc2AzSc stores the difference between short collar and long collar azimuths
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        dAzLc2AzSc[nRow - 1] = SfeData[nElement].AzSc - SfeData[nElement].AzLc;
                    }

                }

                // UPGRADE_NOTE: Erase was upgraded to System.Array.Clear. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
                Array.Clear(dAzLc2AzSc, 0, dAzLc2AzSc.Length);

                var loopTo5 = nElements - 1;
                for (nElement = 0; nElement <= loopTo5; nElement++)
                {
                    // ----- calculate each Bc value. This code is derived from the calc_B_dip module
                    SfeData[nElement].Bc = CalcBc(ref mdSfeBxCorr[nElement], ref mdSfeByCorr[nElement], ref mdSfeBzCorr[nElement]);

                    // ----- calculate each Dipc value. This code is derived from the calc_B_dip module
                    SfeData[nElement].Dipc = CalcDipc(ref mdSfeBxCorr[nElement], ref mdSfeByCorr[nElement], ref mdSfeBzCorr[nElement], ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref SfeData[nElement].Bc);

                    SfeData[nElement].dB = SfeData[nElement].Bc - InputData[nElement].Be;
                    SfeData[nElement].dDip = SfeData[nElement].Dipc - InputData[nElement].Dipe;

                    // ----- calculate the BtDip value, which is a QC measure combing the accuracy of the measured dip and Btotal values
                    SfeData[nElement].BtDip = Sqrt(Pow(SfeData[nElement].dB, 2d) + Pow(SfeData[nElement].dDip * SfeData[nElement].Bc, 2d));

                }

                // ----- calculate the average and standard deviation values for each column
                nRows = 0;
                dBc1 = 0d;
                dDipc1 = 0d;
                ddB1 = 0d;
                ddDip1 = 0d;
                dBtDip1 = 0d;

                dBc2 = 0d;
                dDipc2 = 0d;
                ddB2 = 0d;
                ddDip2 = 0d;
                dBtDip2 = 0d;

                var loopTo6 = nElements - 1;
                for (nElement = 0; nElement <= loopTo6; nElement++)
                {

                    // ----- if Flag(0) is set then ignore this station
                    if (modSupport.BitGet(SfeData[nElement].Flag, 0))
                    {
                        nRows = nRows + 1;
                        dBc1 = dBc1 + SfeData[nElement].Bc;
                        dDipc1 = dDipc1 + SfeData[nElement].Dipc;
                        ddB1 = ddB1 + SfeData[nElement].dB;
                        ddDip1 = ddDip1 + SfeData[nElement].dDip;
                        dBtDip1 = dBtDip1 + SfeData[nElement].BtDip;

                        dBc2 = dBc2 + Pow(SfeData[nElement].Bc, 2d);
                        dDipc2 = dDipc2 + Pow(SfeData[nElement].Dipc, 2d);
                        ddB2 = ddB2 + Pow(SfeData[nElement].dB, 2d);
                        ddDip2 = ddDip2 + Pow(SfeData[nElement].dDip, 2d);
                        dBtDip2 = dBtDip2 + Pow(SfeData[nElement].BtDip, 2d);
                    }

                }

                // ----- average
                Sfe.BcAve = dBc1 / nRows;
                Sfe.DipcAve = dDipc1 / nRows;
                Sfe.dBAve = ddB1 / nRows;
                Sfe.dDipAve = ddDip1 / nRows;
                Sfe.BtDipAve = dBtDip1 / nRows;

                // ----- standard deviation
                if (nRows > 1)
                {
                    Sfe.BcStd = Sqrt((dBc2 - dBc1 * dBc1 / nRows) / (nRows - 1));
                    Sfe.DipcStd = Sqrt((dDipc2 - dDipc1 * dDipc1 / nRows) / (nRows - 1));
                    Sfe.dBStd = Sqrt((ddB2 - ddB1 * ddB1 / nRows) / (nRows - 1));
                    Sfe.dDipStd = Sqrt((ddDip2 - ddDip1 * ddDip1 / nRows) / (nRows - 1));
                    Sfe.BtDipStd = Sqrt((dBtDip2 - dBtDip1 * dBtDip1 / nRows) / (nRows - 1));
                }
                else
                {
                    Sfe.BcStd = 0d;
                    Sfe.DipcStd = 0d;
                    Sfe.dBStd = 0d;
                    Sfe.dDipStd = 0d;
                    Sfe.BtDipStd = 0d;
                }

                CalcSfeMav(ref nElements);

                if (mbDoBGMisCalcs)
                {
                    CalcSfeBGMis(ref nElements);
                }

                // ----- apply north corrections
                switch (mnNorthRef)
                {

                    // ----- magnetic north reference
                    case (int)modGlobal.eNorthRef.MagneticNorth:
                        {
                            var loopTo7 = nElements - 1;
                            for (nElement = 0; nElement <= loopTo7; nElement++)
                            {
                                SfeData[nElement].AzScTrue = SfeData[nElement].AzSc;
                                SfeData[nElement].AzLcTrue = SfeData[nElement].AzLc;
                                SfeData[nElement].AzLcMavTrue = SfeData[nElement].AzLcMAv;
                            }

                            break;
                        }

                    // ----- true north reference
                    case (int)modGlobal.eNorthRef.TrueNorth:
                        {
                            var loopTo8 = nElements - 1;
                            for (nElement = 0; nElement <= loopTo8; nElement++)
                            {
                                SfeData[nElement].AzScTrue = modCalculations.AzmVal(SfeData[nElement].AzSc + InputData[nElement].Decle);
                                SfeData[nElement].AzLcTrue = modCalculations.AzmVal(SfeData[nElement].AzLc + InputData[nElement].Decle);
                                SfeData[nElement].AzLcMavTrue = modCalculations.AzmVal(SfeData[nElement].AzLcMAv + InputData[nElement].Decle);

                                // ----- grid north reference
                            }

                            break;
                        }

                    default:
                        {
                            var loopTo9 = nElements - 1;
                            for (nElement = 0; nElement <= loopTo9; nElement++)
                            {
                                SfeData[nElement].AzScTrue = modCalculations.AzmVal(SfeData[nElement].AzSc + InputData[nElement].Decle - mdConvergence);
                                SfeData[nElement].AzLcTrue = modCalculations.AzmVal(SfeData[nElement].AzLc + InputData[nElement].Decle - mdConvergence);
                                SfeData[nElement].AzLcMavTrue = modCalculations.AzmVal(SfeData[nElement].AzLcMAv + InputData[nElement].Decle - mdConvergence);
                            }

                            break;
                        }

                }

                // ----- calculate the maximum and minimum limits
                var loopTo10 = nElements - 1;
                for (nElement = 0; nElement <= loopTo10; nElement++)
                {
                    SfeData[nElement].dBxMax = SfeData[nElement].dBx + SfeData[nElement].dBxAcc;
                    SfeData[nElement].dBxMin = SfeData[nElement].dBx - SfeData[nElement].dBxAcc;
                    SfeData[nElement].dByMax = SfeData[nElement].dBy + SfeData[nElement].dByAcc;
                    SfeData[nElement].dByMin = SfeData[nElement].dBy - SfeData[nElement].dByAcc;

                    SfeData[nElement].SxMax = SfeData[nElement].Sx + SfeData[nElement].SxAcc;
                    SfeData[nElement].SxMin = SfeData[nElement].Sx - SfeData[nElement].SxAcc;
                    SfeData[nElement].SyMax = SfeData[nElement].Sy + SfeData[nElement].SyAcc;
                    SfeData[nElement].SyMin = SfeData[nElement].Sy - SfeData[nElement].SyAcc;
                }

            }

            return default;

        }

        private void CalcSfeBGMis(ref int nElements)
        {

            int nElement;
            int nBgmCount;
            int nBgmMavCount;

            double dValue;

            nBgmCount = 0;
            nBgmMavCount = 0;

            Sfe.BGmAve = 0d;
            Sfe.BGmMavAve = 0d;
            Sfe.BGmStd = 0d;
            Sfe.BGmMavStd = 0d;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                if (mbIfrData)
                {

                    dValue = Sin(RawData[nElement].Inclination) * Sin(SfeData[nElement].AzLc);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref SfeData[nElement].Flag, 5, true);
                        SfeData[nElement].BGm = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref SfeData[nElement].Flag, 5, false);
                        SfeData[nElement].BGm = -SfeData[nElement].dDip / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmCount = nBgmCount + 1;
                            Sfe.BGmAve = Sfe.BGmAve + SfeData[nElement].BGm;
                            Sfe.BGmStd = Sfe.BGmStd + Pow(SfeData[nElement].BGm, 2d);
                        }
                    }

                    dValue = Sin(RawData[nElement].Inclination) * Sin(SfeData[nElement].AzLcMAv);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref SfeData[nElement].Flag, 6, true);
                        SfeData[nElement].BGmMav = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref SfeData[nElement].Flag, 6, false);
                        SfeData[nElement].BGmMav = -SfeData[nElement].dDipMav / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmMavCount = nBgmMavCount + 1;
                            Sfe.BGmMavAve = Sfe.BGmMavAve + SfeData[nElement].BGmMav;
                            Sfe.BGmMavStd = Sfe.BGmMavStd + Pow(SfeData[nElement].BGmMav, 2d);
                        }
                    }
                }

                else
                {

                    modSupport.BitSet(ref SfeData[nElement].Flag, 5, true);
                    SfeData[nElement].BGm = -modConstant.gcInfinity; // "no IFR"
                    modSupport.BitSet(ref SfeData[nElement].Flag, 6, true);
                    SfeData[nElement].BGmMav = -modConstant.gcInfinity;

                } // "no IFR"

            }

            if (nBgmCount <= 1)
            {
                Sfe.BGmAve = 0d;
                Sfe.BGmStd = 0d;
            }
            else
            {
                Sfe.BGmStd = Sqrt((Sfe.BGmStd - Sfe.BGmAve * Sfe.BGmAve / nBgmCount) / (nBgmCount - 1));
                Sfe.BGmAve = Sfe.BGmAve / nBgmCount;
            }

            if (nBgmMavCount <= 1)
            {
                Sfe.BGmMavAve = 0d;
                Sfe.BGmMavStd = 0d;
            }
            else
            {
                Sfe.BGmMavStd = Sqrt((Sfe.BGmMavStd - Sfe.BGmMavAve * Sfe.BGmMavAve / nBgmMavCount) / (nBgmMavCount - 1));
                Sfe.BGmMavAve = Sfe.BGmMavAve / nBgmMavCount;
            }

        }

        private void CalcSfe(ref int nElements)
        {

            var bSuccess = default(bool);

            int nElement;
            int nRow;
            int nRows;
            int nRowOffset;
            int nValidCount;
            int nValidElement;
            int nValidElements;
            int nRowsForSpread;
            var nMinNst = default(int);

            double dBzEst;
            double dBx;
            double dBy;
            var dBz = default(double);
            double dSx;
            double dSy;
            double dStudentT;

            double[] dMagErr = null;
            double[] dAccVals = null;

            string sMsg;

            if (mbIfrData)
            {

                nValidElements = CountValidElements();

                if (nValidElements < mcRowsForCalcs)
                {
                    sMsg = "Insufficient data to perform SFE calculations." + Environment.NewLine + "A minimum of " + mcRowsForCalcs + " survey stations are necessary";
                    modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
                }
                else
                {

                    nRowsForSpread = Max(mnRowsForSpread, nMinNst);
                    // UPGRADE_WARNING: Lower bound of array ValidStations was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                    var ValidStations = new int[nValidElements + 1];

                    nValidCount = 0;
                    var loopTo = nElements - 1;
                    for (nElement = 0; nElement <= loopTo; nElement++)
                    {
                        if (modSupport.BitGet(RawData[nElement].Flag, 0))
                        {
                            ValidStations[nValidCount] = nElement;
                            nValidCount = nValidCount + 1;
                        }
                    }

                    nRows = nValidElements - nRowsForSpread + 1;
                    nRowOffset = Conversion.Int(nRowsForSpread / 2);

                    var dRgbData = new double[nRowsForSpread, 7];
                    var dRBe = new double[nRowsForSpread];
                    var dRDipe = new double[nRowsForSpread];

                    mnValidSfedBx = 0;
                    mnValidSfedBy = 0;
                    mnValidSfeSx = 0;
                    mnValidSfeSy = 0;
                    dBx = 0d;
                    dBy = 0d;
                    dSx = 0d;
                    dSy = 0d;

                    dStudentT = modMathFuncs.TInv_dist(0.05d, nRowsForSpread - 5);

                    var loopTo1 = nRows - 1;
                    for (nRow = 0; nRow <= loopTo1; nRow++)
                    {

                        var loopTo2 = nRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo2; nElement++)
                        {
                            dRDipe[nElement] = InputData[ValidStations[nRow + nElement]].Dipe;
                            dRBe[nElement] = InputData[ValidStations[nRow + nElement]].Be;
                            dRgbData[nElement, 1] = RawData[ValidStations[nRow + nElement]].Gx;
                            dRgbData[nElement, 2] = RawData[ValidStations[nRow + nElement]].Gy;
                            dRgbData[nElement, 3] = RawData[ValidStations[nRow + nElement]].Gz;
                            dRgbData[nElement, 4] = RawData[ValidStations[nRow + nElement]].Bx;
                            dRgbData[nElement, 5] = RawData[ValidStations[nRow + nElement]].By;
                            dRgbData[nElement, 6] = RawData[ValidStations[nRow + nElement]].Bz;
                        }

                        nValidElement = ValidStations[nRow + nRowOffset];
                        dBzEst = RawData[nValidElement].dBzMAv;
                        CalcMagErrors(ref dRgbData, ref dRBe, ref dRDipe, ref nRowsForSpread, ref dBzEst, ref bSuccess, ref dMagErr, ref dAccVals);

                        if (mbCancelled)
                            return;

                        if (bSuccess)
                        {
                            SfeData[nValidElement].dBx = dMagErr[1];
                            SfeData[nValidElement].dBy = dMagErr[2];
                            SfeData[nValidElement].dBz = dMagErr[3];
                            SfeData[nValidElement].Sx = dMagErr[4];
                            SfeData[nValidElement].Sy = dMagErr[5];

                            SfeData[nValidElement].dBxAcc = dAccVals[1];
                            SfeData[nValidElement].dByAcc = dAccVals[2];
                            SfeData[nValidElement].dBzAcc = dAccVals[3];
                            SfeData[nValidElement].SxAcc = dAccVals[4];
                            SfeData[nValidElement].SyAcc = dAccVals[5];

                            if (SfeData[nValidElement].dBxAcc * dStudentT > Abs(SfeData[nValidElement].dBx))
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 1, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 1, false);
                                dBx = (dBx + Pow(Sfe.dBxAvex - SfeData[nValidElement].dBx, 2d) / (mnValidSfedBx + 1)) * mnValidSfedBx / (mnValidSfedBx + 1);
                                Sfe.dBxAvex = (mnValidSfedBx * Sfe.dBxAvex + SfeData[nValidElement].dBx) / (mnValidSfedBx + 1);
                                mnValidSfedBx = mnValidSfedBx + 1;
                            }

                            if (SfeData[nValidElement].dByAcc * dStudentT > Abs(SfeData[nValidElement].dBy))
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 2, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 2, false);
                                dBy = (dBy + Pow(Sfe.dByAvex - SfeData[nValidElement].dBy, 2d) / (mnValidSfedBy + 1)) * mnValidSfedBy / (mnValidSfedBy + 1);
                                Sfe.dByAvex = (mnValidSfedBy * Sfe.dByAvex + SfeData[nValidElement].dBy) / (mnValidSfedBy + 1);
                                mnValidSfedBy = mnValidSfedBy + 1;
                            }

                            // Map SfedBz to Mean All 
                            if (SfeData[nValidElement].dBzAcc * dStudentT > Abs(SfeData[nValidElement].dBz))
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 5, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 5, false);
                                dBz = (dBz + Pow(Sfe.dBzAve - SfeData[nValidElement].dBz, 2d) / (mnValidSfedBz + 1)) * mnValidSfedBz / (mnValidSfedBz + 1);
                                Sfe.dBzAve = (mnValidSfedBz * Sfe.dBzAve + SfeData[nValidElement].dBz) / (mnValidSfedBz + 1);
                                mnValidSfedBz = mnValidSfedBz + 1;
                            }

                            if (SfeData[nValidElement].SxAcc * dStudentT > Abs(SfeData[nValidElement].Sx))
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 3, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 3, false);
                                dSx = (dSx + Pow(Sfe.SxAvex - SfeData[nValidElement].Sx, 2d) / (mnValidSfeSx + 1)) * mnValidSfeSx / (mnValidSfeSx + 1);
                                Sfe.SxAvex = (mnValidSfeSx * Sfe.SxAvex + SfeData[nValidElement].Sx) / (mnValidSfeSx + 1);
                                mnValidSfeSx = mnValidSfeSx + 1;
                            }

                            if (SfeData[nValidElement].SyAcc * dStudentT > Abs(SfeData[nValidElement].Sy))
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 4, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref SfeData[nValidElement].Flag, 4, false);
                                dSy = (dSy + Pow(Sfe.SyAvex - SfeData[nValidElement].Sy, 2d) / (mnValidSfeSy + 1)) * mnValidSfeSy / (mnValidSfeSy + 1);
                                Sfe.SyAvex = (mnValidSfeSy * Sfe.SyAvex + SfeData[nValidElement].Sy) / (mnValidSfeSy + 1);
                                mnValidSfeSy = mnValidSfeSy + 1;
                            }
                        }

                    }

                    if (mnValidSfedBx > 1)
                    {
                        Sfe.dBxStdx = Sqrt(dBx * mnValidSfedBx / (mnValidSfedBx - 1));
                    }
                    else
                    {
                        Sfe.dBxStdx = 0d;
                    }

                    if (mnValidSfedBy > 1)
                    {
                        Sfe.dByStdx = Sqrt(dBy * mnValidSfedBy / (mnValidSfedBy - 1));
                    }
                    else
                    {
                        Sfe.dByStdx = 0d;
                    }

                    if (mnValidSfeSx > 1)
                    {
                        Sfe.SxStdx = Sqrt(dSx * mnValidSfeSx / (mnValidSfeSx - 1));
                    }
                    else
                    {
                        Sfe.SxStdx = 0d;
                    }

                    if (mnValidSfeSy > 1)
                    {
                        Sfe.SyStdx = Sqrt(dSy * mnValidSfeSy / (mnValidSfeSy - 1));
                    }
                    else
                    {
                        Sfe.SyStdx = 0d;
                    }

                }

            }

        }

        private void CalcMagErrors(ref double[,] RGBData, ref double[] rBe, ref double[] RDipe, ref int Nst, ref double Est_dBz, ref bool ErrCalc, ref double[] BErrors, ref double[] BAcc)
        {

            const double Precision = 0.000001d;
            // Const rad As Double = 3.141592654 / 180

            int Index;
            double Bnc;
            double Bvc;
            double Ben;
            double Bev;
            double Be;
            double dBn;
            double dBv;
            double F;
            double Fmin;
            double Gtot;
            double Gx;
            double Gy;
            double Gz;
            double Bx;
            double By;
            double Bz;
            double Bc;
            double dBx;
            double dBy;
            double dBz;
            double Sx;
            double Sy;
            double StdErr;
            double dVdx;
            double dVdy;
            double dVdz;
            double dVSx;
            double dVSy;
            double dNdx;
            double dNdy;
            double dNdz;
            double dNSx;
            double dNSy;
            double d2VdxSx;
            double d2VdySy;
            double d2Ndxx;
            double d2Ndxy;
            double d2Ndxz;
            double d2NdxSx;
            double d2NdxSy;
            double d2Ndyy;
            double d2Ndyz;
            double d2NdySx;
            double d2NdySy;
            double d2Ndzz;
            double d2NdzSx;
            double d2NdzSy;
            double d2NSxSx;
            double d2NSxSy;
            double d2NSySy;
            double dFdx;
            double dFdy;
            double dFdz;
            double dFSx;
            double dFSy;
            double d2Fdxx;
            double d2Fdxy;
            double d2Fdxz;
            double d2FdxSx;
            double d2FdxSy;
            double d2Fdyy;
            double d2Fdyz;
            double d2FdySx;
            double d2FdySy;
            double d2Fdzz;
            double d2FdzSx;
            double d2FdzSy;
            double d2FSxSx;
            double d2FSxSy;
            double d2FSySy;

            var H = new double[6, 6];
            double[,] HInv;
            var G = new double[6, 6];
            double[,] ErrVec;
            double E, Eprev;
            double dDip;
            double fac;
            bool Converged;
            bool ErrOccurred;
            int nIterations;
            int i;
            int j;

            string sMsg;

            BErrors = new double[6];
            BAcc = new double[6];

            ErrCalc = false;
            Converged = false;
            ErrOccurred = false;
            nIterations = 0;
            Eprev = 1000.0d;
            dBx = 0d;
            dBy = 0d;
            dBz = Est_dBz;
            Sx = 0d;
            Sy = 0d;

            do
            {
                for (i = 1; i <= 5; i++)
                {
                    G[i, 1] = 0d;
                    for (j = 1; j <= 5; j++)
                        H[i, j] = 0.0d;
                }
                Fmin = 0.0d;

                var loopTo = Nst - 1;
                for (Index = 0; Index <= loopTo; Index++)
                {
                    Gtot = Sqrt(Pow(RGBData[Index, 1], 2d) + Pow(RGBData[Index, 2], 2d) + Pow(RGBData[Index, 3], 2d));
                    if (Gtot == 0d)
                        Gtot = 1d;
                    Gx = RGBData[Index, 1] / Gtot;
                    Gy = RGBData[Index, 2] / Gtot;
                    Gz = RGBData[Index, 3] / Gtot;
                    Bx = (RGBData[Index, 4] - dBx) / (1d + Sx);
                    By = (RGBData[Index, 5] - dBy) / (1d + Sy);
                    Bz = RGBData[Index, 6] - dBz;
                    Bc = Sqrt(Bx * Bx + By * By + Bz * Bz);
                    Bvc = CalcBv(ref Gx, ref Gy, ref Gz, ref Bx, ref By, ref Bz);
                    Bnc = Sqrt(Pow(Bc, 2d) - Pow(Bvc, 2d));
                    Be = rBe[Index];
                    Ben = Be * Cos(RDipe[Index]);
                    Bev = Be * Sin(RDipe[Index]);
                    dBn = Bnc - Ben;
                    dBv = Bvc - Bev;
                    dDip = modSupport.Angle(Bnc, Bvc) - RDipe[Index];
                    F = Pow(Bc, 2d) + Pow(Be, 2d) - 2d * Bc * Be * Cos(dDip);

                    dVdx = Gx;
                    dVdy = Gy;
                    dVdz = Gz;
                    dVSx = Bx * Gx;
                    dVSy = By * Gy;
                    d2VdxSx = Gx;
                    d2VdySy = Gy;

                    dNdx = (Bx - Bvc * Gx) / Bnc;
                    dNdy = (By - Bvc * Gy) / Bnc;
                    dNdz = (Bz - Bvc * Gz) / Bnc;
                    dNSx = Bx * dNdx;
                    dNSy = By * dNdy;

                    d2Ndxx = (1d - Pow(Gx, 2d) - Pow(dNdx, 2d)) / Bnc;
                    d2Ndxy = -(Gx * Gy + dNdx * dNdy) / Bnc;
                    d2Ndxz = -(Gx * Gz + dNdx * dNdz) / Bnc;
                    d2NdxSx = Bx * d2Ndxx;
                    d2NdxSy = By * d2Ndxy;
                    d2Ndyy = (1d - Pow(Gy, 2d) - Pow(dNdy, 2d)) / Bnc;
                    d2Ndyz = -(Gy * Gz + dNdy * dNdz) / Bnc;
                    d2NdySx = Bx * d2Ndxy;
                    d2NdySy = By * d2Ndyy;
                    d2Ndzz = (1d - Pow(Gz, 2d) - Pow(dNdz, 2d)) / Bnc;
                    d2NdzSx = Bx * d2Ndxz;
                    d2NdzSy = By * d2Ndyz;
                    d2NSxSx = Bx * (dNdx - (Pow(dNdx, 2d) - 1d + Pow(Gx, 2d)) / Bnc);
                    d2NSxSy = Bx * By * (Gx * Gy - dNdx * dNdy) / Bnc;
                    d2NSySy = By * (dNdy - (Pow(dNdy, 2d) - 1d + Pow(Gy, 2d)) / Bnc);

                    dFdx = 2d * (dBn * dNdx + dBv * dVdx);
                    dFdy = 2d * (dBn * dNdy + dBv * dVdy);
                    dFdz = 2d * (dBn * dNdz + dBv * dVdz);
                    dFSx = 2d * (dBn * dNSx + dBv * dVSx);
                    dFSy = 2d * (dBn * dNSy + dBv * dVSy);

                    d2Fdxx = 2d * (Pow(dNdx, 2d) + dBn * d2Ndxx + Pow(dVdx, 2d));
                    d2Fdxy = 2d * (dNdx * dNdy + dBn * d2Ndxy + dVdx * dVdy);
                    d2Fdxz = 2d * (dNdx * dNdz + dBn * d2Ndxz + dVdx * dVdz);
                    d2FdxSx = 2d * (dNdx * dNSx + dBn * d2NdxSx + dVdx * dVSx + dBv * d2VdxSx);
                    d2FdxSy = 2d * (dNdx * dNSy + dBn * d2NdxSy + dVdx * dVSy);
                    d2Fdyy = 2d * (Pow(dNdy, 2d) + dBn * d2Ndyy + Pow(dVdy, 2d));
                    d2Fdyz = 2d * (dNdy * dNdz + dBn * d2Ndyz + dVdy * dVdz);
                    d2FdySx = 2d * (dNdy * dNSx + dBn * d2NdySx + dVdy * dVSx);
                    d2FdySy = 2d * (dNdy * dNSy + dBn * d2NdySy + dVdy * dVSy + dBv * d2VdySy);
                    d2Fdzz = 2d * (Pow(dNdz, 2d) + dBn * d2Ndzz + Pow(dVdz, 2d));
                    d2FdzSx = 2d * (dNdz * dNSx + dBn * d2NdzSx + dVdz * dVSx);
                    d2FdzSy = 2d * (dNdz * dNSy + dBn * d2NdzSy + dVdz * dVSy);
                    d2FSxSx = 2d * (Pow(dNSx, 2d) + dBn * d2NSxSx + Pow(dVSx, 2d));
                    d2FSxSy = 2d * (dNSx * dNSy + dBn * d2NSxSy + dVSx * dVSy);
                    d2FSySy = 2d * (Pow(dNSy, 2d) + dBn * d2NSySy + Pow(dVSy, 2d));

                    Fmin = Fmin + F;
                    G[1, 1] = G[1, 1] + dFdx;
                    G[2, 1] = G[2, 1] + dFdy;
                    G[3, 1] = G[3, 1] + dFdz;
                    G[4, 1] = G[4, 1] + dFSx;
                    G[5, 1] = G[5, 1] + dFSy;

                    H[1, 1] = H[1, 1] + d2Fdxx;
                    H[1, 2] = H[1, 2] + d2Fdxy;
                    H[1, 3] = H[1, 3] + d2Fdxz;
                    H[1, 4] = H[1, 4] + d2FdxSx;
                    H[1, 5] = H[1, 5] + d2FdxSy;

                    H[2, 2] = H[2, 2] + d2Fdyy;
                    H[2, 3] = H[2, 3] + d2Fdyz;
                    H[2, 4] = H[2, 4] + d2FdySx;
                    H[2, 5] = H[2, 5] + d2FdySy;

                    H[3, 3] = H[3, 3] + d2Fdzz;
                    H[3, 4] = H[3, 4] + d2FdzSx;
                    H[3, 5] = H[3, 5] + d2FdzSy;

                    H[4, 4] = H[4, 4] + d2FSxSx;
                    H[4, 5] = H[4, 5] + d2FSxSy;

                    H[5, 5] = H[5, 5] + d2FSySy;

                }

                H[2, 1] = H[1, 2];
                H[3, 1] = H[1, 3];
                H[3, 2] = H[2, 3];
                H[4, 1] = H[1, 4];
                H[4, 2] = H[2, 4];
                H[4, 3] = H[3, 4];
                H[5, 1] = H[1, 5];
                H[5, 2] = H[2, 5];
                H[5, 3] = H[3, 5];
                H[5, 4] = H[4, 5];

                HInv = modCalculations.CalcMInverse(H);
                if (Information.Err().Number != 0)
                {
                    ErrOccurred = true;
                    Information.Err().Clear();
                }
                else
                {
                    ErrVec = modCalculations.CalcMMult(HInv, G);

                    dBx = dBx + ErrVec[1, 1];
                    dBy = dBy + ErrVec[2, 1];
                    dBz = dBz + ErrVec[3, 1];
                    Sx = Sx + ErrVec[4, 1];
                    Sy = Sy + ErrVec[5, 1];
                    // UPGRADE_WARNING: Couldn't resolve default property of object rBe(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    fac = 100d / rBe[1];
                    for (Index = 1; Index <= 3; Index++)
                        ErrVec[Index, 1] = fac * ErrVec[Index, 1];
                    E = modCalculations.SumSquares2(ErrVec);
                    if (Abs(E - Eprev) < Precision)
                    {
                        Converged = true;
                    }
                    else
                    {
                        nIterations = nIterations + 1;
                        Eprev = E;
                    }
                }
            }

            while (!(ErrOccurred | Converged | nIterations > 50));

            if (!Converged)
            {

                if (!mbIgnoreMessages)
                {
                    sMsg = "Convergence Failure. Skipping to next station." + Environment.NewLine;
                    sMsg = sMsg + "Do you wish to ignore similar messages?";
                    switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel + (int)MsgBoxStyle.DefaultButton2, "", ""))
                    {

                        case MsgBoxResult.Yes:
                            {
                                mbIgnoreMessages = true;
                                break;
                            }

                        case MsgBoxResult.No:
                            {
                                mbIgnoreMessages = false;
                                break;
                            }

                        default:
                            {
                                mbCancelled = true;
                                return;
                            }

                    }
                }
            }

            else
            {
                ErrCalc = true;
                if (Nst <= 5)
                {
                    StdErr = 1d;
                }
                else
                {
                    StdErr = Abs(Fmin / (Nst - 5));
                }
                BAcc[1] = Sqrt(StdErr * Abs(HInv[1, 1]));
                BAcc[2] = Sqrt(StdErr * Abs(HInv[2, 2]));
                BAcc[3] = Sqrt(StdErr * Abs(HInv[3, 3]));
                BAcc[4] = Sqrt(StdErr * Abs(HInv[4, 4])) * 100d;
                BAcc[5] = Sqrt(StdErr * Abs(HInv[5, 5])) * 100d;
                BErrors[1] = dBx;
                BErrors[2] = dBy;
                BErrors[3] = dBz;
                BErrors[4] = Sx * 100d;
                BErrors[5] = Sy * 100d;
            }

        }

        private double CalcBv(ref double dGx, ref double dGy, ref double dGz, ref double dBx, ref double dBy, ref double dBz)
        {

            double dHsd;
            double dInc;
            double dBxp;

            dHsd = modSupport.Angle(-dGx, dGy);
            dInc = modSupport.Angle(dGz, Sqrt(Pow(dGx, 2d) + Pow(dGy, 2d)));
            dBxp = dBx * Cos(dHsd) - dBy * Sin(dHsd);

            return -dBxp * Sin(dInc) + dBz * Cos(dInc);

        }

        private double CalcBc(ref double dBx, ref double dBy, ref double dBz)
        {

            return Sqrt(Pow(dBx, 2d) + Pow(dBy, 2d) + Pow(dBz, 2d));

        }

        private double CalcDipc(ref double dBx, ref double dBy, ref double dBz, ref double dHsd, ref double dInc, ref double dBc)
        {

            double dBxp;
            double dBvc;
            double dBnc;

            dBxp = dBx * Cos(dHsd) - dBy * Sin(dHsd);
            dBvc = -dBxp * Sin(dInc) + dBz * Cos(dInc);
            dBnc = Sqrt(Pow(dBc, 2d) - Pow(dBvc, 2d));
            return modSupport.Angle(dBnc, dBvc);

        }

        private double CalcLcAzm(double dBx, double dBy, double dBz, double dHsd, double dInc)
        {

            double dBxp;
            double dByp;
            double dBx2p;

            dBxp = dBx * Cos(dHsd) - dBy * Sin(dHsd);
            dByp = dBx * Sin(dHsd) + dBy * Cos(dHsd);
            dBx2p = dBxp * Cos(dInc) + dBz * Sin(dInc);

            return modCalculations.AzmVal(modSupport.Angle(dBx2p, -dByp));

        }

        private double CalcScAzm(double dBx, double dBy, double dBz, double dHsd, double dInc, double dDipe, double dBe, double dSeed)
        {

            const double cConvLimit = 0.000001d;

            bool bConverged;

            int nCount;
            int nIterations;

            double dBxp;
            double dByp;
            // Dim dBres3 As Double
            double dBen;
            double dBev;
            double dPsi1;
            double dPsi2;
            double dPsiLast;
            var dPsiNext = default(double);
            // Dim dSeed As Double
            double dSin;
            double dCos;

            double dDenom;
            double dBzi;
            double dPsiOut;
            double deltapsi;
            double dGrad;
            double dGradTop;

            dBxp = dBx * Cos(dHsd) - dBy * Sin(dHsd);
            dByp = dBx * Sin(dHsd) + dBy * Cos(dHsd);
            // dBres3 = (dBz)

            dBen = dBe * Cos(dDipe);
            dBev = dBe * Sin(dDipe);

            if (dInc * modConstant.gcRad2Deg >= 85d & dInc * modConstant.gcRad2Deg <= 95d)
            {
                if (dSeed > modConstant.gcPi)
                {
                    dSeed = dSeed - modConstant.gcTwoPi;
                }
                else if (dSeed < -modConstant.gcPi)
                {
                    dSeed = dSeed + modConstant.gcTwoPi;
                }
            }
            else
            {
                dSeed = modSupport.Angle((dBxp + dBev * Sin(dInc)) / Cos(dInc), -dByp);
            }

            if (dSeed > modConstant.gcPi)
            {
                dSeed = dSeed - modConstant.gcTwoPi;
            }

            if (dSeed < -modConstant.gcPiOver2)
            {
                dPsi1 = -135 * modConstant.gcDeg2Rad;
                dPsi2 = -45 * modConstant.gcDeg2Rad;
            }
            else if (dSeed < 0d)
            {
                dPsi1 = -45 * modConstant.gcDeg2Rad;
                dPsi2 = -135 * modConstant.gcDeg2Rad;
            }
            else if (dSeed >= modConstant.gcPiOver2)
            {
                dPsi1 = 135d * modConstant.gcDeg2Rad;
                dPsi2 = 45d * modConstant.gcDeg2Rad;
            }
            else
            {
                dPsi1 = 45d * modConstant.gcDeg2Rad;
                dPsi2 = 135d * modConstant.gcDeg2Rad;
            }

            dSin = Sin(dInc);
            dCos = Cos(dInc);

            nCount = 1;
            bConverged = false;
            while (nCount <= 2 & !bConverged)
            {
                if (nCount == 1)
                {
                    dPsiLast = dPsi1;
                }
                else
                {
                    dPsiLast = dPsi2;
                }

                nIterations = 0;
                do
                {
                    dBzi = dBen * Cos(dPsiLast) * dSin + dBev * dCos;
                    dDenom = dBxp * dCos + dBzi * dSin;
                    dPsiOut = modSupport.Angle(dDenom, -dByp);
                    deltapsi = dPsiOut - dPsiLast;
                    dGradTop = dBen * Sin(dInc) * Sin(dInc) * Sin(dPsiLast) * Sin(dPsiOut) * Cos(dPsiOut);
                    if (dDenom == 0d)
                    {
                        dPsiNext = dPsiOut;
                    }
                    else
                    {
                        dGrad = dGradTop / dDenom - 1d;
                        dPsiNext = dPsiLast - deltapsi / dGrad;
                    }

                    if (Abs(dPsiNext - dPsiLast) > cConvLimit)
                    {
                        bConverged = false;
                        dPsiLast = dPsiNext;
                        nIterations = nIterations + 1;
                    }
                    else
                    {
                        bConverged = true;
                    }
                }
                while (!bConverged & nIterations < 20);

                if (!bConverged)
                {
                    nCount = nCount + 1;
                }
            }

            if (bConverged)
            {
                return modCalculations.AzmVal(dPsiNext);
            }
            else
            {
                return 0d;
            }

        }

        private void CalcTxySxy(ref int nElements)
        {

            int nCount;
            int nElement;
            int nRow;
            int nRows;
            int nValidElement;
            int nValidElements;
            int nValidCount;
            var nRowOffset = default(int);
            int nIndex;

            double Bxp, Bc2, Bzc;
            double Bvc, Bnc, dDip;
            double sDip, cDip;
            double sInc, cInc;
            double sAzSC, cAzSC;
            double denom;

            double dAveSxy;
            double dAveSxyMav;
            double dStdSxy;
            double dSxyEst;

            if (mbIfrData)
            {

                nCount = 0;
                dAveSxy = 0d;
                dStdSxy = 0d;
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {
                    Bzc = RawData[nElement].Bz - TxyData[nElement].dBzSc;
                    Bc2 = Pow(mdTxyBxCorr[nElement], 2d) + Pow(mdTxyByCorr[nElement], 2d) + Pow(Bzc, 2d);
                    Bxp = mdTxyBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdTxyByCorr[nElement] * Sin(RawData[nElement].Highside);
                    sDip = Sin(InputData[nElement].Dipe);
                    cDip = Cos(InputData[nElement].Dipe);
                    sInc = Sin(RawData[nElement].Inclination);
                    cInc = Cos(RawData[nElement].Inclination);
                    sAzSC = Sin(RawData[nElement].AzSc);
                    cAzSC = Cos(RawData[nElement].AzSc);
                    Bvc = -Bxp * sInc + Bzc * cInc;
                    Bnc = Sqrt(Bc2 - Bvc * Bvc);
                    dDip = modSupport.Angle(Bnc, Bvc) - InputData[nElement].Dipe;
                    denom = cDip * cInc - sDip * sInc * cAzSC;
                    denom = denom * (cDip * sInc * cAzSC + sDip * cInc);
                    if (Abs(denom) < 0.01d)
                    {
                        modSupport.BitSet(ref TxyData[nElement].Flag, 4, true);
                        TxyData[nElement].Sxy = modConstant.gcInfinity;
                    }
                    else
                    {
                        modSupport.BitSet(ref TxyData[nElement].Flag, 4, false);
                        TxyData[nElement].Sxy = (Pow(sInc * sAzSC, 2d) - 1d) * modConstant.gcPi * dDip / (1.8d * denom);
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nCount = nCount + 1;
                            dAveSxy = dAveSxy + TxyData[nElement].Sxy;
                            dStdSxy = dStdSxy + Pow(TxyData[nElement].Sxy, 2d);
                        }
                    }
                }

                if (nCount == 0)
                {
                    Txy.SxyAve = 0d;
                }
                else
                {
                    Txy.SxyAve = dAveSxy / nCount;
                }

                if (nCount < 2)
                {
                    Txy.SxyStd = 0d;
                }
                else
                {
                    Txy.SxyStd = Sqrt((dStdSxy - dAveSxy * dAveSxy / nCount) / (nCount - 1));
                }

                nValidElements = CountValidElements();
                if (nValidElements != 0)
                {

                    var ValidStations = new int[nValidElements];
                    nValidCount = 0;
                    var loopTo1 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo1; nElement++)
                    {
                        if (modSupport.BitGet(RawData[nElement].Flag, 0))
                        {
                            if (!modSupport.BitGet(TxyData[nElement].Flag, 4))
                            {
                                ValidStations[nValidCount] = nElement;
                                nValidCount = nValidCount + 1;
                            }
                        }
                    }

                    nRows = nValidCount - mnRowsForSpread;
                    if (nValidCount == 0)
                    {
                        nRowOffset = Conversion.Int(nElements / 2);
                        TxyData[nRowOffset].SxyMav = 0d;
                    }
                    else if (nRows < 0)
                    {
                        nCount = 0;
                        dAveSxyMav = 0d;
                        nRowOffset = Conversion.Int(nElements / 2);
                        var loopTo4 = nValidElements - 1;
                        for (nValidElement = 0; nValidElement <= loopTo4; nValidElement++)
                        {
                            if (ValidStations[nValidElement] != 0)
                            {
                                if (!modSupport.BitGet(TxyData[ValidStations[nValidElement]].Flag, 4))
                                {
                                    nCount = nCount + 1;
                                    dAveSxyMav = dAveSxyMav + TxyData[ValidStations[nValidElement]].Sxy;
                                }
                            }
                        }
                        TxyData[nRowOffset].SxyMav = dAveSxyMav / nValidCount;
                    }
                    else
                    {
                        var dSxyMav = new double[mnRowsForSpread + 1];
                        var loopTo2 = nRows;
                        for (nRow = 0; nRow <= loopTo2; nRow++)
                        {
                            nCount = 0;
                            dAveSxyMav = 0d;
                            var loopTo3 = mnRowsForSpread - 1;
                            for (nIndex = 0; nIndex <= loopTo3; nIndex++)
                            {
                                if (!modSupport.BitGet(TxyData[ValidStations[nRow + nIndex]].Flag, 4))
                                {
                                    dSxyMav[nIndex] = TxyData[ValidStations[nRow + nIndex]].Sxy;
                                }
                                else
                                {
                                    dSxyMav[nIndex] = 0d;
                                }
                                nCount = nCount + 1;
                                dAveSxyMav = dAveSxyMav + dSxyMav[nIndex];
                            }
                            nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                            nValidElement = ValidStations[nRow + nRowOffset];
                            TxyData[nValidElement].SxyMav = dAveSxyMav / nCount;
                        }
                    }

                    if (nValidCount == 0)
                    {
                        dSxyEst = 0d;
                    }
                    else if (nRows < 1)
                    {
                        dSxyEst = Txy.SxyAve;
                    }
                    else
                    {
                        dSxyEst = TxyData[ValidStations[nRowOffset]].SxyMav;
                    }

                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (TxyData[nElement].SxyMav == 0d)
                        {
                            TxyData[nElement].SxyMav = dSxyEst;
                        }
                        else
                        {
                            dSxyEst = TxyData[nElement].SxyMav;
                        }
                    }

                }
            }

            else
            {

                var loopTo6 = nElements - 1;
                for (nElement = 0; nElement <= loopTo6; nElement++)
                {
                    TxyData[nElement].Sxy = 0d;
                    TxyData[nElement].SxyMav = 0d;
                }

            }

        }

        private void CalcTxyBGMis(ref int nElements)
        {

            int nElement;
            int nBgmCount;
            int nBgmMavCount;

            double dValue;

            nBgmCount = 0;
            nBgmMavCount = 0;

            Txy.BGmMavAve = 0d;
            Txy.BGmMavStd = 0d;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                if (mbIfrData)
                {

                    // dValue = Sin(RawData(nElement).Inclination) * Sin(TxyData(nElement).AzLc)
                    // If Abs(dValue) < 0.25 Then
                    // BitSet(TxyData(nElement).Flag, 5, True)
                    // TxyData(nElement).BGm = gcInfinity '"n/a"
                    // Else
                    // BitSet(TxyData(nElement).Flag, 5, False)
                    // TxyData(nElement).BGm = -TxyData(nElement).dDip / dValue
                    // If BitGet(InputData(nElement).Flag, 0) Then
                    // nBgmCount = nBgmCount + 1
                    // Txy.BGmAve = Tfc.BGmAve + TxyData(nElement).BGm
                    // Txy.BGmStd = Tfc.BGmStd + TxyData(nElement).BGm ^ 2
                    // End If
                    // End If

                    dValue = Sin(RawData[nElement].Inclination) * Sin(TxyData[nElement].AzLcMAv);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref TxyData[nElement].Flag, 6, true);
                        TxyData[nElement].BGmMav = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref TxyData[nElement].Flag, 6, false);
                        TxyData[nElement].BGmMav = -TxyData[nElement].dDipMav / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmMavCount = nBgmMavCount + 1;
                            Txy.BGmMavAve = Txy.BGmMavAve + TxyData[nElement].BGmMav;
                            Txy.BGmMavStd = Txy.BGmMavStd + Pow(TxyData[nElement].BGmMav, 2d);
                        }
                    }
                }

                else
                {

                    modSupport.BitSet(ref TxyData[nElement].Flag, 5, true);
                    TxyData[nElement].BGm = -modConstant.gcInfinity; // "no IFR"
                    modSupport.BitSet(ref TxyData[nElement].Flag, 6, true);
                    TxyData[nElement].BGmMav = -modConstant.gcInfinity;

                } // "no IFR"

            }

            // If nBgmCount = 0 Then
            // Txy.BGmAve = 0
            // Txy.BGmStd = 0
            // Else
            // Txy.BGmStd = Sqr((Txy.BGmStd - Txy.BGmAve * Txy.BGmAve / nBgmCount) / (nBgmCount - 1))
            // Txy.BGmAve = Txy.BGmAve / nBgmCount
            // End If

            if (nBgmMavCount <= 2)
            {
                Txy.BGmMavAve = 0d;
                Txy.BGmMavStd = 0d;
            }
            else
            {
                Txy.BGmMavStd = Sqrt((Txy.BGmMavStd - Txy.BGmMavAve * Txy.BGmMavAve / nBgmMavCount) / (nBgmMavCount - 1));
                Txy.BGmMavAve = Txy.BGmMavAve / nBgmMavCount;
            }

        }

        private void CalcTxy(ref int nElements)
        {

            bool bError;
            bool bConverged;

            int nElement;
            int nRow;
            int nRows;
            int nRowOffset;
            int nValidCount;
            int nValidElement;
            int nValidElements;
            int nCount;

            double dStdErr;
            double dStudentT;
            double dXVal;
            double dYVal;

            double dBx;
            double dBy;
            double dK;
            double dBxAcc;
            double dByAcc;
            double dKAcc;

            var dB = default(double);
            double dBxp;
            double dByp;
            double dBxpp;
            double dDeltaInc;
            double dDeltaAzm;
            double dHsd;
            double dInc;
            double dAzm;
            var dInc1 = default(double);
            var dAzm1 = default(double);

            double[] dRBx;
            double[] dRBy;
            double[] dRBz;
            double[] dRBxRaw;
            double[] dRByRaw;
            double[] dRBzRaw;
            double[] dRInc;
            double[] dRHsd;
            double[] dRDiff;
            double[,] dRdB = null;
            double[,] dInvMat;
            double[] dDBTransSq;

            var dMatrix = new double[4, 4];
            var dVector = new double[4, 4];

            string sMsg;

            nValidElements = CountValidElements();

            if (nValidElements < mcRowsForCalcs)
            {
                sMsg = "Insufficient data to perform Transverse calculations." + Environment.NewLine + "A minimum of " + mcRowsForCalcs + " survey stations are necessary";
                modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
            }
            else
            {

                var ValidStations = new int[nValidElements];

                nValidCount = -1;
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        nValidCount = nValidCount + 1;
                        ValidStations[nValidCount] = nElement;
                    }
                }

                dRBx = new double[mnRowsForSpread + 1];
                dRBy = new double[mnRowsForSpread + 1];
                dRBz = new double[mnRowsForSpread + 1];
                dRBxRaw = new double[mnRowsForSpread + 1];
                dRByRaw = new double[mnRowsForSpread + 1];
                dRBzRaw = new double[mnRowsForSpread + 1];
                dRInc = new double[mnRowsForSpread + 1];
                dRHsd = new double[mnRowsForSpread + 1];
                dDBTransSq = new double[mnRowsForSpread + 1];
                dRDiff = new double[mnRowsForSpread + 1];

                mnValidTxydBx = 0;
                mnValidTxydBy = 0;
                dXVal = 0d;
                dYVal = 0d;
                dStudentT = modMathFuncs.TInv_dist(0.05d, mnRowsForSpread - 3);

                nRows = nValidElements - mnRowsForSpread;
                nRowOffset = Conversion.Int(mnRowsForSpread / 2);

                var loopTo1 = nRows;
                for (nRow = 0; nRow <= loopTo1; nRow++)
                {

                    var loopTo2 = mnRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                    {
                        dRBxRaw[nElement] = RawData[ValidStations[nRow + nElement]].Bx;
                        dRByRaw[nElement] = RawData[ValidStations[nRow + nElement]].By;
                        dRBzRaw[nElement] = RawData[ValidStations[nRow + nElement]].Bz;
                        dRInc[nElement] = RawData[ValidStations[nRow + nElement]].Inclination;
                        dRHsd[nElement] = RawData[ValidStations[nRow + nElement]].Highside;
                    }

                    dBx = 0d;
                    dBy = 0d;
                    dK = 0d;

                    bError = false;
                    bConverged = false;
                    nCount = 0;

                    do
                    {
                        var loopTo3 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo3; nElement++)
                        {
                            dRBx[nElement] = dRBxRaw[nElement] - dBx;
                            dRBy[nElement] = dRByRaw[nElement] - dBy;
                            dRBz[nElement] = dRBzRaw[nElement];

                            dInc = dRInc[nElement];
                            dHsd = dRHsd[nElement];

                            dBxp = dRBx[nElement] * Cos(dHsd) - dRBy[nElement] * Sin(dHsd);
                            dByp = dRBx[nElement] * Sin(dHsd) + dRBy[nElement] * Cos(dHsd);
                            dBxpp = dBxp * Cos(dInc) + dRBz[nElement] * Sin(dInc);

                            dAzm = modSupport.Angle(dBxpp, -dByp);

                            if (nElement == 0)
                            {
                                dInc1 = dInc;
                                dAzm1 = dAzm;
                            }

                            dDeltaInc = dInc - dInc1;
                            dDeltaAzm = dAzm - dAzm1;

                            if (dDeltaAzm > modConstant.gcPi)
                            {
                                dDeltaAzm = dDeltaAzm - 2d * modConstant.gcPi;
                            }

                            if (dDeltaAzm < -modConstant.gcPi)
                            {
                                dDeltaAzm = dDeltaAzm + 2d * modConstant.gcPi;
                            }

                            dRBx[nElement] = dRBx[nElement] + dRBz[nElement] * Cos(dHsd) * dDeltaInc;
                            dRBy[nElement] = dRBy[nElement] - dRBz[nElement] * Sin(dHsd) * dDeltaInc;

                            if (nCount >= 1)
                            {
                                dRBx[nElement] = dRBx[nElement] - (dByp * Cos(dHsd) * Cos(dInc) - dBxpp * Sin(dHsd)) * dDeltaAzm;
                                dRBy[nElement] = dRBy[nElement] + (dByp * Sin(dHsd) * Cos(dInc) + dBxpp * Cos(dHsd)) * dDeltaAzm;
                            }

                            dDBTransSq[nElement] = dRBx[nElement] * dRBx[nElement] + dRBy[nElement] * dRBy[nElement];
                        }

                        dMatrix[1, 1] = modCalculations.SumSquares(dRBx);
                        dMatrix[1, 2] = modCalculations.SumProduct(dRBx, dRBy);
                        dMatrix[1, 3] = modCalculations.SumTotal(dRBx);

                        dMatrix[2, 1] = modCalculations.SumProduct(dRBy, dRBx);
                        dMatrix[2, 2] = modCalculations.SumSquares(dRBy);
                        dMatrix[2, 3] = modCalculations.SumTotal(dRBy);

                        dMatrix[3, 1] = modCalculations.SumTotal(dRBx);
                        dMatrix[3, 2] = modCalculations.SumTotal(dRBy);
                        dMatrix[3, 3] = mnRowsForSpread;

                        dVector[1, 1] = -modCalculations.SumProduct(dRBx, dDBTransSq);
                        dVector[2, 1] = -modCalculations.SumProduct(dRBy, dDBTransSq);
                        dVector[3, 1] = -modCalculations.SumTotal(dDBTransSq);

                        dInvMat = modCalculations.CalcMInverse(dMatrix);
                        if (Information.Err().Number != 0)
                        {
                            bError = true;
                            Information.Err().Clear();
                        }
                        else
                        {
                            dRdB = modCalculations.CalcMMult(dInvMat, dVector);

                            dBx = dBx - dRdB[1, 1] / 2d;
                            dBy = dBy - dRdB[2, 1] / 2d;
                            dK = -dRdB[3, 1];

                            dB = Sqrt(Pow(dRdB[1, 1], 2d) + Pow(dRdB[2, 1], 2d)) / 2d;

                            if (dB < 0.0002d * InputData[nRow].Be)
                            {
                                bConverged = true;
                            }
                            else
                            {
                                nCount = nCount + 1;
                            }
                        }
                    }
                    while (!(bError | bConverged | nCount > 20 | Abs(dB) > 1000000000000.0d));

                    if (!bConverged)
                    {
                        if (!mbIgnoreMessages)
                        {
                            //TODO: Suhail - Depends on VB
                            //sMsg = "Row No. " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(nRow + 1) + ",  Depth: " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(RawData[nRow].Depth, "0.00") + Environment.NewLine;
                            sMsg = "Row No. " + (nRow + 1) + ",  Depth: " + (RawData[nRow].Depth, "0.00") + Environment.NewLine;
                            sMsg = sMsg + "TransXY Convergence Failure, skipping to next station." + Environment.NewLine;
                            sMsg = sMsg + "Do you wish to ignore similar messages?";
                            switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel + (int)MsgBoxStyle.DefaultButton2, "", ""))
                            {

                                case MsgBoxResult.Yes:
                                    {
                                        mbIgnoreMessages = true;
                                        break;
                                    }

                                case MsgBoxResult.No:
                                    {
                                        mbIgnoreMessages = false;
                                        break;
                                    }

                                default:
                                    {
                                        mbCancelled = true;
                                        return;
                                    }

                            }
                        }
                    }
                    else
                    {
                        var loopTo4 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo4; nElement++)
                        {
                            dRDiff[nElement] = 2d * dRBx[nElement] * dRdB[1, 1] / 2d + 2d * dRBy[nElement] * dRdB[2, 1] / 2d + dK;
                            dRDiff[nElement] = dRDiff[nElement] - (dRBx[nElement] * dRBx[nElement] + dRBy[nElement] * dRBy[nElement]);
                        }
                        dStdErr = modCalculations.SumSquares(dRDiff) / (mnRowsForSpread - 3);
                        dBxAcc = Sqrt(dInvMat[1, 1] * dStdErr) / 2d;
                        dByAcc = Sqrt(dInvMat[2, 2] * dStdErr) / 2d;
                        dKAcc = Sqrt(dInvMat[3, 3] * dStdErr) / 2d;

                        if (dBx > 50000.0d | dBy > 50000.0d | dBxAcc > 50000.0d | dByAcc > 50000.0d)
                        {

                            if (!mbIgnoreMessages)
                            {
                                //TODO: Suhail - Depends on VB
                                //sMsg = "Row No. " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(nRow + 1) + ",  Depth: " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(RawData[nRow].Depth, "0.00") + Environment.NewLine;
                                sMsg = "Row No. " + (nRow + 1) + ",  Depth: " + (RawData[nRow].Depth, "0.00") + Environment.NewLine;
                                sMsg = "TransXY Convergence Failure. Skipping to next station" + Environment.NewLine;
                                sMsg = sMsg + "Do you wish to ignore similar messages?";
                                switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel + (int)MsgBoxStyle.DefaultButton2, "", ""))
                                {

                                    case MsgBoxResult.Yes:
                                        {
                                            mbIgnoreMessages = true;
                                            break;
                                        }

                                    case MsgBoxResult.No:
                                        {
                                            mbIgnoreMessages = false;
                                            break;
                                        }

                                    default:
                                        {
                                            mbCancelled = true;
                                            return;
                                        }

                                }

                            }
                        }

                        else
                        {
                            nValidElement = ValidStations[nRow + nRowOffset];
                            TxyData[nValidElement].dBx = dBx;
                            TxyData[nValidElement].dBy = dBy;
                            TxyData[nValidElement].K = Sqrt(dK);

                            TxyData[nValidElement].dBxAcc = dBxAcc;
                            TxyData[nValidElement].dByAcc = dByAcc;
                            TxyData[nValidElement].KAcc = Sqrt(dKAcc);

                            if (dBxAcc * dStudentT > Abs(dBx))
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 1, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 1, false);
                                dXVal = (dXVal + Pow(Txy.dBxAvex - dBx, 2d) / (mnValidTxydBx + 1)) * mnValidTxydBx / (mnValidTxydBx + 1);
                                Txy.dBxAvex = (mnValidTxydBx * Txy.dBxAvex + dBx) / (mnValidTxydBx + 1);
                                mnValidTxydBx = mnValidTxydBx + 1;
                            }

                            if (dByAcc * dStudentT > Abs(dBy))
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 2, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 2, false);
                                dYVal = (dYVal + Pow(Txy.dByAvex - dBy, 2d) / (mnValidTxydBy + 1)) * mnValidTxydBy / (mnValidTxydBy + 1);
                                Txy.dByAvex = (mnValidTxydBy * Txy.dByAvex + dBy) / (mnValidTxydBy + 1);
                                mnValidTxydBy = mnValidTxydBy + 1;
                            }

                        }
                    }
                }

                if (mnValidTxydBx > 1)
                {
                    Txy.dBxStdx = Sqrt(dXVal * mnValidTxydBx / (mnValidTxydBx - 1));
                }
                else
                {
                    Txy.dBxStdx = 0d;
                }

                if (mnValidTxydBy > 1)
                {
                    Txy.dByStdx = Sqrt(dYVal * mnValidTxydBy / (mnValidTxydBy - 1));
                }
                else
                {
                    Txy.dByStdx = 0d;
                }

            }

        }

        private void CalcTfcBGMis(ref int nElements)
        {

            int nElement;
            int nBgmCount;
            int nBgmMavCount;

            double dValue;

            nBgmCount = 0;
            nBgmMavCount = 0;

            Tfc.BGmAve = 0d;
            Tfc.BGmMavAve = 0d;
            Tfc.BGmStd = 0d;
            Tfc.BGmMavStd = 0d;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                if (mbIfrData)
                {

                    dValue = Sin(RawData[nElement].Inclination) * Sin(TfcData[nElement].AzLc);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref TfcData[nElement].Flag, 5, true);
                        TfcData[nElement].BGm = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nElement].Flag, 5, false);
                        TfcData[nElement].BGm = -TfcData[nElement].dDip / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmCount = nBgmCount + 1;
                            Tfc.BGmAve = Tfc.BGmAve + TfcData[nElement].BGm;
                            Tfc.BGmStd = Tfc.BGmStd + Pow(TfcData[nElement].BGm, 2d);
                        }
                    }

                    dValue = Sin(RawData[nElement].Inclination) * Sin(TfcData[nElement].AzLcMAv);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref TfcData[nElement].Flag, 6, true);
                        TfcData[nElement].BGmMav = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nElement].Flag, 6, false);
                        TfcData[nElement].BGmMav = -TfcData[nElement].dDipMav / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmMavCount = nBgmMavCount + 1;
                            Tfc.BGmMavAve = Tfc.BGmMavAve + TfcData[nElement].BGmMav;
                            Tfc.BGmMavStd = Tfc.BGmMavStd + Pow(TfcData[nElement].BGmMav, 2d);
                        }
                    }
                }

                else
                {

                    modSupport.BitSet(ref TfcData[nElement].Flag, 5, true);
                    TfcData[nElement].BGm = -modConstant.gcInfinity; // "no IFR"
                    modSupport.BitSet(ref TfcData[nElement].Flag, 6, true);
                    TfcData[nElement].BGmMav = -modConstant.gcInfinity;

                } // "no IFR"

            }

            if (nBgmCount < 2)
            {
                Tfc.BGmAve = 0d;
                Tfc.BGmStd = 0d;
            }
            else
            {
                Tfc.BGmStd = Sqrt((Tfc.BGmStd - Tfc.BGmAve * Tfc.BGmAve / nBgmCount) / (nBgmCount - 1));
                Tfc.BGmAve = Tfc.BGmAve / nBgmCount;
            }

            if (nBgmMavCount < 2)
            {
                Tfc.BGmMavAve = 0d;
                Tfc.BGmMavStd = 0d;
            }
            else
            {
                Tfc.BGmMavStd = Sqrt((Tfc.BGmMavStd - Tfc.BGmMavAve * Tfc.BGmMavAve / nBgmMavCount) / (nBgmMavCount - 1));
                Tfc.BGmMavAve = Tfc.BGmMavAve / nBgmMavCount;
            }

        }

        private void CalcTxyMav(ref int nElements)
        {

            int nValidCount;
            int nElement;
            var nCount = default(int);
            int nRows;
            int nValidElements;
            var nRowOffset = default(int);
            int nRow;
            int nValidElement;

            double dBx;
            double dBy;
            double dBz;
            double Ben;
            double Bev;
            double Bze;
            double Bvc;
            double Bnc;
            double dBzEst;
            var dBzScMav = default(double);

            double dAveBcMav;
            double dStdBcMav;
            double dAveDipcMav;
            double dStdDipcMav;
            double dAvedBMav;
            double dStddBMav;
            double dAvedDipMav;
            double dStddDipMav;
            double dAveBtDipMav;
            double dStdBtDipMav;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                Ben = InputData[nElement].Be * Cos(InputData[nElement].Dipe);
                Bev = InputData[nElement].Be * Sin(InputData[nElement].Dipe);

                Bze = Ben * Sin(RawData[nElement].Inclination) * Cos(TxyData[nElement].AzSc) + Bev * Cos(RawData[nElement].Inclination);
                TxyData[nElement].dBzSc = RawData[nElement].Bz - Bze;
            }

            nValidElements = CountValidElements();
            if (nValidElements != 0)
            {

                var ValidStations = new int[nValidElements];
                nValidCount = 0;
                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                nRows = nValidElements - mnRowsForSpread + 1;
                if (nRows < 1)
                {
                    nRowOffset = Conversion.Int(nValidCount / 2);
                    nValidElement = ValidStations[nRowOffset];
                    var loopTo2 = nValidElements;
                    for (nElement = 1; nElement <= loopTo2; nElement++)
                        dBzScMav = dBzScMav + RawData[ValidStations[nElement]].dBzSc;
                    TxyData[nValidElement].dBzMAv = dBzScMav / nValidElements;
                }
                else
                {
                    var loopTo3 = nRows - 1;
                    for (nRow = 0; nRow <= loopTo3; nRow++)
                    {
                        dBzScMav = 0d;
                        var loopTo4 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo4; nElement++)
                            dBzScMav = dBzScMav + TxyData[ValidStations[nRow + nElement]].dBzSc;
                        nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                        nValidElement = ValidStations[nRow + nRowOffset];
                        TxyData[nValidElement].dBzMAv = dBzScMav / mnRowsForSpread;
                    }

                    dBzEst = TxyData[ValidStations[nRowOffset]].dBzMAv;
                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (TxyData[nElement].dBzMAv == 0d)
                        {
                            TxyData[nElement].dBzMAv = dBzEst;
                        }
                        else
                        {
                            dBzEst = TxyData[nElement].dBzMAv;
                        }
                    }

                }
            }

            dAveBcMav = 0d;
            dStdBcMav = 0d;
            dAveDipcMav = 0d;
            dStdDipcMav = 0d;
            dAvedBMav = 0d;
            dStddBMav = 0d;
            dAvedDipMav = 0d;
            dStddDipMav = 0d;
            dAveBtDipMav = 0d;
            dStdBtDipMav = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                dBx = mdTxyBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdTxyByCorr[nElement] * Sin(RawData[nElement].Highside);
                dBy = mdTxyBxCorr[nElement] * Sin(RawData[nElement].Highside) + mdTxyByCorr[nElement] * Cos(RawData[nElement].Highside);
                dBz = RawData[nElement].Bz - TxyData[nElement].dBzMAv;

                TxyData[nElement].AzLcMAv = modCalculations.AzmVal(modSupport.Angle(dBx * Cos(RawData[nElement].Inclination) + dBz * Sin(RawData[nElement].Inclination), -dBy));

                TxyData[nElement].BcMav = Sqrt(Pow(dBx, 2d) + Pow(dBy, 2d) + Pow(dBz, 2d));
                Bvc = -dBx * Sin(RawData[nElement].Inclination) + dBz * Cos(RawData[nElement].Inclination);
                Bnc = Sqrt(Pow(TxyData[nElement].BcMav, 2d) - Pow(Bvc, 2d));
                TxyData[nElement].DipcMav = modSupport.Angle(Bnc, Bvc);
                TxyData[nElement].dBMav = TxyData[nElement].BcMav - InputData[nElement].Be;
                TxyData[nElement].dDipMav = TxyData[nElement].DipcMav - InputData[nElement].Dipe;
                TxyData[nElement].BtDipMav = Sqrt(Pow(TxyData[nElement].dBMav, 2d) + Pow(TxyData[nElement].dDipMav * TxyData[nElement].BcMav, 2d));

                if (modSupport.BitGet(InputData[nElement].Flag, 0))
                {

                    nCount = nCount + 1;

                    dAveBcMav = dAveBcMav + TxyData[nElement].BcMav;
                    dStdBcMav = dStdBcMav + Pow(TxyData[nElement].BcMav, 2d);

                    dAveDipcMav = dAveDipcMav + TxyData[nElement].DipcMav;
                    dStdDipcMav = dStdDipcMav + Pow(TxyData[nElement].DipcMav, 2d);

                    dAvedBMav = dAvedBMav + TxyData[nElement].dBMav;
                    dStddBMav = dStddBMav + Pow(TxyData[nElement].dBMav, 2d);

                    dAvedDipMav = dAvedDipMav + TxyData[nElement].dDipMav;
                    dStddDipMav = dStddDipMav + Pow(TxyData[nElement].dDipMav, 2d);

                    dAveBtDipMav = dAveBtDipMav + TxyData[nElement].BtDipMav;
                    dStdBtDipMav = dStdBtDipMav + Pow(TxyData[nElement].BtDipMav, 2d);

                }

            }

            if (nCount > 0)
            {
                Txy.BcMavAve = dAveBcMav / nCount;
                Txy.DipcMavAve = dAveDipcMav / nCount;
                Txy.dBMavAve = dAvedBMav / nCount;
                Txy.dDipMavAve = dAvedDipMav / nCount;
                Txy.BtDipMavAve = dAveBtDipMav / nCount;
            }

            if (nCount > 1)
            {
                Txy.BcMavStd = Sqrt((dStdBcMav - dAveBcMav * dAveBcMav / nCount) / (nCount - 1));
                Txy.DipcMavStd = Sqrt((dStdDipcMav - dAveDipcMav * dAveDipcMav / nCount) / (nCount - 1));
                Txy.dBMavStd = Sqrt((dStddBMav - dAvedBMav * dAvedBMav / nCount) / (nCount - 1));
                Txy.dDipMavStd = Sqrt((dStddDipMav - dAvedDipMav * dAvedDipMav / nCount) / (nCount - 1));
                Txy.BtDipMavStd = Sqrt((dStdBtDipMav - dAveBtDipMav * dAveBtDipMav / nCount) / (nCount - 1));
            }

        }

        private void CalcSfeMav(ref int nElements)
        {

            int nValidCount;
            int nElement;
            var nCount = default(int);
            int nRows;
            int nValidElements;
            var nRowOffset = default(int);
            int nRow;
            int nValidElement;

            double dBx;
            double dBy;
            double dBz;
            double Ben;
            double Bev;
            double Bze;
            double Bvc;
            double Bnc;
            double dBzEst;
            var dBzScMav = default(double);

            double dAveBcMav;
            double dStdBcMav;
            double dAveDipcMav;
            double dStdDipcMav;
            double dAvedBMav;
            double dStddBMav;
            double dAvedDipMav;
            double dStddDipMav;
            double dAveBtDipMav;
            double dStdBtDipMav;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                Ben = InputData[nElement].Be * Cos(InputData[nElement].Dipe);
                Bev = InputData[nElement].Be * Sin(InputData[nElement].Dipe);

                Bze = Ben * Sin(RawData[nElement].Inclination) * Cos(SfeData[nElement].AzSc) + Bev * Cos(RawData[nElement].Inclination);
                SfeData[nElement].dBzSc = RawData[nElement].Bz - Bze;
            }

            nValidElements = CountValidElements();
            if (nValidElements != 0)
            {
                // UPGRADE_WARNING: Lower bound of array ValidStations was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                var ValidStations = new int[nValidElements + 1];
                nValidCount = 1;
                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                nRows = nValidElements - mnRowsForSpread + 1;
                if (nRows < 1)
                {
                    nRowOffset = Conversion.Int(nValidCount / 2);
                    nValidElement = ValidStations[nRowOffset];
                    var loopTo2 = nValidElements - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                        dBzScMav = dBzScMav + RawData[ValidStations[nElement]].dBzSc;
                    SfeData[nValidElement].dBzMAv = dBzScMav / nValidElements;
                }
                else
                {
                    var loopTo3 = nRows;
                    for (nRow = 1; nRow <= loopTo3; nRow++)
                    {
                        dBzScMav = 0d;
                        var loopTo4 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo4; nElement++)
                            dBzScMav = dBzScMav + SfeData[ValidStations[nRow + nElement]].dBzSc;
                        nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                        nValidElement = ValidStations[nRow + nRowOffset];
                        SfeData[nValidElement].dBzMAv = dBzScMav / mnRowsForSpread;
                    }

                    dBzEst = SfeData[ValidStations[1 + nRowOffset]].dBzMAv;
                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (SfeData[nElement].dBzMAv == 0d)
                        {
                            SfeData[nElement].dBzMAv = dBzEst;
                        }
                        else
                        {
                            dBzEst = SfeData[nElement].dBzMAv;
                        }
                    }

                }
            }

            dAveBcMav = 0d;
            dStdBcMav = 0d;
            dAveDipcMav = 0d;
            dStdDipcMav = 0d;
            dAvedBMav = 0d;
            dStddBMav = 0d;
            dAvedDipMav = 0d;
            dStddDipMav = 0d;
            dAveBtDipMav = 0d;
            dStdBtDipMav = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                dBx = mdSfeBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdSfeByCorr[nElement] * Sin(RawData[nElement].Highside);
                dBy = mdSfeBxCorr[nElement] * Sin(RawData[nElement].Highside) + mdSfeByCorr[nElement] * Cos(RawData[nElement].Highside);
                dBz = RawData[nElement].Bz - SfeData[nElement].dBzMAv;

                SfeData[nElement].AzLcMAv = modCalculations.AzmVal(modSupport.Angle(dBx * Cos(RawData[nElement].Inclination) + dBz * Sin(RawData[nElement].Inclination), -dBy));

                SfeData[nElement].BcMav = Sqrt(Pow(dBx, 2d) + Pow(dBy, 2d) + Pow(dBz, 2d));
                Bvc = -dBx * Sin(RawData[nElement].Inclination) + dBz * Cos(RawData[nElement].Inclination);
                Bnc = Sqrt(Pow(SfeData[nElement].BcMav, 2d) - Pow(Bvc, 2d));
                SfeData[nElement].DipcMav = modSupport.Angle(Bnc, Bvc);
                SfeData[nElement].dBMav = SfeData[nElement].BcMav - InputData[nElement].Be;
                SfeData[nElement].dDipMav = SfeData[nElement].DipcMav - InputData[nElement].Dipe;
                SfeData[nElement].BtDipMav = Sqrt(Pow(SfeData[nElement].dBMav, 2d) + Pow(SfeData[nElement].dDipMav * SfeData[nElement].BcMav, 2d));

                if (modSupport.BitGet(InputData[nElement].Flag, 0))
                {

                    nCount = nCount + 1;

                    dAveBcMav = dAveBcMav + SfeData[nElement].BcMav;
                    dStdBcMav = dStdBcMav + Pow(SfeData[nElement].BcMav, 2d);

                    dAveDipcMav = dAveDipcMav + SfeData[nElement].DipcMav;
                    dStdDipcMav = dStdDipcMav + Pow(SfeData[nElement].DipcMav, 2d);

                    dAvedBMav = dAvedBMav + SfeData[nElement].dBMav;
                    dStddBMav = dStddBMav + Pow(SfeData[nElement].dBMav, 2d);

                    dAvedDipMav = dAvedDipMav + SfeData[nElement].dDipMav;
                    dStddDipMav = dStddDipMav + Pow(SfeData[nElement].dDipMav, 2d);

                    dAveBtDipMav = dAveBtDipMav + SfeData[nElement].BtDipMav;
                    dStdBtDipMav = dStdBtDipMav + Pow(SfeData[nElement].BtDipMav, 2d);

                }

            }

            if (nCount > 0)
            {
                Sfe.BcMavAve = dAveBcMav / nCount;
                Sfe.DipcMavAve = dAveDipcMav / nCount;
                Sfe.dBMavAve = dAvedBMav / nCount;
                Sfe.dDipMavAve = dAvedDipMav / nCount;
                Sfe.BtDipMavAve = dAveBtDipMav / nCount;
            }

            if (nCount > 1)
            {
                Sfe.BcMavStd = Sqrt((dStdBcMav - dAveBcMav * dAveBcMav / nCount) / (nCount - 1));
                Sfe.DipcMavStd = Sqrt((dStdDipcMav - dAveDipcMav * dAveDipcMav / nCount) / (nCount - 1));
                Sfe.dBMavStd = Sqrt((dStddBMav - dAvedBMav * dAvedBMav / nCount) / (nCount - 1));
                Sfe.dDipMavStd = Sqrt((dStddDipMav - dAvedDipMav * dAvedDipMav / nCount) / (nCount - 1));
                Sfe.BtDipMavStd = Sqrt((dStdBtDipMav - dAveBtDipMav * dAveBtDipMav / nCount) / (nCount - 1));
            }

        }

        private void CalcTfcMav(ref int nElements)
        {

            int nValidCount;
            int nElement;
            var nCount = default(int);
            int nRows;
            int nValidElements;
            var nRowOffset = default(int);
            int nRow;
            int nValidElement;

            double dBx;
            double dBy;
            double dBz;
            double Ben;
            double Bev;
            double Bze;
            double Bvc;
            double Bnc;
            double dBzEst;
            var dBzScMav = default(double);

            double dAveBcMav;
            double dStdBcMav;
            double dAveDipcMav;
            double dStdDipcMav;
            double dAvedBMav;
            double dStddBMav;
            double dAvedDipMav;
            double dStddDipMav;
            double dAveBtDipMav;
            double dStdBtDipMav;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                Ben = InputData[nElement].Be * Cos(InputData[nElement].Dipe);
                Bev = InputData[nElement].Be * Sin(InputData[nElement].Dipe);

                Bze = Ben * Sin(RawData[nElement].Inclination) * Cos(TfcData[nElement].AzSc) + Bev * Cos(RawData[nElement].Inclination);
                TfcData[nElement].dBzSc = RawData[nElement].Bz - Bze;
            }

            nValidElements = CountValidElements();
            if (nValidElements != 0)
            {
                // UPGRADE_WARNING: Lower bound of array ValidStations was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                var ValidStations = new int[nValidElements + 1];
                nValidCount = 0;
                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                nRows = nValidElements - mnRowsForSpread + 1;
                if (nRows < 1)
                {
                    nRowOffset = Conversion.Int(nValidCount / 2);
                    nValidElement = ValidStations[nRowOffset];
                    var loopTo2 = nValidElements - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                        dBzScMav = dBzScMav + RawData[ValidStations[nElement]].dBzSc;
                    TfcData[nValidElement].dBzMAv = dBzScMav / nValidElements;
                }
                else
                {
                    var loopTo3 = nRows - 1;
                    for (nRow = 0; nRow <= loopTo3; nRow++)
                    {
                        dBzScMav = 0d;
                        var loopTo4 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo4; nElement++)
                            dBzScMav = dBzScMav + TfcData[ValidStations[nRow + nElement]].dBzSc;
                        nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                        nValidElement = ValidStations[nRow + nRowOffset];
                        TfcData[nValidElement].dBzMAv = dBzScMav / mnRowsForSpread;
                    }

                    dBzEst = TfcData[ValidStations[nRowOffset]].dBzMAv;
                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (TfcData[nElement].dBzMAv == 0d)
                        {
                            TfcData[nElement].dBzMAv = dBzEst;
                        }
                        else
                        {
                            dBzEst = TfcData[nElement].dBzMAv;
                        }
                    }

                }
            }

            dAveBcMav = 0d;
            dStdBcMav = 0d;
            dAveDipcMav = 0d;
            dStdDipcMav = 0d;
            dAvedBMav = 0d;
            dStddBMav = 0d;
            dAvedDipMav = 0d;
            dStddDipMav = 0d;
            dAveBtDipMav = 0d;
            dStdBtDipMav = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                dBx = mdTfcBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdTfcByCorr[nElement] * Sin(RawData[nElement].Highside);
                dBy = mdTfcBxCorr[nElement] * Sin(RawData[nElement].Highside) + mdTfcByCorr[nElement] * Cos(RawData[nElement].Highside);
                dBz = RawData[nElement].Bz - TfcData[nElement].dBzMAv;

                TfcData[nElement].AzLcMAv = modCalculations.AzmVal(modSupport.Angle(dBx * Cos(RawData[nElement].Inclination) + dBz * Sin(RawData[nElement].Inclination), -dBy));

                TfcData[nElement].BcMav = Sqrt(Pow(dBx, 2d) + Pow(dBy, 2d) + Pow(dBz, 2d));
                Bvc = -dBx * Sin(RawData[nElement].Inclination) + dBz * Cos(RawData[nElement].Inclination);
                Bnc = Sqrt(Pow(TfcData[nElement].BcMav, 2d) - Pow(Bvc, 2d));
                TfcData[nElement].DipcMav = modSupport.Angle(Bnc, Bvc);
                TfcData[nElement].dBMav = TfcData[nElement].BcMav - InputData[nElement].Be;
                TfcData[nElement].dDipMav = TfcData[nElement].DipcMav - InputData[nElement].Dipe;
                TfcData[nElement].BtDipMav = Sqrt(Pow(TfcData[nElement].dBMav, 2d) + Pow(TfcData[nElement].dDipMav * TfcData[nElement].BcMav, 2d));

                if (modSupport.BitGet(InputData[nElement].Flag, 0))
                {

                    nCount = nCount + 1;

                    dAveBcMav = dAveBcMav + TfcData[nElement].BcMav;
                    dStdBcMav = dStdBcMav + Pow(TfcData[nElement].BcMav, 2d);

                    dAveDipcMav = dAveDipcMav + TfcData[nElement].DipcMav;
                    dStdDipcMav = dStdDipcMav + Pow(TfcData[nElement].DipcMav, 2d);

                    dAvedBMav = dAvedBMav + TfcData[nElement].dBMav;
                    dStddBMav = dStddBMav + Pow(TfcData[nElement].dBMav, 2d);

                    dAvedDipMav = dAvedDipMav + TfcData[nElement].dDipMav;
                    dStddDipMav = dStddDipMav + Pow(TfcData[nElement].dDipMav, 2d);

                    dAveBtDipMav = dAveBtDipMav + TfcData[nElement].BtDipMav;
                    dStdBtDipMav = dStdBtDipMav + Pow(TfcData[nElement].BtDipMav, 2d);

                }

            }

            if (nCount > 0)
            {
                Tfc.BcMavAve = dAveBcMav / nCount;
                Tfc.DipcMavAve = dAveDipcMav / nCount;
                Tfc.dBMavAve = dAvedBMav / nCount;
                Tfc.dDipMavAve = dAvedDipMav / nCount;
                Tfc.BtDipMavAve = dAveBtDipMav / nCount;
            }

            if (nCount > 1)
            {
                Tfc.BcMavStd = Sqrt((dStdBcMav - dAveBcMav * dAveBcMav / nCount) / (nCount - 1));
                Tfc.DipcMavStd = Sqrt((dStdDipcMav - dAveDipcMav * dAveDipcMav / nCount) / (nCount - 1));
                Tfc.dBMavStd = Sqrt((dStddBMav - dAvedBMav * dAvedBMav / nCount) / (nCount - 1));
                Tfc.dDipMavStd = Sqrt((dStddDipMav - dAvedDipMav * dAvedDipMav / nCount) / (nCount - 1));
                Tfc.BtDipMavStd = Sqrt((dStdBtDipMav - dAveBtDipMav * dAveBtDipMav / nCount) / (nCount - 1));
            }

        }

        private void CalcDiyMav(ref int nElements)
        {

            int nValidCount;
            int nElement;
            var nCount = default(int);
            int nRows;
            int nValidElements;
            var nRowOffset = default(int);
            int nRow;
            int nValidElement;

            double dBx;
            double dBy;
            double dBz;
            double Ben;
            double Bev;
            double Bze;
            double Bvc;
            double Bnc;
            double dBzEst;
            var dBzScMav = default(double);

            double dAveBcMav;
            double dStdBcMav;
            double dAveDipcMav;
            double dStdDipcMav;
            double dAvedBMav;
            double dStddBMav;
            double dAvedDipMav;
            double dStddDipMav;
            double dAveBtDipMav;
            double dStdBtDipMav;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                Ben = InputData[nElement].Be * Cos(InputData[nElement].Dipe); // 31895
                Bev = InputData[nElement].Be * Sin(InputData[nElement].Dipe); // -40737

                Bze = Ben * Sin(RawData[nElement].Inclination) * Cos(DiyData[nElement].AzSc) + Bev * Cos(RawData[nElement].Inclination); // -41483
                DiyData[nElement].dBzSc = mdDiyBzCorr[nElement] - Bze; // -283.38
            }

            nValidElements = CountValidElements();
            if (nValidElements != 0)
            {
                var ValidStations = new int[nValidElements + 1];
                nValidCount = 0;
                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                nRows = nValidElements - mnRowsForSpread + 1;
                if (nRows < 1)
                {
                    nRowOffset = Conversion.Int(nValidCount / 2);
                    nValidElement = ValidStations[nRowOffset];
                    var loopTo2 = nValidElements - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                        dBzScMav = dBzScMav + RawData[ValidStations[nElement]].dBzSc;
                    DiyData[nValidElement].dBzMAv = dBzScMav / nValidElements;
                }
                else
                {
                    var loopTo3 = nRows - 1;
                    for (nRow = 0; nRow <= loopTo3; nRow++)
                    {
                        dBzScMav = 0d;
                        var loopTo4 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo4; nElement++)
                            dBzScMav = dBzScMav + DiyData[ValidStations[nRow + nElement]].dBzSc;
                        nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                        nValidElement = ValidStations[nRow + nRowOffset];
                        DiyData[nValidElement].dBzMAv = dBzScMav / mnRowsForSpread;
                    }

                    dBzEst = DiyData[ValidStations[nRowOffset]].dBzMAv;
                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (DiyData[nElement].dBzMAv == 0d)
                        {
                            DiyData[nElement].dBzMAv = dBzEst;
                        }
                        else
                        {
                            dBzEst = DiyData[nElement].dBzMAv;
                        }
                    }

                }
            }

            dAveBcMav = 0d;
            dStdBcMav = 0d;
            dAveDipcMav = 0d;
            dStdDipcMav = 0d;
            dAvedBMav = 0d;
            dStddBMav = 0d;
            dAvedDipMav = 0d;
            dStddDipMav = 0d;
            dAveBtDipMav = 0d;
            dStdBtDipMav = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                dBx = mdDiyBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdDiyByCorr[nElement] * Sin(RawData[nElement].Highside); // -22759
                dBy = mdDiyBxCorr[nElement] * Sin(RawData[nElement].Highside) + mdDiyByCorr[nElement] * Cos(RawData[nElement].Highside); // -22390
                                                                                                                                         // dBz = RawData(nElement).Bz - DiyData(nElement).dBzMAv   '-41205
                dBz = mdDiyBzCorr[nElement] - DiyData[nElement].dBzMAv; // -41205

                DiyData[nElement].AzLcMAv = modCalculations.AzmVal(modSupport.Angle(dBx * Cos(RawData[nElement].Inclination) + dBz * Sin(RawData[nElement].Inclination), -dBy)); // 137.107

                DiyData[nElement].BcMav = Sqrt(Pow(dBx, 2d) + Pow(dBy, 2d) + Pow(dBz, 2d)); // 52126
                Bvc = -dBx * Sin(RawData[nElement].Inclination) + dBz * Cos(RawData[nElement].Inclination); // -40435
                Bnc = Sqrt(Pow(DiyData[nElement].BcMav, 2d) - Pow(Bvc, 2d)); // 32897
                DiyData[nElement].DipcMav = modSupport.Angle(Bnc, Bvc); // -50.869
                DiyData[nElement].dBMav = DiyData[nElement].BcMav - InputData[nElement].Be; // 388.128
                DiyData[nElement].dDipMav = DiyData[nElement].DipcMav - InputData[nElement].Dipe; // 1.072
                DiyData[nElement].BtDipMav = Sqrt(Pow(DiyData[nElement].dBMav, 2d) + Pow(DiyData[nElement].dDipMav * DiyData[nElement].BcMav, 2d));

                if (modSupport.BitGet(InputData[nElement].Flag, 0))
                {

                    nCount = nCount + 1;

                    dAveBcMav = dAveBcMav + DiyData[nElement].BcMav;
                    dStdBcMav = dStdBcMav + Pow(DiyData[nElement].BcMav, 2d);

                    dAveDipcMav = dAveDipcMav + DiyData[nElement].DipcMav;
                    dStdDipcMav = dStdDipcMav + Pow(DiyData[nElement].DipcMav, 2d);

                    dAvedBMav = dAvedBMav + DiyData[nElement].dBMav;
                    dStddBMav = dStddBMav + Pow(DiyData[nElement].dBMav, 2d);

                    dAvedDipMav = dAvedDipMav + DiyData[nElement].dDipMav;
                    dStddDipMav = dStddDipMav + Pow(DiyData[nElement].dDipMav, 2d);

                    dAveBtDipMav = dAveBtDipMav + DiyData[nElement].BtDipMav;
                    dStdBtDipMav = dStdBtDipMav + Pow(DiyData[nElement].BtDipMav, 2d);

                }

            }

            if (nCount > 0)
            {
                Diy.BcMavAve = dAveBcMav / nCount;
                Diy.DipcMavAve = dAveDipcMav / nCount;
                Diy.dBMavAve = dAvedBMav / nCount;
                Diy.dDipMavAve = dAvedDipMav / nCount;
                Diy.BtDipMavAve = dAveBtDipMav / nCount;
            }

            if (nCount > 1)
            {
                Diy.BcMavStd = Sqrt((dStdBcMav - dAveBcMav * dAveBcMav / nCount) / (nCount - 1));
                Diy.DipcMavStd = Sqrt((dStdDipcMav - dAveDipcMav * dAveDipcMav / nCount) / (nCount - 1));
                Diy.dBMavStd = Sqrt((dStddBMav - dAvedBMav * dAvedBMav / nCount) / (nCount - 1));
                Diy.dDipMavStd = Sqrt((dStddDipMav - dAvedDipMav * dAvedDipMav / nCount) / (nCount - 1));
                Diy.BtDipMavStd = Sqrt((dStdBtDipMav - dAveBtDipMav * dAveBtDipMav / nCount) / (nCount - 1));
            }

        }

        private void CalcTfcSxy(ref int nElements)
        {

            int nCount;
            int nElement;
            int nRow;
            int nRows;
            int nValidElement;
            int nValidElements;
            int nValidCount;
            var nRowOffset = default(int);
            int nIndex;

            double Bxp, Bc2, Bzc;
            double Bvc, Bnc, dDip;
            double sDip, cDip;
            double sInc, cInc;
            double sAzSC, cAzSC;
            double denom;

            double dAveSxy;
            double dAveSxyMav;
            double dStdSxy;
            double dSxyEst;

            if (mbIfrData)
            {

                nCount = 0;
                dAveSxy = 0d;
                dStdSxy = 0d;
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {
                    Bzc = RawData[nElement].Bz - TfcData[nElement].dBzSc;
                    Bc2 = Pow(mdTfcBxCorr[nElement], 2d) + Pow(mdTfcByCorr[nElement], 2d) + Pow(Bzc, 2d);
                    Bxp = mdTfcBxCorr[nElement] * Cos(RawData[nElement].Highside) - mdTfcByCorr[nElement] * Sin(RawData[nElement].Highside);
                    sDip = Sin(InputData[nElement].Dipe);
                    cDip = Cos(InputData[nElement].Dipe);
                    sInc = Sin(RawData[nElement].Inclination);
                    cInc = Cos(RawData[nElement].Inclination);
                    sAzSC = Sin(RawData[nElement].AzSc);
                    cAzSC = Cos(RawData[nElement].AzSc);
                    Bvc = -Bxp * sInc + Bzc * cInc;
                    Bnc = Sqrt(Bc2 - Bvc * Bvc);
                    dDip = modSupport.Angle(Bnc, Bvc) - InputData[nElement].Dipe;
                    denom = cDip * cInc - sDip * sInc * cAzSC;
                    denom = denom * (cDip * sInc * cAzSC + sDip * cInc);
                    if (Abs(denom) < 0.01d)
                    {
                        modSupport.BitSet(ref TfcData[nElement].Flag, 4, true);
                        TfcData[nElement].Sxy = modConstant.gcInfinity;
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nElement].Flag, 4, false);
                        TfcData[nElement].Sxy = (Pow(sInc * sAzSC, 2d) - 1d) * modConstant.gcPi * dDip / (1.8d * denom);
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nCount = nCount + 1;
                            dAveSxy = dAveSxy + TfcData[nElement].Sxy;
                            dStdSxy = dStdSxy + Pow(TfcData[nElement].Sxy, 2d);
                        }
                    }
                }

                if (nCount == 0)
                {
                    Tfc.SxyAve = 0d;
                }
                else
                {
                    Tfc.SxyAve = dAveSxy / nCount;
                }

                if (nCount < 2)
                {
                    Tfc.SxyStd = 0d;
                }
                else
                {
                    Tfc.SxyStd = Sqrt((dStdSxy - dAveSxy * dAveSxy / nCount) / (nCount - 1));
                }

                nValidElements = CountValidElements();
                if (nValidElements != 0)
                {

                    // UPGRADE_WARNING: Lower bound of array ValidStations was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                    var ValidStations = new int[nValidElements + 1];
                    nValidCount = 0;
                    var loopTo1 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo1; nElement++)
                    {
                        if (modSupport.BitGet(RawData[nElement].Flag, 0))
                        {
                            if (!modSupport.BitGet(TfcData[nElement].Flag, 4))
                            {
                                ValidStations[nValidCount] = nElement;
                                nValidCount = nValidCount + 1;
                            }
                        }
                    }

                    nRows = nValidCount - mnRowsForSpread;
                    if (nValidCount == 0)
                    {
                        nRowOffset = Conversion.Int(nElements / 2);
                        TfcData[nRowOffset].SxyMav = 0d;
                    }
                    else if (nRows < 1)
                    {
                        nCount = 0;
                        dAveSxyMav = 0d;
                        nRowOffset = Max(1, Conversion.Int(nElements / 2));
                        var loopTo4 = nValidElements - 1;
                        for (nValidElement = 0; nValidElement <= loopTo4; nValidElement++)
                        {
                            if (ValidStations[nValidElement] != 0)
                            {
                                if (!modSupport.BitGet(TfcData[ValidStations[nValidElement]].Flag, 4))
                                {
                                    nCount = nCount + 1;
                                    dAveSxyMav = dAveSxyMav + TfcData[ValidStations[nValidElement]].Sxy;
                                }
                            }
                        }
                        TfcData[nRowOffset].SxyMav = dAveSxyMav / nValidCount;
                    }
                    else
                    {
                        // UPGRADE_WARNING: Lower bound of array dSxyMav was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                        var dSxyMav = new double[mnRowsForSpread + 1];
                        var loopTo2 = nRows;
                        for (nRow = 0; nRow <= loopTo2; nRow++)
                        {
                            nCount = 0;
                            dAveSxyMav = 0d;
                            var loopTo3 = mnRowsForSpread - 1;
                            for (nIndex = 0; nIndex <= loopTo3; nIndex++)
                            {
                                if (!modSupport.BitGet(TfcData[ValidStations[nRow + nIndex]].Flag, 4))
                                {
                                    dSxyMav[nIndex] = TfcData[ValidStations[nRow + nIndex]].Sxy;
                                }
                                else
                                {
                                    dSxyMav[nIndex] = 0d;
                                }
                                nCount = nCount + 1;
                                dAveSxyMav = dAveSxyMav + dSxyMav[nIndex];
                            }
                            nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                            nValidElement = ValidStations[nRow + nRowOffset];
                            TfcData[nValidElement].SxyMav = dAveSxyMav / nCount;
                        }
                    }

                    if (nValidCount == 0)
                    {
                        dSxyEst = 0d;
                    }
                    else if (nRows < 1)
                    {
                        dSxyEst = Tfc.SxyAve;
                    }
                    else
                    {
                        dSxyEst = TfcData[ValidStations[nRowOffset]].SxyMav;
                    }

                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (TfcData[nElement].SxyMav == 0d)
                        {
                            TfcData[nElement].SxyMav = dSxyEst;
                        }
                        else
                        {
                            dSxyEst = TfcData[nElement].SxyMav;
                        }
                    }

                }
            }

            else
            {

                var loopTo6 = nElements - 1;
                for (nElement = 0; nElement <= loopTo6; nElement++)
                {
                    TfcData[nElement].Sxy = 0d;
                    TfcData[nElement].SxyMav = 0d;
                }

            }

        }

        private void CalcTfc(ref int nElements)
        {

            int nElement;
            int nRow;
            int nRows;
            int nRowOffset;
            int nValidElement;
            int nValidElements;
            int nValidCount;

            var dXVal = default(double);
            var dYVal = default(double);
            var dZVal = default(double);
            double dStudentT;
            double dStdErr;

            double[] aBx;
            double[] aBy;
            double[] aBz;
            double[] aBr;

            double[] dError;
            double[] dBError;
            double[,] dInvMatrix;
            double[,] dMatrixMMult;

            var dMatrix = new double[4, 4];
            var dVector = new double[4, 4];

            string sMsg;

            nValidElements = CountValidElements();

            if (nValidElements < mcRowsForCalcs)
            {
                sMsg = "Insufficient data to perform TFC calculations." + Environment.NewLine + "A minimum of " + mcRowsForCalcs + " survey stations are necessary";
                modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
            }
            else
            {

                dBError = new double[nElements];
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                    dBError[nElement] = Pow(RawData[nElement].Bx, 2d) + Pow(RawData[nElement].By, 2d) + Pow(RawData[nElement].Bz, 2d) - Pow(InputData[nElement].Be, 2d);

                var ValidStations = new int[nValidElements];
                nValidCount = -1;
                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        nValidCount = nValidCount + 1;
                        ValidStations[nValidCount] = nElement;
                    }
                }

                aBx = new double[mnRowsForSpread];
                aBy = new double[mnRowsForSpread];
                aBz = new double[mnRowsForSpread];
                dError = new double[mnRowsForSpread];
                aBr = new double[mnRowsForSpread];

                mnValidTfcdBx = 0;
                mnValidTfcdBy = 0;
                mnValidTfcdBz = 0;
                Tfc.dBxAvex = 0d;
                Tfc.dByAvex = 0d;
                dStudentT = modMathFuncs.TInv_dist(0.05d, mnRowsForSpread - 3);

                nRows = nValidElements - mnRowsForSpread + 1;
                nRowOffset = Conversion.Int(mnRowsForSpread / 2);

                var loopTo2 = nRows - 1;
                for (nRow = 0; nRow <= loopTo2; nRow++)
                {

                    var loopTo3 = mnRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo3; nElement++)
                    {
                        aBr[nElement] = dBError[ValidStations[nRow + nElement]];
                        aBx[nElement] = RawData[ValidStations[nRow + nElement]].Bx;
                        aBy[nElement] = RawData[ValidStations[nRow + nElement]].By;
                        aBz[nElement] = RawData[ValidStations[nRow + nElement]].Bz;
                    }

                    dMatrix[1, 1] = modCalculations.SumSquares(aBx);
                    dMatrix[1, 2] = modCalculations.SumProduct(aBx, aBy);
                    dMatrix[1, 3] = modCalculations.SumProduct(aBx, aBz);

                    dMatrix[2, 1] = modCalculations.SumProduct(aBy, aBx);
                    dMatrix[2, 2] = modCalculations.SumSquares(aBy);
                    dMatrix[2, 3] = modCalculations.SumProduct(aBy, aBz);

                    dMatrix[3, 1] = modCalculations.SumProduct(aBz, aBx);
                    dMatrix[3, 2] = modCalculations.SumProduct(aBz, aBy);
                    dMatrix[3, 3] = modCalculations.SumSquares(aBz);

                    dVector[1, 1] = modCalculations.SumProduct(aBx, aBr) / 2d;
                    dVector[2, 1] = modCalculations.SumProduct(aBy, aBr) / 2d;
                    dVector[3, 1] = modCalculations.SumProduct(aBz, aBr) / 2d;

                    nValidElement = ValidStations[nRow + nRowOffset];
                    dInvMatrix = modCalculations.CalcMInverse(dMatrix);

                    dMatrixMMult = modCalculations.CalcMMult(dInvMatrix, dVector);
                    TfcData[nValidElement].dBx = dMatrixMMult[1, 1];
                    TfcData[nValidElement].dBy = dMatrixMMult[2, 1];
                    TfcData[nValidElement].dBz = dMatrixMMult[3, 1];

                    var loopTo4 = mnRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo4; nElement++)
                    {
                        dError[nElement] = aBx[nElement] * TfcData[nValidElement].dBx + aBy[nElement] * TfcData[nValidElement].dBy + aBz[nElement] * TfcData[nValidElement].dBz;
                        dError[nElement] = dError[nElement] - 0.5d * aBr[nElement];
                    }

                    dStdErr = modCalculations.SumSquares(dError) / (mnRowsForSpread - 3);
                    TfcData[nValidElement].dBxAcc = Sqrt(dInvMatrix[1, 1] * dStdErr);
                    TfcData[nValidElement].dByAcc = Sqrt(dInvMatrix[2, 2] * dStdErr);
                    TfcData[nValidElement].dBzAcc = Sqrt(dInvMatrix[3, 3] * dStdErr);

                    if (TfcData[nValidElement].dBxAcc * dStudentT > Abs(TfcData[nValidElement].dBx))
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 1, true);
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 1, false);
                        dXVal = (dXVal + Pow(Tfc.dBxAvex - TfcData[nValidElement].dBx, 2d) / (mnValidTfcdBx + 1)) * mnValidTfcdBx / (mnValidTfcdBx + 1);
                        Tfc.dBxAvex = (mnValidTfcdBx * Tfc.dBxAvex + TfcData[nValidElement].dBx) / (mnValidTfcdBx + 1);
                        mnValidTfcdBx = mnValidTfcdBx + 1;
                    }

                    if (TfcData[nValidElement].dByAcc * dStudentT > Abs(TfcData[nValidElement].dBy))
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 2, true);
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 2, false);
                        dYVal = (dYVal + Pow(Tfc.dByAvex - TfcData[nValidElement].dBy, 2d) / (mnValidTfcdBy + 1)) * mnValidTfcdBy / (mnValidTfcdBy + 1);
                        Tfc.dByAvex = (mnValidTfcdBy * Tfc.dByAvex + TfcData[nValidElement].dBy) / (mnValidTfcdBy + 1);
                        mnValidTfcdBy = mnValidTfcdBy + 1;
                    }

                    // Map TfcdBz to Mean All 
                    if (TfcData[nValidElement].dBzAcc * dStudentT > Abs(TfcData[nValidElement].dBz))
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 5, true);
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 5, false);
                        dZVal = (dZVal + Pow(Tfc.dBzAve - TfcData[nValidElement].dBz, 2d) / (mnValidTfcdBz + 1)) * mnValidTfcdBz / (mnValidTfcdBz + 1);
                        Tfc.dBzAve = (mnValidTfcdBz * Tfc.dBzAve + TfcData[nValidElement].dBz) / (mnValidTfcdBz + 1);
                        mnValidTfcdBz = mnValidTfcdBz + 1;
                    }

                }

                if (mnValidTfcdBx > 1)
                {
                    Tfc.dBxStdx = Sqrt(dXVal * mnValidTfcdBx / (mnValidTfcdBx - 1));
                }
                else
                {
                    Tfc.dBxStdx = 0d;
                }

                if (mnValidTfcdBy > 1)
                {
                    Tfc.dByStdx = Sqrt(dYVal * mnValidTfcdBy / (mnValidTfcdBy - 1));
                }
                else
                {
                    Tfc.dByStdx = 0d;
                }
            }

        }

        public bool ShowOptions()
        {

            string sMsg;

            sMsg = "This module is currently under construction." + Environment.NewLine + Environment.NewLine;
            sMsg = sMsg + "When complete, it will provide options like updating the Cazandra license and setting units etc. "; // & vbCrLf
            modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
            return default;

        }

        public bool ShowHelp()
        {

            string sMsg;

            sMsg = "This module is currently under construction." + Environment.NewLine + Environment.NewLine;
            sMsg = sMsg + "Integrated help is always the last module in an application to be completed. " + Environment.NewLine;
            sMsg = sMsg + "Hopefully this one will be completed before too long."; // & vbCrLf
            modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
            return default;

        }

        public bool CalculateRawValues()
        {

            bool bFlag;

            int nElement;
            int nElements;
            int nRow;
            int nRows;
            int nIndex;
            int nQuadType;
            int nCentre;

            double dSumAzLcRaw;
            double dSeed;
            double dAltSeed;
            double dAltAzSc;

            double dGt1;
            double dBc1;
            double dDipc1;
            double ddB1;
            double ddDip1;
            double dBtDip1;

            double dGt2;
            double dBc2;
            double dDipc2;
            double ddB2;
            double ddDip2;
            double dBtDip2;

            double ddBMax;
            double ddBMin;
            double ddDipMax;
            double ddDipMin;

            double dCtrDepth;
            double dA;
            double dB;
            double dAlpha;
            double dBeta;

            string sMsg;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;
            nElements = InputData.Count;

            nElement = 1;
            mbBtUnits = Sqrt(Pow(InputData[nElement].Bx, 2d) + Pow(InputData[nElement].By, 2d) + Pow(InputData[nElement].Bz, 2d)) > 1000d;

            nCentre = -1;
            dCtrDepth = -1;
            dAlpha = 0d;
            dBeta = 0d;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- if there are rotation shots, get the corrections to be applied
                // The centre data has to be applied to all surveys up until the survey depth
                // equals or is greater than the depth of the next rotation shot.

                // ----- if there are any rotation shots...
                if (mbDoBzMisCalcs & Centres.Count > 0)
                {

                    // ----- apply each Bz correction from the first rotation shot
                    // onward to the station before the next rotation shot

                    // ----- we start with a dCtrDepth of -1, so the routine will always look for the first rotation shot
                    // After that, we want to search for the depth of the next rotation shot.
                    if (InputData[nElement].Depth >= dCtrDepth)
                    {

                        // ----- loop until one of the rotation shots is valid
                        do
                        {
                            nCentre = nCentre + 1;
                            if (modSupport.BitGet(InputData[nCentre].Flag, 0))
                            {

                                dA = Centres[nCentre].MisAng; // * gcDeg2Rad
                                dB = Centres[nCentre].Dirn; // * gcDeg2Rad
                                dAlpha = dA * Cos(dB);
                                dBeta = dA * Sin(dB);

                                // ----- we want to apply these values up untl the depth of the next rotation shot, 
                                // so read the depth of the next rotation shot, unless this was the last rotation
                                // shot, in which case, we apply these values all the way to the end by making
                                // this centre depth infinity
                                if (nCentre == Centres.Count - 1)
                                {
                                    dCtrDepth = modConstant.gcInfinity;
                                }
                                else
                                {
                                    dCtrDepth = Centres[nCentre + 1].Depth;
                                }

                            }
                        }
                        while (InputData[nElement].Depth >= dCtrDepth & nCentre < Centres.Count - 1);

                    }
                }

                // ----- transfer the values from the Input array to the Raw array
                RawData.add(new clsRawData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                RawData[nElement].Flag = InputData[nElement].Flag;
                RawData[nElement].Depth = InputData[nElement].Depth;
                RawData[nElement].Gx = InputData[nElement].Gx;
                RawData[nElement].Gy = InputData[nElement].Gy;
                RawData[nElement].Gz = InputData[nElement].Gz;

                // ----- if IFR data, correct the Bx, By, Bz values with mdBGMis and mdBzOffset
                RawData[nElement].Bx = InputData[nElement].Bx * Cos(mdBGMis) + InputData[nElement].By * Sin(mdBGMis) + dAlpha * InputData[nElement].Bz;
                RawData[nElement].By = -InputData[nElement].Bx * Sin(mdBGMis) + InputData[nElement].By * Cos(mdBGMis) + dBeta * InputData[nElement].Bz;
                RawData[nElement].Bz = InputData[nElement].Bz - mdBzOffset - dAlpha * InputData[nElement].Bx - dBeta * InputData[nElement].By;

                // ----- calculate the inclination and highside for each element
                RawData[nElement].Inclination = modSupport.Angle(RawData[nElement].Gz, Sqrt(Pow(RawData[nElement].Gx, 2d) + Pow(RawData[nElement].Gy, 2d)));
                RawData[nElement].Highside = modSupport.Angle(-RawData[nElement].Gx, RawData[nElement].Gy);
                if (RawData[nElement].Highside < 0d)
                {
                    RawData[nElement].Highside = RawData[nElement].Highside + modConstant.gcTwoPi;
                }

            }

            // ----- use dAzLc2AzSc() to store the running difference between long collar and short collar azimuths
            // UPGRADE_WARNING: Lower bound of array dAzLc2AzSc was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            var dAzLc2AzSc = new double[nElements + 1];

            nRow = 1;
            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- calculate the raw long collar correction
                RawData[nElement].AzLc = CalcLcAzm(RawData[nElement].Bx, RawData[nElement].By, RawData[nElement].Bz, RawData[nElement].Highside, RawData[nElement].Inclination);

                // ----- if station is disabled (Flag(0) is False), then dSeed equals the Long Collar Azimuth
                if (!modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dSeed = RawData[nElement].AzLc;
                }
                else
                {
                    if (nRow > 1)
                    {
                        nRows = Min(mnRowsForSpread, nRow - 1);
                        dSumAzLcRaw = 0d;
                        var loopTo2 = nRow - 1;
                        for (nIndex = nRow - nRows; nIndex <= loopTo2; nIndex++)
                            dSumAzLcRaw = dSumAzLcRaw + dAzLc2AzSc[nIndex];
                        dSeed = RawData[nElement].AzLc + dSumAzLcRaw / nRows;
                    }
                    else
                    {
                        dSeed = RawData[nElement].AzLc;
                    }
                    nRow = nRow + 1;
                }

                // ----- Use the quadrant that minimises the difference between SC azimuth and the LC azimuth
                if (modSupport.BitGet(Raw.Flag, (int)eCazFlags.QuadMin))
                {

                    // ----- calculate the raw short collar correction
                    RawData[nElement].AzSc = CalcScAzmSeed(ref RawData[nElement].Bx, ref RawData[nElement].By, ref RawData[nElement].Bz, ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                    if (dSeed < modConstant.gcPi)
                    {
                        dAltSeed = modConstant.gcPiOver2 + (modConstant.gcPiOver2 - dSeed);
                    }
                    else
                    {
                        dAltSeed = modConstant.gc3PiOver2 + (modConstant.gc3PiOver2 - dSeed);
                    }

                    // dAltAzSc = CalcScAzm((RawData(nElement).Bx), (RawData(nElement).By), (RawData(nElement).Bz), (RawData(nElement).Highside), (RawData(nElement).Inclination), (InputData(nElement).Dipe), (InputData(nElement).Be), dAltSeed)
                    dAltAzSc = CalcScAzmSeed(ref RawData[nElement].Bx, ref RawData[nElement].By, ref RawData[nElement].Bz, ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dAltSeed);

                    if (Abs(RawData[nElement].AzLc - RawData[nElement].AzSc) > Abs(RawData[nElement].AzLc - dAltAzSc))
                    {
                        RawData[nElement].AzSc = dAltAzSc;
                    }
                }

                else
                {

                    // ----- calculate the raw short collar correction
                    RawData[nElement].AzSc = CalcScAzm(RawData[nElement].Bx, RawData[nElement].By, RawData[nElement].Bz, RawData[nElement].Highside, RawData[nElement].Inclination, InputData[nElement].Dipe, InputData[nElement].Be, dSeed);

                    // ----- forced quadrant correction (+1 = North, -1 = South)
                    if (modSupport.BitGet(Raw.Flag, (int)eCazFlags.QuadNorth))
                    {
                        nQuadType = 1;
                    }
                    else if (modSupport.BitGet(Raw.Flag, (int)eCazFlags.QuadSouth))
                    {
                        nQuadType = -1;
                    }
                    else    // If BitGet(Raw.Flag, eCazFlags.QuadCalc) Then
                    {
                        nQuadType = 0;
                    }

                    if (nQuadType != 0)
                    {
                        if (!modCalculations.IsSameQuadrant(RawData[nElement].AzSc, nQuadType))
                        {

                            modSupport.BitSet(ref RawData[nElement].Flag, 8, true);
                            dSeed = modCalculations.SelectSeed(RawData[nElement].AzSc, nQuadType);

                            // ----- recalculate the raw short collar correction
                            RawData[nElement].AzSc = CalcScAzmSeed(ref RawData[nElement].Bx, ref RawData[nElement].By, ref RawData[nElement].Bz, ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref InputData[nElement].Dipe, ref InputData[nElement].Be, dSeed);

                        }
                    }

                }

                // ----- if the row hasn't been set to ignore...
                // dAzLc2AzSc stores the difference between short collar and long collar azimuths
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {
                    dAzLc2AzSc[nRow - 1] = RawData[nElement].AzSc - RawData[nElement].AzLc;
                }

            }

            // ----- erase the temporary array
            // UPGRADE_NOTE: Erase was upgraded to System.Array.Clear. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            Array.Clear(dAzLc2AzSc, 0, dAzLc2AzSc.Length);

            // ----- calculate the GT, Bc, Dipc, dB and dDip for each row
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
            {

                // ----- calculate each Gt value. This code is derived from the B_dip-Raw module
                RawData[nElement].Gt = Sqrt(Pow(RawData[nElement].Gx, 2d) + Pow(RawData[nElement].Gy, 2d) + Pow(RawData[nElement].Gz, 2d));

                // ----- calculate each Bc value. This code is derived from the calc_B_dip module
                RawData[nElement].Bc = CalcBc(ref RawData[nElement].Bx, ref RawData[nElement].By, ref RawData[nElement].Bz);

                // ----- calculate each Dipc value. This code is derived from the calc_B_dip module
                RawData[nElement].Dipc = CalcDipc(ref RawData[nElement].Bx, ref RawData[nElement].By, ref RawData[nElement].Bz, ref RawData[nElement].Highside, ref RawData[nElement].Inclination, ref RawData[nElement].Bc);

                // ----- calculate the difference between Bc and Be values. This code is derived from the calc_B_dip_raw module
                RawData[nElement].dB = RawData[nElement].Bc - InputData[nElement].Be;

                // ----- calculate the difference between Dipc and Dipe values. This code is derived from the calc_B_dip_raw module
                RawData[nElement].dDip = RawData[nElement].Dipc - InputData[nElement].Dipe;

                // ----- calculate the BtDip value, which is a QC measure combing the accuracy of the measured dip and Btotal values
                RawData[nElement].BtDip = Sqrt(Pow(RawData[nElement].dB, 2d) + Pow(RawData[nElement].dDip * RawData[nElement].Bc, 2d));

            }

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGt1 = 0d;
            dBc1 = 0d;
            dDipc1 = 0d;
            ddB1 = 0d;
            ddDip1 = 0d;
            dBtDip1 = 0d;

            dGt2 = 0d;
            dBc2 = 0d;
            dDipc2 = 0d;
            ddB2 = 0d;
            ddDip2 = 0d;
            dBtDip2 = 0d;

            var loopTo4 = nElements - 1;
            for (nElement = 0; nElement <= loopTo4; nElement++)
            {

                // ----- if station is enabled (Flag(0) is True), then include the station
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {

                    nRows = nRows + 1;

                    // ----- running totals to calculate Mean
                    dGt1 = dGt1 + RawData[nElement].Gt;
                    dBc1 = dBc1 + RawData[nElement].Bc;
                    dDipc1 = dDipc1 + RawData[nElement].Dipc;
                    ddB1 = ddB1 + RawData[nElement].dB;
                    ddDip1 = ddDip1 + RawData[nElement].dDip;
                    dBtDip1 = dBtDip1 + RawData[nElement].BtDip;

                    // ----- running totals to calculate Standard Deviation
                    dGt2 = dGt2 + Pow(RawData[nElement].Gt, 2d);
                    dBc2 = dBc2 + Pow(RawData[nElement].Bc, 2d);
                    dDipc2 = dDipc2 + Pow(RawData[nElement].Dipc, 2d);
                    ddB2 = ddB2 + Pow(RawData[nElement].dB, 2d);
                    ddDip2 = ddDip2 + Pow(RawData[nElement].dDip, 2d);
                    dBtDip2 = dBtDip2 + Pow(RawData[nElement].BtDip, 2d);

                }

            }

            // ----- calculate the mean values
            Raw.GtAve = dGt1 / nRows;
            Raw.BcAve = dBc1 / nRows;
            Raw.DipcAve = dDipc1 / nRows;
            Raw.dBAve = ddB1 / nRows;
            Raw.dDipAve = ddDip1 / nRows;
            Raw.BtDipAve = dBtDip1 / nRows;

            // ----- calculate the standard deviation values
            // make sure there is at least one value
            if (nRows > 1)
            {
                Raw.GtStd = Sqrt((dGt2 - dGt1 * dGt1 / nRows) / (nRows - 1));
                Raw.BcStd = Sqrt((dBc2 - dBc1 * dBc1 / nRows) / (nRows - 1));
                Raw.DipcStd = Sqrt((dDipc2 - dDipc1 * dDipc1 / nRows) / (nRows - 1));
                Raw.dBStd = Sqrt((ddB2 - ddB1 * ddB1 / nRows) / (nRows - 1));
                Raw.dDipStd = Sqrt((ddDip2 - ddDip1 * ddDip1 / nRows) / (nRows - 1));
                Raw.BtDipStd = Sqrt((dBtDip2 - dBtDip1 * dBtDip1 / nRows) / (nRows - 1));
            }
            else
            {
                Raw.GtStd = 0d;
                Raw.BcStd = 0d;
                Raw.DipcStd = 0d;
                Raw.dBStd = 0d;
                Raw.dDipStd = 0d;
                Raw.BtDipStd = 0d;
            }

            // ----- calculate the allowable minimum and maximum dB and dDip valuse
            // these are based on the mean plus and minus three standard deviations
            ddBMin = Raw.dBAve - 3d * Raw.dBStd;
            ddBMax = Raw.dBAve + 3d * Raw.dBStd;
            ddDipMin = Raw.dDipAve - 3d * Raw.dDipStd;
            ddDipMax = Raw.dDipAve + 3d * Raw.dDipStd;

            // ----- for each element, perform some quality checks
            bFlag = false;
            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- if station is enabled (Flag(0) is True), then check it against the min and max values
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {

                    // ----- check whether G total is within +/- 0.05 of 1 (G theoretical)
                    // if not, display a message and set Flag(5) so value is highlighted in spreadsheet
                    if (modSupport.BitGet(RawData[nElement].Flag, 0) & (RawData[nElement].Gt < mdGtMin | RawData[nElement].Gt > mdGtMax))
                    {

                        modSupport.BitSet(ref RawData[nElement].Flag, 5, true);
                        //TODO: Suhail - Depends on VB
                        //sMsg = "Measured Gtotal is outside expected range for row number " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(nElement + 1) + "." + Environment.NewLine;
                        sMsg = "Measured Gtotal is outside expected range for row number " + (nElement + 1) + "." + Environment.NewLine;
                        sMsg = sMsg + "Do you wish to invalidate this station?";
                        switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel + (int)MsgBoxStyle.DefaultButton2, "", ""))
                        {

                            case MsgBoxResult.Yes:
                                {
                                    bFlag = true;
                                    modSupport.BitSet(ref InputData[nElement].Flag, 0, false);
                                    modSupport.BitSet(ref RawData[nElement].Flag, 0, false);
                                    break;
                                }

                            case MsgBoxResult.Cancel:
                                {
                                    mbCancelled = true;
                                    return default;
                                }

                            default:
                                {
                                    break;
                                }

                        }
                    }

                    // ----- check whether dB is within 3 SD of the mean
                    // if not, display a message and set Flag(6) so value is highlighted in spreadsheet
                    if (modSupport.BitGet(RawData[nElement].Flag, 0) & (RawData[nElement].dB > ddBMax | RawData[nElement].dB < ddBMin))
                    {

                        // BitSet(RawData(nElement).Flag, 6, True)
                        //TODO: Suhail - Depends on VB
                        //sMsg = "Measured Btotal is outside expected range for row number " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(nElement + 1) + "." + Environment.NewLine;
                        sMsg = "Measured Btotal is outside expected range for row number " + (nElement + 1) + "." + Environment.NewLine;
                        sMsg = sMsg + "Do you wish to invalidate this station?";
                        switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel + (int)MsgBoxStyle.DefaultButton2, "", ""))
                        {

                            case MsgBoxResult.Yes:
                                {
                                    bFlag = true;
                                    modSupport.BitSet(ref InputData[nElement].Flag, 0, false);
                                    modSupport.BitSet(ref RawData[nElement].Flag, 0, false);
                                    break;
                                }

                            case MsgBoxResult.Cancel:
                                {
                                    mbCancelled = true;
                                    return default;
                                }

                            default:
                                {
                                    break;
                                }

                        }
                    }

                    // ----- check whether dDip is within 3 SD of the mean
                    // if not, display a message and set Flag(7) so value is highlighted in spreadsheet
                    if (modSupport.BitGet(RawData[nElement].Flag, 0) & (RawData[nElement].dDip > ddDipMax | RawData[nElement].dDip < ddDipMin))
                    {

                        modSupport.BitSet(ref RawData[nElement].Flag, 7, true);
                        //TODO: Suhail - Depends on VB
                        //sMsg = "Measured Dip is outside expected range for row number " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(nElement + 1) + "." + Environment.NewLine;
                        sMsg = "Measured Dip is outside expected range for row number " + (nElement + 1) + "." + Environment.NewLine;
                        sMsg = sMsg + "Do you wish to invalidate this station?";
                        switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel + (int)MsgBoxStyle.DefaultButton2, "", ""))
                        {

                            case MsgBoxResult.Yes:
                                {
                                    bFlag = true;
                                    modSupport.BitSet(ref InputData[nElement].Flag, 0, false);
                                    modSupport.BitSet(ref RawData[nElement].Flag, 0, false);
                                    break;
                                }

                            case MsgBoxResult.Cancel:
                                {
                                    mbCancelled = true;
                                    return default;
                                }

                            default:
                                {
                                    break;
                                }

                        }
                    }

                }

            }


            // ===== [SS:15/08/2006][Start] recalculate the averages and standard deviations based
            // on the stations that may have been invalidated after failing the checks
            if (bFlag)
            {

                nRows = 0;
                dGt1 = 0d;
                dBc1 = 0d;
                dDipc1 = 0d;
                ddB1 = 0d;
                ddDip1 = 0d;
                dGt2 = 0d;
                dBc2 = 0d;
                dDipc2 = 0d;
                ddB2 = 0d;
                ddDip2 = 0d;

                var loopTo6 = nElements - 1;
                for (nElement = 0; nElement <= loopTo6; nElement++)
                {

                    // ----- if station is enabled (Flag(0) is True), then include the station
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {

                        nRows = nRows + 1;

                        // ----- running totals to calculate Mean
                        dGt1 = dGt1 + RawData[nElement].Gt;
                        dBc1 = dBc1 + RawData[nElement].Bc;
                        dDipc1 = dDipc1 + RawData[nElement].Dipc;
                        ddB1 = ddB1 + RawData[nElement].dB;
                        ddDip1 = ddDip1 + RawData[nElement].dDip;

                        // ----- running totals to calculate Standard Deviation
                        dGt2 = dGt2 + Pow(RawData[nElement].Gt, 2d);
                        dBc2 = dBc2 + Pow(RawData[nElement].Bc, 2d);
                        dDipc2 = dDipc2 + Pow(RawData[nElement].Dipc, 2d);
                        ddB2 = ddB2 + Pow(RawData[nElement].dB, 2d);
                        ddDip2 = ddDip2 + Pow(RawData[nElement].dDip, 2d);

                    }

                }

                // ----- calculate the mean values
                Raw.GtAve = dGt1 / nRows;
                Raw.BcAve = dBc1 / nRows;
                Raw.DipcAve = dDipc1 / nRows;
                Raw.dBAve = ddB1 / nRows;
                Raw.dDipAve = ddDip1 / nRows;

                // ----- calculate the standard deviation values
                // make sure there is at least one value
                if (nRows > 1)
                {
                    Raw.GtStd = Sqrt((dGt2 - dGt1 * dGt1 / nRows) / (nRows - 1));
                    Raw.BcStd = Sqrt((dBc2 - dBc1 * dBc1 / nRows) / (nRows - 1));
                    Raw.DipcStd = Sqrt((dDipc2 - dDipc1 * dDipc1 / nRows) / (nRows - 1));
                    Raw.dBStd = Sqrt((ddB2 - ddB1 * ddB1 / nRows) / (nRows - 1));
                    Raw.dDipStd = Sqrt((ddDip2 - ddDip1 * ddDip1 / nRows) / (nRows - 1));
                }
                else
                {
                    Raw.GtStd = 0d;
                    Raw.BcStd = 0d;
                    Raw.DipcStd = 0d;
                    Raw.dBStd = 0d;
                    Raw.dDipStd = 0d;
                }

            }

            // ===== [SS:15/08/2006][End]


            // ===== the following code was translated from Anne's Validate_RawData

            // ----- Calculate highside spread
            CalcRawHsSpread(ref nElements);

            // ----- calculate raw moving averages
            CalcRawMav(ref nElements);

            CalcRawBGMis(ref nElements);

            CalcRawSxy(ref nElements);

            // ----- apply north corrections
            switch (mnNorthRef)
            {

                // ----- magnetic north reference
                case (int)modGlobal.eNorthRef.MagneticNorth:
                    {
                        var loopTo7 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo7; nElement++)
                        {
                            RawData[nElement].AzScTrue = RawData[nElement].AzSc;
                            RawData[nElement].AzLcTrue = RawData[nElement].AzLc;
                            RawData[nElement].AzLcMavTrue = RawData[nElement].AzLcMAv;
                        }

                        break;
                    }

                // ----- true north reference
                case (int)modGlobal.eNorthRef.TrueNorth:
                    {
                        var loopTo8 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo8; nElement++)
                        {
                            RawData[nElement].AzScTrue = modCalculations.AzmVal(RawData[nElement].AzSc + InputData[nElement].Decle);
                            RawData[nElement].AzLcTrue = modCalculations.AzmVal(RawData[nElement].AzLc + InputData[nElement].Decle);
                            RawData[nElement].AzLcMavTrue = modCalculations.AzmVal(RawData[nElement].AzLcMAv + InputData[nElement].Decle);

                            // ----- grid north reference
                        }

                        break;
                    }

                default:
                    {
                        var loopTo9 = nElements - 1;
                        for (nElement = 0; nElement <= loopTo9; nElement++)
                        {
                            RawData[nElement].AzScTrue = modCalculations.AzmVal(RawData[nElement].AzSc + InputData[nElement].Decle - mdConvergence);
                            RawData[nElement].AzLcTrue = modCalculations.AzmVal(RawData[nElement].AzLc + InputData[nElement].Decle - mdConvergence);
                            RawData[nElement].AzLcMavTrue = modCalculations.AzmVal(RawData[nElement].AzLcMAv + InputData[nElement].Decle - mdConvergence);
                        }

                        break;
                    }

            }

            return default;

        }

        private void CalcCentres(ref int nStartRow, ref int nEndRow)
        {

            bool bRecalc;

            int nRow;
            int nElement;
            int nElements;
            int nValid;
            int nCount;
            int nDof;
            int nClassCount;
            int nCentres;

            int lFlag;

            double dSumX;
            double dSumY;
            double dSumX2;
            double dSumY2;
            double dSumXY;

            double dSumZ;
            double dSumXZ;
            double dSumYZ;

            double dSumG2;
            double dSumG2X;
            double dSumG2Y;

            double dX;
            double dY;

            double dAlpha;
            double dBeta;
            double dMisAng;
            double dMisDir;

            double dStdErr;
            double dXAcc;
            double dYAcc;

            double dBzSum;
            double dBzAve;

            double dSseRaw;
            double dSseRes;
            double dCorrelC;
            double dS3;
            double dFStat;
            double dFCrit;

            nElements = nEndRow - nStartRow + 1;

            nElement = -1;
            nClassCount = CentreData.Count;
            var loopTo = nEndRow;
            for (nRow = nStartRow; nRow <= loopTo; nRow++)
            {
                nElement += 1;
                CentreData.Add(new clsCentreData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                CentreData[nElement + nClassCount].Flag = InputData[nRow].Flag;
                CentreData[nElement + nClassCount].Depth = InputData[nRow].Depth;
                CentreData[nElement + nClassCount].Bx = InputData[nRow].Bx;
                CentreData[nElement + nClassCount].By = InputData[nRow].By;
                CentreData[nElement + nClassCount].Bz = InputData[nRow].Bz;
            }

            bRecalc = true;
            double[,] dInvMat;
            double[,] dXYbRes;
            double[,] dMisRes;
            var dMisVec = new double[4, 4];
            var dXYbVec = new double[4, 4];
            var dMatrix = new double[4, 4];

            while (bRecalc)
            {
                bRecalc = false;

                nValid = 0;
                lFlag = 0;

                dSumX = 0d;
                dSumY = 0d;
                dSumX2 = 0d;
                dSumY2 = 0d;
                dSumXY = 0d;

                dSumZ = 0d;
                dSumXZ = 0d;
                dSumYZ = 0d;

                dSumG2 = 0d;
                dSumG2X = 0d;
                dSumG2Y = 0d;

                var dFld_m = new double[nElements + 1];
                var dFld2_m = new double[nElements + 1];
                var dTF_m = new double[nElements + 1];
                var dInc_m = new double[nElements + 1];
                var TF_m = new double[nElements + 1];
                var Inc_m = new double[nElements + 1];
                var dRDiff = new double[nElements + 1];
                var dRDiffRaw = new double[nElements + 1];

                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    CentreData[nElement + nClassCount].Fld2 = Pow(CentreData[nElement + nClassCount].Bx, 2d) + Pow(CentreData[nElement + nClassCount].By, 2d) + Pow(CentreData[nElement + nClassCount].Bz, 2d);
                    CentreData[nElement + nClassCount].Fld = Sqrt(CentreData[nElement + nClassCount].Fld2);
                    CentreData[nElement + nClassCount].Tfc = modSupport.ModTwoPi(modSupport.Angle(CentreData[nElement + nClassCount].Bx, -CentreData[nElement + nClassCount].By));
                    CentreData[nElement + nClassCount].Inc = modSupport.ModTwoPi(modSupport.Angle(CentreData[nElement + nClassCount].Bz, Sqrt(Pow(CentreData[nElement + nClassCount].Bx, 2d) + Pow(CentreData[nElement + nClassCount].By, 2d))));

                    if (modSupport.BitGet(CentreData[nElement + nClassCount].Flag, 0))
                    {
                        nValid += 1;
                        dSumX = dSumX + CentreData[nElement + nClassCount].Bx;
                        dSumY = dSumY + CentreData[nElement + nClassCount].By;
                        dSumZ = dSumZ + CentreData[nElement + nClassCount].Bz;
                        dSumX2 = dSumX2 + Pow(CentreData[nElement + nClassCount].Bx, 2d);
                        dSumY2 = dSumY2 + Pow(CentreData[nElement + nClassCount].By, 2d);
                        dSumXY = dSumXY + CentreData[nElement + nClassCount].Bx * CentreData[nElement + nClassCount].By;
                        dSumXZ = dSumXZ + CentreData[nElement + nClassCount].Bx * CentreData[nElement + nClassCount].Bz;
                        dSumYZ = dSumYZ + CentreData[nElement + nClassCount].By * CentreData[nElement + nClassCount].Bz;
                        dSumG2 = dSumG2 + CentreData[nElement + nClassCount].Fld2;
                        dSumG2X = dSumG2X + CentreData[nElement + nClassCount].Fld2 * CentreData[nElement + nClassCount].Bx;
                        dSumG2Y = dSumG2Y + CentreData[nElement + nClassCount].Fld2 * CentreData[nElement + nClassCount].By;
                    }
                }

                dMatrix[1, 1] = dSumX2;
                dMatrix[1, 2] = dSumXY;
                dMatrix[1, 3] = dSumX;
                dMatrix[2, 1] = dSumXY;
                dMatrix[2, 2] = dSumY2;
                dMatrix[2, 3] = dSumY;
                dMatrix[3, 1] = dSumX;
                dMatrix[3, 2] = dSumY;
                dMatrix[3, 3] = nValid;

                dXYbVec[1, 1] = dSumG2X;
                dXYbVec[2, 1] = dSumG2Y;
                dXYbVec[3, 1] = dSumG2;

                dInvMat = modCalculations.CalcMInverse(dMatrix);

                dXYbRes = modCalculations.CalcMMult(dInvMat, dXYbVec);

                dX = 0.5d * dXYbRes[1, 1];
                dY = 0.5d * dXYbRes[2, 1];

                nCount = 0;
                var loopTo2 = nElements - 1;
                for (nElement = 0; nElement <= loopTo2; nElement++)
                {
                    if (modSupport.BitGet(CentreData[nElement + nClassCount].Flag, 0))
                    {
                        nCount += 1;
                        dRDiff[nCount] = 2d * CentreData[nElement + nClassCount].Bx * dX + 2d * CentreData[nElement + nClassCount].By * dY + dXYbRes[3, 1] - CentreData[nElement + nClassCount].Fld2;
                    }
                }

                // UPGRADE_WARNING: Lower bound of array dRDiff was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                Array.Resize(ref dRDiff, nCount + 1);
                dStdErr = modCalculations.SumSquares(dRDiff) / (nCount - 3);
                dXAcc = Sqrt(dStdErr * dInvMat[1, 1]);
                dYAcc = Sqrt(dStdErr * dInvMat[2, 2]);

                dMisVec[1, 1] = dSumXZ;
                dMisVec[2, 1] = dSumYZ;
                dMisVec[3, 1] = dSumZ;

                dMisRes = modCalculations.CalcMMult(dInvMat, dMisVec);

                dAlpha = dMisRes[1, 1];
                dBeta = dMisRes[2, 1];
                dMisAng = Sqrt(Pow(dAlpha, 2d) + Pow(dBeta, 2d)); // * gcRad2Deg
                dMisDir = modSupport.Angle(dAlpha, dBeta); // * gcRad2Deg

                nCount = 0;
                dBzSum = 0d;
                var loopTo3 = nElements - 1;
                for (nElement = 0; nElement <= loopTo3; nElement++)
                {
                    if (modSupport.BitGet(CentreData[nElement + nClassCount].Flag, 0))
                    {
                        nCount += 1;
                        dBzSum = dBzSum + CentreData[nElement + nClassCount].Bz;
                    }
                }
                dBzAve = dBzSum / nCount;

                nCount = 0;
                nDof = 3;
                var loopTo4 = nElements - 1;
                for (nElement = 0; nElement <= loopTo4; nElement++)
                {
                    if (modSupport.BitGet(CentreData[nElement + nClassCount].Flag, 0))
                    {
                        nCount += 1;
                        dRDiffRaw[nCount] = CentreData[nElement + nClassCount].Bz - dBzAve;
                        dRDiff[nCount] = CentreData[nElement + nClassCount].Bz - dAlpha * CentreData[nElement + nClassCount].Bx - dBeta * CentreData[nElement + nClassCount].By - dMisRes[3, 1];
                    }
                }

                // UPGRADE_WARNING: Lower bound of array dRDiffRaw was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                Array.Resize(ref dRDiffRaw, nCount + 1);
                // UPGRADE_WARNING: Lower bound of array dRDiff was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                Array.Resize(ref dRDiff, nCount + 1);
                dSseRaw = modCalculations.SumSquares(dRDiffRaw);
                dSseRes = modCalculations.SumSquares(dRDiff);
                dCorrelC = Sqrt((dSseRaw - dSseRes) / dSseRaw);
                dStdErr = dSseRes / (nCount - nDof);
                dS3 = (dSseRaw - dSseRes) / (nDof - 1);
                dFStat = dS3 / dStdErr;

                // ----- couldn't program the Excel FINV function, so we just call a lookup table for values
                // dFCrit = Finv(0.05, nElements - nDof - 1, nDof)
                dFCrit = modCalculations.Finv(nCount);

                // ----- if F-Stat is greater than F-Crit then set flag to use this rotation shot in the calculations
                if (dFStat > dFCrit)
                {
                    modSupport.BitSet(ref lFlag, 0, true);
                }

                nElement = 0;
                CentreData[nElement + nClassCount].dX = dX;
                CentreData[nElement + nClassCount].dY = dY;
                CentreData[nElement + nClassCount].MisAng = dMisAng;
                CentreData[nElement + nClassCount].MisDir = dMisDir;

                nElement = 1;
                CentreData[nElement + nClassCount].dX = dCorrelC;
                CentreData[nElement + nClassCount].dY = dFStat;
                CentreData[nElement + nClassCount].MisAng = dFCrit;

                Centres.add(new clsCentres(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                nCentres = Centres.Count - 1;
                Centres[nCentres].Flag = 0;
                Centres[nCentres].Depth = InputData[nStartRow].Depth;
                Centres[nCentres].dX = dX;
                Centres[nCentres].dY = dY;
                Centres[nCentres].MisAng = dMisAng;
                Centres[nCentres].Dirn = dMisDir;
                Centres[nCentres].CorrelC = dCorrelC;
                Centres[nCentres].FStat = dFStat;
                Centres[nCentres].FCrit = dFCrit;

                var loopTo5 = nElements - 1;
                for (nElement = 0; nElement <= loopTo5; nElement++)
                {
                    CentreData[nElement + nClassCount].BxCor = CentreData[nElement + nClassCount].Bx + dAlpha * CentreData[nElement + nClassCount].Bz - dX;
                    CentreData[nElement + nClassCount].ByCor = CentreData[nElement + nClassCount].By + dBeta * CentreData[nElement + nClassCount].Bz - dY;
                    CentreData[nElement + nClassCount].BzCor = CentreData[nElement + nClassCount].Bz - dAlpha * CentreData[nElement + nClassCount].Bx - dBeta * CentreData[nElement + nClassCount].By;
                    CentreData[nElement + nClassCount].FldCor = Sqrt(Pow(CentreData[nElement + nClassCount].BxCor, 2d) + Pow(CentreData[nElement + nClassCount].ByCor, 2d) + Pow(CentreData[nElement + nClassCount].BzCor, 2d));
                    CentreData[nElement + nClassCount].TfcCor = modSupport.ModTwoPi(modSupport.Angle(CentreData[nElement + nClassCount].BxCor, -CentreData[nElement + nClassCount].ByCor));
                    CentreData[nElement + nClassCount].IncCor = modSupport.ModTwoPi(modSupport.Angle(CentreData[nElement + nClassCount].BzCor, Sqrt(Pow(CentreData[nElement + nClassCount].BxCor, 2d) + Pow(CentreData[nElement + nClassCount].ByCor, 2d))));
                }

            }

        }

        private void CalcRawSxy(ref int nElements)
        {

            int nCount;
            int nElement;
            int nRow;
            int nRows;
            int nValidElement;
            int nValidElements;
            int nValidCount;
            var nRowOffset = default(int);
            int nIndex;

            double Bxp, Bc2, Bzc;
            double Bvc, Bnc, dDip;
            double sDip, cDip;
            double sInc, cInc;
            double sAzSC, cAzSC;
            double denom;

            double dAveSxy;
            double dAveSxyMav;
            double dStdSxy;
            double dSxyEst;

            if (mbIfrData)
            {

                nCount = 0;
                dAveSxy = 0d;
                dStdSxy = 0d;
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {
                    Bzc = RawData[nElement].Bz - RawData[nElement].dBzSc;
                    Bc2 = Pow(RawData[nElement].Bx, 2d) + Pow(RawData[nElement].By, 2d) + Pow(Bzc, 2d);
                    Bxp = RawData[nElement].Bx * Cos(RawData[nElement].Highside) - RawData[nElement].By * Sin(RawData[nElement].Highside);
                    sDip = Sin(InputData[nElement].Dipe);
                    cDip = Cos(InputData[nElement].Dipe);
                    sInc = Sin(RawData[nElement].Inclination);
                    cInc = Cos(RawData[nElement].Inclination);
                    sAzSC = Sin(RawData[nElement].AzSc);
                    cAzSC = Cos(RawData[nElement].AzSc);
                    Bvc = -Bxp * sInc + Bzc * cInc;
                    Bnc = Sqrt(Bc2 - Bvc * Bvc);
                    dDip = modSupport.Angle(Bnc, Bvc) - InputData[nElement].Dipe;
                    denom = cDip * cInc - sDip * sInc * cAzSC;
                    denom = denom * (cDip * sInc * cAzSC + sDip * cInc);
                    if (Abs(denom) < 0.01d)
                    {
                        modSupport.BitSet(ref RawData[nElement].Flag, 4, true);
                        RawData[nElement].Sxy = modConstant.gcInfinity;
                    }
                    else
                    {
                        modSupport.BitSet(ref RawData[nElement].Flag, 4, false);
                        RawData[nElement].Sxy = (Pow(sInc * sAzSC, 2d) - 1d) * modConstant.gcPi * dDip / (1.8d * denom);
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nCount = nCount + 1;
                            dAveSxy = dAveSxy + RawData[nElement].Sxy;
                            dStdSxy = dStdSxy + Pow(RawData[nElement].Sxy, 2d);
                        }
                    }
                }

                if (nCount == 0)
                {
                    Raw.SxyAve = 0d;
                }
                else
                {
                    Raw.SxyAve = dAveSxy / nCount;
                }

                if (nCount < 2)
                {
                    Raw.SxyStd = 0d;
                }
                else
                {
                    Raw.SxyStd = Sqrt((dStdSxy - dAveSxy * dAveSxy / nCount) / (nCount - 1));
                }

                nValidElements = CountValidElements();
                if (nValidElements != 0)
                {

                    var ValidStations = new int[nValidElements + 1];
                    nValidCount = 0;
                    var loopTo1 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo1; nElement++)
                    {
                        if (modSupport.BitGet(RawData[nElement].Flag, 0))
                        {
                            if (!modSupport.BitGet(RawData[nElement].Flag, 4))
                            {
                                ValidStations[nValidCount] = nElement;
                                nValidCount += 1;
                            }
                        }
                    }

                    nRows = nValidCount - mnRowsForSpread;
                    if (nValidCount == 0)
                    {
                        nRowOffset = Conversion.Int(nElements / 2);
                        RawData[nRowOffset].SxyMav = 0d;
                    }
                    else if (nRows < 1)
                    {
                        nCount = 0;
                        dAveSxyMav = 0d;
                        nRowOffset = Max(1, Conversion.Int(nElements / 2));
                        var loopTo4 = nValidElements - 1;
                        for (nValidElement = 0; nValidElement <= loopTo4; nValidElement++)
                        {
                            if (ValidStations[nValidElement] != 0)
                            {
                                if (!modSupport.BitGet(RawData[ValidStations[nValidElement]].Flag, 4))
                                {
                                    nCount = nCount + 1;
                                    dAveSxyMav = dAveSxyMav + RawData[ValidStations[nValidElement]].Sxy;
                                }
                            }
                        }
                        RawData[nRowOffset].SxyMav = dAveSxyMav / nValidCount;
                    }
                    else
                    {
                        var dSxyMav = new double[mnRowsForSpread + 1];
                        var loopTo2 = nRows;
                        for (nRow = 0; nRow <= loopTo2; nRow++)
                        {
                            nCount = 0;
                            dAveSxyMav = 0d;
                            var loopTo3 = mnRowsForSpread - 1;
                            for (nIndex = 0; nIndex <= loopTo3; nIndex++)
                            {
                                if (!modSupport.BitGet(RawData[ValidStations[nRow + nIndex]].Flag, 4))
                                {
                                    dSxyMav[nIndex] = RawData[ValidStations[nRow + nIndex]].Sxy;
                                }
                                else
                                {
                                    dSxyMav[nIndex] = 0d;
                                }
                                nCount = nCount + 1;
                                dAveSxyMav = dAveSxyMav + dSxyMav[nIndex];
                            }
                            nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                            nValidElement = ValidStations[nRow + nRowOffset];
                            RawData[nValidElement].SxyMav = dAveSxyMav / nCount;
                        }
                    }

                    if (nValidCount == 0)
                    {
                        dSxyEst = 0d;
                    }
                    else if (nRows < 1)
                    {
                        dSxyEst = Raw.SxyAve;
                    }
                    else
                    {
                        dSxyEst = RawData[ValidStations[nRowOffset]].SxyMav;
                    }

                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (RawData[nElement].SxyMav == 0d)
                        {
                            RawData[nElement].SxyMav = dSxyEst;
                        }
                        else
                        {
                            dSxyEst = RawData[nElement].SxyMav;
                        }
                    }

                }
            }

            else
            {

                var loopTo6 = nElements - 1;
                for (nElement = 0; nElement <= loopTo6; nElement++)
                {
                    RawData[nElement].Sxy = 0d;
                    RawData[nElement].SxyMav = 0d;
                }

            }

        }

        private void CalcRawBGMis(ref int nElements)
        {

            int nElement;
            int nBgmMavCount;

            double dValue;

            nBgmMavCount = 0;

            Raw.BGmMavAve = 0d;
            Raw.BGmMavStd = 0d;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                if (mbIfrData)
                {

                    dValue = Sin(RawData[nElement].Inclination) * Sin(RawData[nElement].AzLcMAv);
                    if (Abs(dValue) < 0.25d)
                    {
                        modSupport.BitSet(ref RawData[nElement].Flag, 6, true);
                        RawData[nElement].BGmMav = modConstant.gcInfinity; // "n/a"
                    }
                    else
                    {
                        modSupport.BitSet(ref RawData[nElement].Flag, 6, false);
                        RawData[nElement].BGmMav = -RawData[nElement].dDipMav / dValue;
                        if (modSupport.BitGet(InputData[nElement].Flag, 0))
                        {
                            nBgmMavCount = nBgmMavCount + 1;
                            Raw.BGmMavAve = Raw.BGmMavAve + RawData[nElement].BGmMav;
                            Raw.BGmMavStd = Raw.BGmMavStd + Pow(RawData[nElement].BGmMav, 2d);
                        }
                    }
                }

                else
                {

                    modSupport.BitSet(ref RawData[nElement].Flag, 6, true);
                    RawData[nElement].BGmMav = -modConstant.gcInfinity;

                } // "no IFR"

            }

            if (nBgmMavCount < 2)
            {
                Raw.BGmMavAve = 0d;
                Raw.BGmMavStd = 0d;
            }
            else
            {
                Raw.BGmMavStd = Sqrt((Raw.BGmMavStd - Raw.BGmMavAve * Raw.BGmMavAve / nBgmMavCount) / (nBgmMavCount - 1));
                Raw.BGmMavAve = Raw.BGmMavAve / nBgmMavCount;
            }

        }

        private void CalcRawMav(ref int nElements)
        {

            int nValidCount;
            int nElement;
            var nCount = default(int);
            int nRows;
            int nValidElements;
            var nRowOffset = default(int);
            int nRow;
            int nValidElement;

            double dBx;
            double dBy;
            double dBz;
            double Ben;
            double Bev;
            double Bze;
            double Bvc;
            double Bnc;
            double dBzEst;
            double dBzScMav;

            double dAveBcMav;
            double dStdBcMav;
            double dAveDipcMav;
            double dStdDipcMav;
            double dAvedBMav;
            double dStddBMav;
            double dAvedDipMav;
            double dStddDipMav;
            double dAveBtDipMav;
            double dStdBtDipMav;

            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                Ben = InputData[nElement].Be * Cos(InputData[nElement].Dipe);
                Bev = InputData[nElement].Be * Sin(InputData[nElement].Dipe);

                Bze = Ben * Sin(RawData[nElement].Inclination) * Cos(RawData[nElement].AzSc) + Bev * Cos(RawData[nElement].Inclination);
                RawData[nElement].dBzSc = RawData[nElement].Bz - Bze;
            }

            nValidElements = CountValidElements();
            if (nValidElements != 0)
            {
                var ValidStations = new int[nValidElements];
                nValidCount = 0;
                var loopTo1 = nElements - 1;
                for (nElement = 0; nElement <= loopTo1; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                nRows = nValidElements - mnRowsForSpread + 1;
                if (nRows < 1)
                {
                    nRowOffset = Conversion.Int(nValidCount / 2);
                    nValidElement = ValidStations[nRowOffset];
                    dBzScMav = 0d;
                    var loopTo2 = nValidElements - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                        dBzScMav = dBzScMav + RawData[ValidStations[nElement]].dBzSc;
                    RawData[nValidElement].dBzMAv = dBzScMav / nValidElements;
                }
                else
                {
                    var loopTo3 = nRows - 1;
                    for (nRow = 0; nRow <= loopTo3; nRow++)
                    {
                        dBzScMav = 0d;
                        var loopTo4 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo4; nElement++)
                            dBzScMav = dBzScMav + RawData[ValidStations[nRow + nElement]].dBzSc;
                        nRowOffset = Conversion.Int(mnRowsForSpread / 2);
                        nValidElement = ValidStations[nRow + nRowOffset];
                        RawData[nValidElement].dBzMAv = dBzScMav / mnRowsForSpread;
                    }

                    dBzEst = RawData[ValidStations[nRowOffset]].dBzMAv;
                    var loopTo5 = nElements - 1;
                    for (nElement = 0; nElement <= loopTo5; nElement++)
                    {
                        if (RawData[nElement].dBzMAv == 0d)
                        {
                            RawData[nElement].dBzMAv = dBzEst;
                        }
                        else
                        {
                            dBzEst = RawData[nElement].dBzMAv;
                        }
                    }

                }
            }

            dAveBcMav = 0d;
            dStdBcMav = 0d;
            dAveDipcMav = 0d;
            dStdDipcMav = 0d;
            dAvedBMav = 0d;
            dStddBMav = 0d;
            dAvedDipMav = 0d;
            dStddDipMav = 0d;
            dAveBtDipMav = 0d;
            dStdBtDipMav = 0d;

            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {

                dBx = RawData[nElement].Bx * Cos(RawData[nElement].Highside) - RawData[nElement].By * Sin(RawData[nElement].Highside);
                dBy = RawData[nElement].Bx * Sin(RawData[nElement].Highside) + RawData[nElement].By * Cos(RawData[nElement].Highside);
                dBz = RawData[nElement].Bz - RawData[nElement].dBzMAv;

                RawData[nElement].AzLcMAv = modCalculations.AzmVal(modSupport.Angle(dBx * Cos(RawData[nElement].Inclination) + dBz * Sin(RawData[nElement].Inclination), -dBy));

                RawData[nElement].BcMav = Sqrt(Pow(dBx, 2d) + Pow(dBy, 2d) + Pow(dBz, 2d));
                Bvc = -dBx * Sin(RawData[nElement].Inclination) + dBz * Cos(RawData[nElement].Inclination);
                Bnc = Sqrt(Pow(RawData[nElement].BcMav, 2d) - Pow(Bvc, 2d));
                RawData[nElement].DipcMav = modSupport.Angle(Bnc, Bvc);
                RawData[nElement].dBMav = RawData[nElement].BcMav - InputData[nElement].Be;
                RawData[nElement].dDipMav = RawData[nElement].DipcMav - InputData[nElement].Dipe;
                RawData[nElement].BtDipMav = Sqrt(Pow(RawData[nElement].dBMav, 2d) + Pow(RawData[nElement].dDipMav * RawData[nElement].BcMav, 2d));

                if (modSupport.BitGet(InputData[nElement].Flag, 0))
                {

                    nCount = nCount + 1;

                    dAveBcMav = dAveBcMav + RawData[nElement].BcMav;
                    dStdBcMav = dStdBcMav + Pow(RawData[nElement].BcMav, 2d);

                    dAveDipcMav = dAveDipcMav + RawData[nElement].DipcMav;
                    dStdDipcMav = dStdDipcMav + Pow(RawData[nElement].DipcMav, 2d);

                    dAvedBMav = dAvedBMav + RawData[nElement].dBMav;
                    dStddBMav = dStddBMav + Pow(RawData[nElement].dBMav, 2d);

                    dAvedDipMav = dAvedDipMav + RawData[nElement].dDipMav;
                    dStddDipMav = dStddDipMav + Pow(RawData[nElement].dDipMav, 2d);

                    dAveBtDipMav = dAveBtDipMav + RawData[nElement].BtDipMav;
                    dStdBtDipMav = dStdBtDipMav + Pow(RawData[nElement].BtDipMav, 2d);

                }

            }

            if (nCount > 0)
            {
                Raw.BcMavAve = dAveBcMav / nCount;
                Raw.DipcMavAve = dAveDipcMav / nCount;
                Raw.dBMavAve = dAvedBMav / nCount;
                Raw.dDipMavAve = dAvedDipMav / nCount;
                Raw.BtDipMavAve = dAveBtDipMav / nCount;
            }

            if (nCount > 1)
            {
                Raw.BcMavStd = Sqrt((dStdBcMav - dAveBcMav * dAveBcMav / nCount) / (nCount - 1));
                Raw.DipcMavStd = Sqrt((dStdDipcMav - dAveDipcMav * dAveDipcMav / nCount) / (nCount - 1));
                Raw.dBMavStd = Sqrt((dStddBMav - dAvedBMav * dAvedBMav / nCount) / (nCount - 1));
                Raw.dDipMavStd = Sqrt((dStddDipMav - dAvedDipMav * dAvedDipMav / nCount) / (nCount - 1));
                Raw.BtDipMavStd = Sqrt((dStdBtDipMav - dAveBtDipMav * dAveBtDipMav / nCount) / (nCount - 1));
            }

        }

        private double CalcValidAverage(ref double[] dValues)
        {
            double CalcValidAverageRet = default;

            int nElement;
            int nElements;
            int nValues;

            var dValue = default(double);

            // ----- calculate the average value
            nValues = 0;
            nElements = Information.UBound(dValues);
            var loopTo = nElements;
            for (nElement = 1; nElement <= loopTo; nElement++)
            {
                if (modSupport.BitGet(InputData[nElement].Flag, 0)) // And Abs(dValues(nElement)) <> gcInfinity Then
                {
                    nValues = nValues + 1;
                    dValue = dValue + dValues[nElement];
                }
            }

            if (nValues == 0)
            {
                CalcValidAverageRet = 0d;
            }
            else
            {
                CalcValidAverageRet = dValue / nValues;
            }

            return CalcValidAverageRet;

        }

        private double CalcAverage(ref double[] dValues)
        {
            double CalcAverageRet = default;

            int nElement;
            int nElements;
            int nValues;

            var dValue = default(double);

            // ----- calculate the average value
            nValues = 0;
            nElements = Information.UBound(dValues);
            var loopTo = nElements;
            for (nElement = 1; nElement <= loopTo; nElement++)
            {
                // If BitGet(InputData(nElement).Flag, 0) Then    'And Abs(dValues(nElement)) <> gcInfinity Then
                nValues = nValues + 1;
                dValue = dValue + dValues[nElement];
                // End If
            }

            if (nValues == 0)
            {
                CalcAverageRet = 0d;
            }
            else
            {
                CalcAverageRet = dValue / nValues;
            }

            return CalcAverageRet;

        }

        private void CalcRawHsSpread(ref int nElements)
        {

            bool bLoop;

            int nElement;
            int nStations;
            int nRowNum;
            int nValidRows;
            int nValidCount;
            int nMinSpreadCount;
            int nRowsForSpread;
            int nRowOffset;
            int nValidElements;
            int nRowGD;

            double dMaxSpread;
            double dMinSpread;
            double dStdDev;

            string sMsg;

            // ----- count all stations marked as valid
            nValidElements = CountValidElements();

            if (nValidElements < mcRowsForCalcs)
            {
                sMsg = "Insufficient data to perform Raw calculations." + Environment.NewLine + "A minimum of " + mcRowsForCalcs + " survey stations are necessary";
                modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
            }
            else
            {

                // UPGRADE_WARNING: Lower bound of array ValidStations was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                var ValidStations = new int[nValidElements];
                nValidCount = 0;
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                {
                    if (modSupport.BitGet(RawData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                bLoop = true;
                while (bLoop)
                {

                    // ----- if number of valid stations is less than 5, we don't have enough to perform the
                    // calculations  but use all the valid stations anyway
                    if (nValidCount < 5)
                    {
                        nRowsForSpread = nValidCount;
                        bLoop = false;
                        sMsg = "Insufficient data to perform Highside calculations." + Environment.NewLine + "A minimum of 5 survey stations are necessary.";
                        modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
                    }
                    else
                    {
                        nRowsForSpread = mnRowsForSpread;
                    }

                    // ----- check for acceptable spread
                    nValidRows = nValidCount - nRowsForSpread + 1;
                    if (nRowsForSpread > 1)
                    {
                        dMaxSpread = 360d / (nRowsForSpread - 1) * Sqrt((nRowsForSpread + 1) * nRowsForSpread / 12d);
                    }
                    else
                    {
                        dMaxSpread = 1d;
                    }
                    dMinSpread = 0.5d * modConstant.gcDeg2Rad;
                    nMinSpreadCount = 0;

                    // UPGRADE_WARNING: Lower bound of array dRHsd was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                    var dRHsd = new double[nRowsForSpread];
                    // UPGRADE_WARNING: Lower bound of array dRHsd180 was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                    var dRHsd180 = new double[nRowsForSpread];

                    // ----- for each valid row
                    var loopTo1 = nValidRows - 1;
                    for (nRowNum = 0; nRowNum <= loopTo1; nRowNum++)
                    {

                        // -----
                        var loopTo2 = nRowsForSpread - 1;
                        for (nStations = 0; nStations <= loopTo2; nStations++)
                        {
                            dRHsd[nStations] = RawData[ValidStations[nRowNum + nStations]].Highside;
                            if (dRHsd[nStations] > modConstant.gcPi)
                            {
                                dRHsd180[nStations] = dRHsd[nStations] - modConstant.gcTwoPi;
                            }
                            else
                            {
                                dRHsd180[nStations] = dRHsd[nStations];
                            }
                        }

                        nRowOffset = Conversion.Int(nRowsForSpread / 2);
                        nRowGD = ValidStations[nRowNum + nRowOffset];
                        dStdDev = modCalculations.MinDouble(CalcStdDev(ref dRHsd), CalcStdDev(ref dRHsd180));
                        RawData[nRowGD].HsSpread = dStdDev / dMaxSpread;
                        if (RawData[nRowGD].HsSpread < dMinSpread)
                        {
                            nMinSpreadCount = nMinSpreadCount + 1;
                            modSupport.BitSet(ref RawData[nRowGD].Flag, 1, true);
                        }
                        else
                        {
                            modSupport.BitSet(ref RawData[nRowGD].Flag, 1, false);
                        }

                    }

                    Array.Clear(dRHsd, 0, dRHsd.Length);
                    Array.Clear(dRHsd180, 0, dRHsd180.Length);

                    // ----- if there was insufficiant spread...
                    if (modGlobal.gbSilentMode)
                    {
                        bLoop = false;
                    }
                    else if (nMinSpreadCount == 0 | mnRowsForSpread >= 20)
                    {
                        bLoop = false;
                    }
                    else if (nValidCount < 5)
                    {
                        sMsg = "Insufficient spread in highside.";
                        modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
                        bLoop = false;
                    }
                    else
                    {
                        sMsg = "Insufficient spread in highside occurred " + nMinSpreadCount + " times" + Environment.NewLine;
                        //TODO: Suhail - Depends on VB
                        //sMsg = sMsg + "Do you wish to increase number of stations for bias calcs from " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(mnRowsForSpread) + " to " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(mnRowsForSpread + 1) + "?";
                        sMsg = sMsg + "Do you wish to increase number of stations for bias calcs from " + (mnRowsForSpread) + " to " + (mnRowsForSpread + 1) + "?";
                        // nResult = cazMsgBox(sMsg, vbYesNo + vbDefaultButton2, "Insufficient Highside Spread")

                        switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel, "", ""))
                        {

                            // ----- increment the number of stations for the spread, reset all the values to zero and restart the loop
                            case MsgBoxResult.Yes:
                                {
                                    if (mnRowsForSpread < nValidCount)
                                    {
                                        mnRowsForSpread = mnRowsForSpread + 1;
                                        var loopTo3 = nElements - 1;
                                        for (nElement = 0; nElement <= loopTo3; nElement++)
                                            RawData[nElement].HsSpread = 0d;
                                        bLoop = true;
                                    }
                                    else
                                    {
                                        bLoop = false;
                                    }

                                    break;
                                }

                            default:
                                {
                                    bLoop = false;
                                    break;
                                }

                        }

                    }

                }

            }

            mnMinSpreadCount = MinSpreadCount;

        }

        private double CalcValidStdDev(ref double[] dValues)
        {
            double CalcValidStdDevRet = default;

            int nElement;
            int nElements;
            int nValues;

            var dValue1 = default(double);
            var dValue2 = default(double);

            // ----- calculate the average value
            nValues = 0;
            nElements = Information.UBound(dValues);
            var loopTo = nElements;
            for (nElement = 1; nElement <= loopTo; nElement++)
            {
                if (modSupport.BitGet(InputData[nElement].Flag, 0)) // And Abs(dValues(nElement)) <> gcInfinity Then
                {
                    nValues = nValues + 1;
                    dValue1 = dValue1 + dValues[nElement];
                    dValue2 = dValue2 + Pow(dValues[nElement], 2d);
                }
            }

            if (nValues <= 1)
            {
                CalcValidStdDevRet = 0d;
            }
            else
            {
                CalcValidStdDevRet = Sqrt((dValue2 - dValue1 * dValue1 / nValues) / (nValues - 1));
            }

            return CalcValidStdDevRet;

        }

        private double CalcStdDev(ref double[] dValues)
        {
            double CalcStdDevRet = default;

            int nElement;
            int nValues;

            var dValue1 = default(double);
            var dValue2 = default(double);

            // ----- calculate the average value
            nValues = 0;
            var loopTo = Information.UBound(dValues);
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                // If BitGet(InputData(nElement).Flag, 0) Then    'And Abs(dValues(nElement)) <> gcInfinity Then
                nValues = nValues + 1;
                dValue1 = dValue1 + dValues[nElement];
                dValue2 = dValue2 + Pow(dValues[nElement], 2d);
                // End If
            }

            if (nValues < 1)
            {
                CalcStdDevRet = 0d;
            }
            else
            {
                // dValue = (dValue2 - dValue1 ^ 2 / nValues) / (nValues - 1)
                CalcStdDevRet = Sqrt((dValue2 - Pow(dValue1, 2d) / nValues) / (nValues - 1));
            }

            return CalcStdDevRet;

        }

        private int CountValidElements()
        {

            int nElement;
            int nElements;
            int nValidElements;

            nValidElements = 0;
            nElements = RawData.Count;

            // ----- count each element whos Flag(0) is true
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {
                if (modSupport.BitGet(InputData[nElement].Flag, 0))
                {
                    nValidElements = nValidElements + 1;
                }
            }

            return nValidElements;

        }


        public clsCazandra() : base()
        {

            InputData = new collInputData();
            RawData = new collRawData();
            TfcData = new collTfcData();
            TxyData = new collTxyData();
            SfeData = new collSfeData();
            DiyData = new collDiyData();
            CentreData = new collCentreData();
            Centres = new collCentres();

            Raw = new clsRaw();
            Tfc = new clsTfc();
            Txy = new clsTxy();
            Sfe = new clsSfe();
            Diy = new clsDiy();

        }

        ~clsCazandra()
        {

            InputData = null;
            RawData = null;
            TfcData = null;
            TxyData = null;
            SfeData = null;
            DiyData = null;
            CentreData = null;
            Centres = null;

            Raw = null;
            Tfc = null;
            Txy = null;
            Sfe = null;
            Diy = null;

        }

    }
}