using System;
using System.Diagnostics;
using static System.Math;
using Microsoft.VisualBasic;

namespace Icarus
{

    public class clsIcarus
    {
        //TODO: Suhail - Modified Constants.vbCrLf => Environment.NewLine in this class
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
            Gz = 5
        }

        private enum cRaw
        {
            Flag = 100,
            Depth = 101,
            Gx = 102,
            Gy = 103,
            Gz = 104,
            Gte = 105,
            Inc = 106,
            Hsd = 107,
            HsdSpread = 108,
            Gtm = 109,
            GxyInc = 110,
            GzInc = 111
        }

        private enum cTfc
        {
            Flag = 200,
            Depth = 201,
            dGx = 202,
            dGy = 203,
            dGz = 204,
            dGxAcc = 205,
            dGyAcc = 206,
            dGzAcc = 207,
            Gx = 208,
            Gy = 209,
            Gz = 210,
            Inc = 211,
            Hsd = 212,
            Gt = 213
        }

        private enum cTxy
        {
            Flag = 300,
            Depth = 301,
            dGx = 302,
            dGy = 303,
            K = 304,
            dGxAcc = 305,
            dGyAcc = 306,
            KAcc = 307,
            Gx = 308,
            Gy = 309,
            Gz = 310,
            Inc = 311,
            Hsd = 312,
            Gt = 313
        }

        private enum cSfe
        {
            Flag = 400,
            Depth = 401,
            dGx = 402,
            dGy = 403,
            dGz = 404,
            sGx = 405,
            sGy = 405,
            dGxAcc = 406,
            dGyAcc = 407,
            dGzAcc = 408,
            sGxAcc = 409,
            sGyAcc = 410,
            Gx = 411,
            Gy = 412,
            Gz = 413,
            Inc = 414,
            Hsd = 415,
            Gt = 416
        }

        private enum cDiy
        {
            Flag = 500,
            Depth = 501,
            dGx = 502,
            dGy = 503,
            dGz = 504,
            Gx = 505,
            Gy = 506,
            Gz = 507,
            Inc = 508,
            Hsd = 509,
            Gt = 510
        }

        private enum cCorr
        {
            Flag = 600,
            Depth = 601,
            Gx = 602,
            Gy = 603,
            Gz = 604
        }

        private enum eIcaFlags
        {
            dGxError = 2,
            dGyError = 3,
            dGzError = 4,
            sGxError = 5,
            sGyError = 6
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

        private bool mbIfrData;
        private bool mbBtUnits;
        private bool mbDoBGMisCalcs;
        private bool mbIgnoreMessages;

        private int mnValidTfcdGx;
        private int mnValidTfcdGy;
        private int mnValidTfcdGz;
        private int mnValidTxydGx;
        private int mnValidTxydGy;

        private int mnValidSfedGx;
        private int mnValidSfedGy;
        private int mnValidSfedGz;
        private int mnValidSfesGx;
        private int mnValidSfesGy;

        public bool SilentMode
        {
            set
            {
                modGlobal.gbSilentMode = value;
            }
        }

        public bool DebugMode
        {
            set
            {
                modGlobal.gbDebugMode = value;
            }
        }

        private bool mbCancelled;
        public bool Cancelled
        {
            get
            {
                return mbCancelled;
            }
        }

        private int mnMinGzStations;
        public int MinGzStations
        {
            set
            {
                mnMinGzStations = value;
            }
        }

        private double mdDiydGx;
        public double DiydGx
        {
            get
            {
                return mdDiydGx;
            }
            set
            {
                mdDiydGx = value;
            }
        }

        private double mdDiydGy;
        public double DiydGy
        {
            get
            {
                return mdDiydGy;
            }
            set
            {
                mdDiydGy = value;
            }
        }

        private double mdDiydGz;
        public double DiydGz
        {
            get
            {
                double DiydGzRet = default;
                DiydGzRet = mdDiydGz;
                return DiydGzRet;
            }
            set
            {
                mdDiydGz = value;
            }
        }

        private double mdDiysGx;
        public double DiysGx
        {
            get
            {
                return mdDiysGx;
            }
            set
            {
                mdDiysGx = value;
            }
        }

        private double mdDiysGy;
        public double DiysGy
        {
            get
            {
                return mdDiysGy;
            }
            set
            {
                mdDiysGy = value;
            }
        }

        private double mdDiyGzMisAng;
        public double DiyGzMisAng
        {
            get
            {
                return mdDiyGzMisAng;
            }
            set
            {
                mdDiyGzMisAng = value;
            }
        }

        private double mdDiyGzMisDir;
        public double DiyGzMisDir
        {
            get
            {
                return mdDiyGzMisDir;
            }
            set
            {
                mdDiyGzMisDir = value;
            }
        }

        private double mdGravity;
        public double Gravity
        {
            get
            {
                return mdGravity;
            }
            set
            {
                mdGravity = value;
            }
        }

        private bool mbError;
        public bool Errors
        {
            get
            {
                return mbError | modGlobal.gbError;
            }
            set
            {
                mbError = value;
                modGlobal.gbError = value;
            }
        }

        private int mnRowsForSpread;
        public int RowsForSpread
        {
            get
            {
                return mnRowsForSpread;
            }
            set
            {
                mnRowsForSpread = value;
            }
        }

        private bool mbDoGzMisCalcs;
        public bool DoGzMisCalcs
        {
            get
            {
                return mbDoGzMisCalcs;
            }
            set
            {
                mbDoGzMisCalcs = value;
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

            var lFlag = default(int);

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
                nElement = nElement + 1;
                CentreData.Add(new clsCentreData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                CentreData[nElement + nClassCount].Flag = InputData[nRow].Flag;
                CentreData[nElement + nClassCount].Depth = InputData[nRow].Depth;
                CentreData[nElement + nClassCount].Gx = InputData[nRow].Gx;
                CentreData[nElement + nClassCount].Gy = InputData[nRow].Gy;
                CentreData[nElement + nClassCount].Gz = InputData[nRow].Gz;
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
                    CentreData[nElement + nClassCount].Fld2 = Pow(CentreData[nElement + nClassCount].Gx, 2d) + Pow(CentreData[nElement + nClassCount].Gy, 2d) + Pow(CentreData[nElement + nClassCount].Gz, 2d);
                    CentreData[nElement + nClassCount].Fld = Sqrt(CentreData[nElement + nClassCount].Fld2);
                    CentreData[nElement + nClassCount].Tfc = modSupport.Mod2Pi(modSupport.Angle(-CentreData[nElement + nClassCount].Gx, CentreData[nElement + nClassCount].Gy));
                    CentreData[nElement + nClassCount].Inc = modSupport.Mod2Pi(modSupport.Angle(CentreData[nElement + nClassCount].Gz, Sqrt(Pow(CentreData[nElement + nClassCount].Gx, 2d) + Pow(CentreData[nElement + nClassCount].Gy, 2d))));

                    if (modSupport.BitGet(CentreData[nElement + nClassCount].Flag, 0))
                    {
                        nValid = nValid + 1;
                        dSumX = dSumX + CentreData[nElement + nClassCount].Gx;
                        dSumY = dSumY + CentreData[nElement + nClassCount].Gy;
                        dSumZ = dSumZ + CentreData[nElement + nClassCount].Gz;
                        dSumX2 = dSumX2 + Pow(CentreData[nElement + nClassCount].Gx, 2d);
                        dSumY2 = dSumY2 + Pow(CentreData[nElement + nClassCount].Gy, 2d);
                        dSumXY = dSumXY + CentreData[nElement + nClassCount].Gx * CentreData[nElement + nClassCount].Gy;
                        dSumXZ = dSumXZ + CentreData[nElement + nClassCount].Gx * CentreData[nElement + nClassCount].Gz;
                        dSumYZ = dSumYZ + CentreData[nElement + nClassCount].Gy * CentreData[nElement + nClassCount].Gz;
                        dSumG2 = dSumG2 + CentreData[nElement + nClassCount].Fld2;
                        dSumG2X = dSumG2X + CentreData[nElement + nClassCount].Fld2 * CentreData[nElement + nClassCount].Gx;
                        dSumG2Y = dSumG2Y + CentreData[nElement + nClassCount].Fld2 * CentreData[nElement + nClassCount].Gy;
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

                dInvMat = modCalculations.CalcMInverse(ref dMatrix);

                dXYbRes = modCalculations.CalcMMult(ref dInvMat, ref dXYbVec);

                dX = 0.5d * dXYbRes[1, 1];
                dY = 0.5d * dXYbRes[2, 1];

                nCount = 0;
                var loopTo2 = nElements - 1;
                for (nElement = 0; nElement <= loopTo2; nElement++)
                {
                    if (modSupport.BitGet(CentreData[nElement + nClassCount].Flag, 0))
                    {
                        nCount = nCount + 1;
                        dRDiff[nCount] = 2d * CentreData[nElement + nClassCount].Gx * dX + 2d * CentreData[nElement + nClassCount].Gy * dY + dXYbRes[3, 1] - CentreData[nElement + nClassCount].Fld2;
                    }
                }

                // UPGRADE_WARNING: Lower bound of array dRDiff was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                Array.Resize(ref dRDiff, nCount + 1);
                dStdErr = modCalculations.SumSquares(ref dRDiff) / (nCount - 3);
                dXAcc = Sqrt(dStdErr * dInvMat[1, 1]);
                dYAcc = Sqrt(dStdErr * dInvMat[2, 2]);

                dMisVec[1, 1] = dSumXZ;
                dMisVec[2, 1] = dSumYZ;
                dMisVec[3, 1] = dSumZ;

                dMisRes = modCalculations.CalcMMult(ref dInvMat, ref dMisVec);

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
                        nCount = nCount + 1;
                        dBzSum = dBzSum + CentreData[nElement + nClassCount].Gz;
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
                        nCount = nCount + 1;
                        dRDiffRaw[nCount] = CentreData[nElement + nClassCount].Gz - dBzAve;
                        dRDiff[nCount] = CentreData[nElement + nClassCount].Gz - dAlpha * CentreData[nElement + nClassCount].Gx - dBeta * CentreData[nElement + nClassCount].Gy - dMisRes[3, 1];
                    }
                }

                // UPGRADE_WARNING: Lower bound of array dRDiffRaw was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                Array.Resize(ref dRDiffRaw, nCount + 1);
                // UPGRADE_WARNING: Lower bound of array dRDiff was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
                Array.Resize(ref dRDiff, nCount + 1);
                dSseRaw = modCalculations.SumSquares(ref dRDiffRaw);
                dSseRes = modCalculations.SumSquares(ref dRDiff);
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
                Centres[nCentres].MisDir = dMisDir;
                Centres[nCentres].CorrelC = dCorrelC;
                Centres[nCentres].FStat = dFStat;
                Centres[nCentres].FCrit = dFCrit;

                var loopTo5 = nElements - 1;
                for (nElement = 0; nElement <= loopTo5; nElement++)
                {
                    CentreData[nElement + nClassCount].GxCor = CentreData[nElement + nClassCount].Gx + dAlpha * CentreData[nElement + nClassCount].Gz - dX;
                    CentreData[nElement + nClassCount].GyCor = CentreData[nElement + nClassCount].Gy + dBeta * CentreData[nElement + nClassCount].Gz - dY;
                    CentreData[nElement + nClassCount].GzCor = CentreData[nElement + nClassCount].Gz - dAlpha * CentreData[nElement + nClassCount].Gx - dBeta * CentreData[nElement + nClassCount].Gy;
                    CentreData[nElement + nClassCount].FldCor = Sqrt(Pow(CentreData[nElement + nClassCount].GxCor, 2d) + Pow(CentreData[nElement + nClassCount].GyCor, 2d) + Pow(CentreData[nElement + nClassCount].GzCor, 2d));
                    CentreData[nElement + nClassCount].TfcCor = modSupport.Mod2Pi(modSupport.Angle(-CentreData[nElement + nClassCount].GxCor, CentreData[nElement + nClassCount].GyCor));
                    CentreData[nElement + nClassCount].IncCor = modSupport.Mod2Pi(modSupport.Angle(CentreData[nElement + nClassCount].GzCor, Sqrt(Pow(CentreData[nElement + nClassCount].GxCor, 2d) + Pow(CentreData[nElement + nClassCount].GyCor, 2d))));
                }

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

            // ----- calculate any rotational shots
            nCount = 1;
            nStartRow = 0;
            dStartDepth = InputData[nStartRow].Depth;
            var loopTo = nElements - 1;
            for (nElement = 1; nElement <= loopTo; nElement++)
            {

                if (Abs(InputData[nElement].Depth - dStartDepth) < mcDepthForCentreCalcs)
                {
                    nCount = nCount + 1;
                    nEndRow = nElement;
                }
                else
                {
                    if (nCount > mnMinGzStations)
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
            if (nCount > mnMinGzStations)
            {
                CalcCentres(ref nStartRow, ref nEndRow);
            }

        }

        private void CalcSfe(ref int nElements)
        {

            var bSuccess = default(bool);

            int nElement;
            int nRow;
            int nRows;
            int nRowOffset;
            int nValidElement;
            int nValidElements;
            int nValidCount;
            int nRowsForSpread;
            var nMinNst = default(int);

            double dGx;
            double dGy;
            double dGz;
            double sGx;
            double sGy;

            double dStudentT;
            // Dim dStdErr As Double

            // Dim aGx() As Double
            // Dim aGy() As Double
            // Dim aGz() As Double
            // Dim aGr() As Double

            double[] AccVals = null;

            // Dim dError() As Double
            // 'Dim dGError() As Double
            // Dim dInvMatrix() As Double
            // Dim dMatrixMMult() As Double

            var dMatrix = new double[4, 4];
            var dVector = new double[4, 4];

            string sMsg;

            nValidElements = CountValidElements();

            if (nValidElements < mcRowsForCalcs)
            {
                sMsg = "Insufficient data to perform SFE calculations." + Environment.NewLine + "A minimum of " + mcRowsForCalcs + " survey stations are necessary.";
                modSupport.cazMsgBox(sMsg, modConstant.gcMsgInfoOk, "", "");
            }
            else
            {

                // ReDim dGError(1 To nElements) As Double
                // For nElement = 1 To nElements
                // dGError(nElement) = RawData(nElement).Gx ^ 2 + RawData(nElement).Gy ^ 2 + RawData(nElement).Gz ^ 2 - RawData(nElement).Gte ^ 2
                // Next nElement

                nRowsForSpread = Max(mnRowsForSpread, nMinNst);
                // UPGRADE_WARNING: Lower bound of array ValidStations was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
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

                // ReDim aGErr(1 To mnRowsForSpread) As Double
                // ReDim aGx(1 To mnRowsForSpread) As Double
                // ReDim aGy(1 To mnRowsForSpread) As Double
                // ReDim aGz(1 To mnRowsForSpread) As Double
                // ReDim dError(1 To mnRowsForSpread) As Double

                var aGErr = new double[mnRowsForSpread];
                var dRgData = new double[nRowsForSpread, 4];
                var dRGte = new double[mnRowsForSpread];

                dGx = 0d;
                dGy = 0d;
                dGz = 0d;
                sGx = 0d;
                sGy = 0d;

                mnValidSfedGx = 0;
                mnValidSfedGy = 0;
                mnValidSfedGz = 0;
                mnValidSfesGx = 0;
                mnValidSfesGy = 0;

                Sfe.dGxAvex = 0d;
                Sfe.dGyAvex = 0d;
                Sfe.dGzAvex = 0d;
                Sfe.sGxAvex = 0d;
                Sfe.sGyAvex = 0d;
                dStudentT = modMathFuncs.TInv_dist(0.05d, mnRowsForSpread - 5);

                nRows = nValidElements - mnRowsForSpread + 1;
                nRowOffset = Conversion.Int(mnRowsForSpread / 2);

                var loopTo1 = nRows - 1;
                for (nRow = 0; nRow <= loopTo1; nRow++)
                {

                    var loopTo2 = nRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                    {
                        dRGte[nElement] = RawData[ValidStations[nRow + nElement]].Gte;
                        dRgData[nElement, 1] = RawData[ValidStations[nRow + nElement]].Gx;
                        dRgData[nElement, 2] = RawData[ValidStations[nRow + nElement]].Gy;
                        dRgData[nElement, 3] = RawData[ValidStations[nRow + nElement]].Gz;
                    }

                    nValidElement = ValidStations[nRow + nRowOffset];
                    CalcAccelErrors(ref dRgData, ref dRGte, ref nRowsForSpread, ref bSuccess, ref aGErr, ref AccVals);

                    // --- should ignore current when dGx dGy dGz is zero Lijun
                    const double factor = 0.000001d;
                    if (bSuccess & Abs(aGErr[1]) < factor & Abs(aGErr[2]) < factor & Abs(aGErr[3]) < factor)
                    {
                        bSuccess = false;
                    }

                    if (bSuccess)
                    {
                        SfeData[nValidElement].dGx = aGErr[1];
                        SfeData[nValidElement].dGy = aGErr[2];
                        SfeData[nValidElement].dGz = aGErr[3];
                        SfeData[nValidElement].sGx = aGErr[4];
                        SfeData[nValidElement].sGy = aGErr[5];

                        SfeData[nValidElement].dGxAcc = AccVals[1];
                        SfeData[nValidElement].dGyAcc = AccVals[2];
                        SfeData[nValidElement].dGzAcc = AccVals[3];
                        SfeData[nValidElement].sGxAcc = AccVals[4];
                        SfeData[nValidElement].sGyAcc = AccVals[5];

                        if (SfeData[nValidElement].dGxAcc * dStudentT > Abs(SfeData[nValidElement].dGx))
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 1, true);
                        }
                        else
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 1, false);
                            dGx = (dGx + Pow(Sfe.dGxAvex - SfeData[nValidElement].dGx, 2d) / (mnValidSfedGx + 1)) * mnValidSfedGx / (mnValidSfedGx + 1);
                            Sfe.dGxAvex = (mnValidSfedGx * Sfe.dGxAvex + SfeData[nValidElement].dGx) / (mnValidSfedGx + 1);
                            mnValidSfedGx = mnValidSfedGx + 1;
                        }

                        if (SfeData[nValidElement].dGyAcc * dStudentT > Abs(SfeData[nValidElement].dGy))
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 2, true);
                        }
                        else
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 2, false);
                            dGy = (dGy + Pow(Sfe.dGyAvex - SfeData[nValidElement].dGy, 2d) / (mnValidSfedGy + 1)) * mnValidSfedGy / (mnValidSfedGy + 1);
                            Sfe.dGyAvex = (mnValidSfedGy * Sfe.dGyAvex + SfeData[nValidElement].dGy) / (mnValidSfedGy + 1);
                            mnValidSfedGy = mnValidSfedGy + 1;
                        }

                        if (SfeData[nValidElement].dGzAcc * dStudentT > Abs(SfeData[nValidElement].dGz))
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 3, true);
                        }
                        else
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 3, false);
                            dGz = (dGz + Pow(Sfe.dGzAvex - SfeData[nValidElement].dGz, 2d) / (mnValidSfedGz + 1)) * mnValidSfedGz / (mnValidSfedGz + 1);
                            Sfe.dGzAvex = (mnValidSfedGz * Sfe.dGzAvex + SfeData[nValidElement].dGz) / (mnValidSfedGz + 1);
                            mnValidSfedGz = mnValidSfedGz + 1;
                        }

                        if (SfeData[nValidElement].sGxAcc * dStudentT > Abs(SfeData[nValidElement].sGx))
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 4, true);
                        }
                        else
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 4, false);
                            sGx = (sGx + Pow(Sfe.sGxAvex - SfeData[nValidElement].sGx, 2d) / (mnValidSfesGx + 1)) * mnValidSfesGx / (mnValidSfesGx + 1);
                            Sfe.sGxAvex = (mnValidSfesGx * Sfe.sGxAvex + SfeData[nValidElement].sGx) / (mnValidSfesGx + 1);
                            mnValidSfesGx = mnValidSfesGx + 1;
                        }

                        if (SfeData[nValidElement].sGyAcc * dStudentT > Abs(SfeData[nValidElement].sGy))
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 5, true);
                        }
                        else
                        {
                            modSupport.BitSet(ref SfeData[nValidElement].Flag, 5, false);
                            sGy = (sGy + Pow(Sfe.sGyAvex - SfeData[nValidElement].sGy, 2d) / (mnValidSfesGy + 1)) * mnValidSfesGy / (mnValidSfesGy + 1);
                            Sfe.sGyAvex = (mnValidSfesGy * Sfe.sGyAvex + SfeData[nValidElement].sGy) / (mnValidSfesGy + 1);
                            mnValidSfesGy = mnValidSfesGy + 1;
                        }

                    }

                }

                if (mnValidSfedGx > 1)
                {
                    Sfe.dGxStdx = Sqrt(dGx * mnValidSfedGx / (mnValidSfedGx - 1));
                }
                else
                {
                    Sfe.dGxStdx = 0d;
                }

                if (mnValidSfedGy > 1)
                {
                    Sfe.dGyStdx = Sqrt(dGy * mnValidSfedGy / (mnValidSfedGy - 1));
                }
                else
                {
                    Sfe.dGyStdx = 0d;
                }

                if (mnValidSfedGz > 1)
                {
                    Sfe.dGzStdx = Sqrt(dGz * mnValidSfedGz / (mnValidSfedGz - 1));
                }
                else
                {
                    Sfe.dGzStdx = 0d;
                }

                if (mnValidSfesGx > 1)
                {
                    Sfe.sGxStdx = Sqrt(sGx * mnValidSfesGx / (mnValidSfesGx - 1));
                }
                else
                {
                    Sfe.sGxStdx = 0d;
                }

                if (mnValidSfesGy > 1)
                {
                    Sfe.sGyStdx = Sqrt(sGy * mnValidSfesGy / (mnValidSfesGy - 1));
                }
                else
                {
                    Sfe.sGyStdx = 0d;
                }

            }

        }

        public bool CalculateDiyValues()
        {

            int nElement;
            int nElements;
            int nRows;

            double dAlpha;
            double dBeta;

            double dGt1;
            double dGt2;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                DiyData.add(new clsDiyData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                DiyData[nElement].Flag = RawData[nElement].Flag;
                DiyData[nElement].Depth = RawData[nElement].Depth;

            }

            // '------------------------------------------------------------------
            // For nElement = 1 To nElements
            // 
            // DiyData(nElement).Gx = (RawData(nElement).Gx - mdDiydGx / 1000) / (1 + mdDiysGx / 100)
            // DiyData(nElement).Gy = (RawData(nElement).Gy - mdDiydGy / 1000) / (1 + mdDiysGy / 100)
            // DiyData(nElement).Gz = RawData(nElement).Gz - mdDiydGz / 1000
            // 
            // Next nElement
            // '------------------------------------------------------------------

            // ------ this is where we adjust for DIY Gz misalignment corrections
            dAlpha = 0d;
            dBeta = 0d;
            if (mbDoGzMisCalcs)
            {
                dAlpha = mdDiyGzMisAng * Cos(mdDiyGzMisDir); // 4.36332312998582E-03
                dBeta = mdDiyGzMisAng * Sin(mdDiyGzMisDir); // 7.55749735097591E-03
            }

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {
                DiyData[nElement].Gx = (InputData[nElement].Gx - mdDiydGx / 1000d + dAlpha * InputData[nElement].Gz) / (1d + mdDiysGx / 100d);
                DiyData[nElement].Gy = (InputData[nElement].Gy - mdDiydGy / 1000d + dBeta * InputData[nElement].Gz) / (1d + mdDiysGy / 100d);
                DiyData[nElement].Gz = InputData[nElement].Gz - mdDiydGz / 1000d - dAlpha * InputData[nElement].Gx - dBeta * InputData[nElement].Gy;
                // Debug.Print DiyData(nElement).Gx, DiyData(nElement).Gy, DiyData(nElement).Gz
            }

            // 8.86493604959699E-02       -1.65666866405472E-02        0.996614307546301
            // -0.052777255775123           0.133587212625612           0.989996145334764
            // -0.170113907689415          -6.79762703521364E-02        0.983630798854133

            // ------------------------------------------------------------------

            // ----- calculate inclination and highside values
            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {
                DiyData[nElement].Inc = modSupport.Angle(DiyData[nElement].Gz, Sqrt(Pow(DiyData[nElement].Gx, 2d) + Pow(DiyData[nElement].Gy, 2d)));
                DiyData[nElement].Hsd = modSupport.Angle(-DiyData[nElement].Gx, DiyData[nElement].Gy);
                if (DiyData[nElement].Hsd < 0d)
                {
                    DiyData[nElement].Hsd = DiyData[nElement].Hsd + modConstant.gcTwoPi;
                }
            }

            // ----- calculate the Gt values
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
                DiyData[nElement].Gt = Sqrt(Pow(DiyData[nElement].Gx, 2d) + Pow(DiyData[nElement].Gy, 2d) + Pow(DiyData[nElement].Gz, 2d));

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGt1 = 0d;
            dGt2 = 0d;

            var loopTo4 = nElements - 1;
            for (nElement = 0; nElement <= loopTo4; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                // If BitGet(DiyData(nElement).Flag, 0) Then
                nRows = nRows + 1;
                dGt1 = dGt1 + DiyData[nElement].Gt;
                dGt2 = dGt2 + Pow(DiyData[nElement].Gt, 2d);
                // End If

            }

            // ----- average
            if (nRows > 0)
            {
                Diy.GtAve = dGt1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Diy.GtStd = Sqrt((dGt2 - dGt1 * dGt1 / nRows) / (nRows - 1));
            }
            else
            {
                Diy.GtStd = 0d;
            }

            return default;

        }

        public bool CalculateRawValues()
        {

            int nElement;
            int nElements;
            int nRows;
            int nCentre;

            double dGtm1;
            double dGtm2;
            double dCtrDepth;
            double dAlpha;
            double dBeta;
            double dA;
            double dB;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;
            nElements = InputData.Count;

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
                if (mbDoGzMisCalcs & Centres.Count > 0)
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
                                dB = Centres[nCentre].MisDir; // * gcDeg2Rad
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
                RawData.add(new clsRawData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                RawData[nElement].Flag = InputData[nElement].Flag;
                RawData[nElement].Depth = InputData[nElement].Depth;
                RawData[nElement].Gx = InputData[nElement].Gx + dAlpha * InputData[nElement].Gz;
                RawData[nElement].Gy = InputData[nElement].Gy + dBeta * InputData[nElement].Gz;
                RawData[nElement].Gz = InputData[nElement].Gz - dAlpha * InputData[nElement].Gx - dBeta * InputData[nElement].Gy;

                RawData[nElement].Gte = mdGravity;

                // ----- calculate the inclination and highside for each element
                RawData[nElement].Inc = modSupport.Angle(RawData[nElement].Gz, Sqrt(Pow(RawData[nElement].Gx, 2d) + Pow(RawData[nElement].Gy, 2d)));
                RawData[nElement].Hsd = modSupport.Angle(-RawData[nElement].Gx, RawData[nElement].Gy);
                if (RawData[nElement].Hsd < 0d)
                {
                    RawData[nElement].Hsd = RawData[nElement].Hsd + modConstant.gcTwoPi;
                }

                RawData[nElement].Gtm = Sqrt(Pow(RawData[nElement].Gx, 2d) + Pow(RawData[nElement].Gy, 2d) + Pow(RawData[nElement].Gz, 2d));
                RawData[nElement].GxyInc = CalcXYInc(RawData[nElement].Gx, RawData[nElement].Gy);
                RawData[nElement].GzInc = CalcZInc(RawData[nElement].Gz);

            }

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGtm1 = 0d;
            dGtm2 = 0d;

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- if station is enabled (Flag(0) is True), then include the station
                if (modSupport.BitGet(RawData[nElement].Flag, 0))
                {

                    nRows = nRows + 1;

                    // ----- running totals to calculate Mean
                    dGtm1 = dGtm1 + RawData[nElement].Gtm;

                    // ----- running totals to calculate Standard Deviation
                    dGtm2 = dGtm2 + Pow(RawData[nElement].Gtm, 2d);

                }

            }

            // ----- calculate the mean values
            Raw.GtmAve = dGtm1 / nRows;

            // ----- calculate the standard deviation values
            // make sure there is at least one value
            if (nRows > 1)
            {
                Raw.GtmStd = Sqrt((dGtm2 - dGtm1 * dGtm1 / nRows) / (nRows - 1));
            }
            else
            {
                Raw.GtmStd = 0d;
            }

            // ----- Calculate highside spread
            CalcRawHsSpread(ref nElements);
            return default;

        }

        public bool CalculateSfeValues()
        {

            int nElement;
            int nElements;
            int nRows;

            double dGxCorr;
            double dGyCorr;
            double dGzCorr;
            double sGxCorr;
            double sGyCorr;

            double dGx1;
            double dGy1;
            double dGz1;
            var sGx1 = default(double);
            var sGy1 = default(double);
            double dGt1;
            double dGx2;
            double dGy2;
            double dGz2;
            var sGx2 = default(double);
            var sGy2 = default(double);
            double dGt2;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                SfeData.add(new clsSfeData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                SfeData[nElement].Flag = RawData[nElement].Flag;
                SfeData[nElement].Depth = RawData[nElement].Depth;

            }

            CalcSfe(ref nElements);

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGx1 = 0d;
            dGy1 = 0d;
            dGz1 = 0d;
            dGx2 = 0d;
            dGy2 = 0d;
            dGz2 = 0d;

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- if Flag(0) is set then process this station
                if (modSupport.BitGet(SfeData[nElement].Flag, 0))
                {
                    if (SfeData[nElement].dGx + SfeData[nElement].dGy + SfeData[nElement].dGz != 0d)
                    {
                        nRows = nRows + 1;
                        dGx1 = dGx1 + SfeData[nElement].dGx;
                        dGy1 = dGy1 + SfeData[nElement].dGy;
                        dGz1 = dGz1 + SfeData[nElement].dGz;
                        sGx1 = sGx1 + SfeData[nElement].sGx;
                        sGy1 = sGy1 + SfeData[nElement].sGy;
                        dGx2 = dGx2 + Pow(SfeData[nElement].dGx, 2d);
                        dGy2 = dGy2 + Pow(SfeData[nElement].dGy, 2d);
                        dGz2 = dGz2 + Pow(SfeData[nElement].dGz, 2d);
                        sGx2 = sGx2 + Pow(SfeData[nElement].sGx, 2d);
                        sGy2 = sGy2 + Pow(SfeData[nElement].sGy, 2d);
                    }
                }

            }

            // ----- average
            if (nRows > 0)
            {
                Sfe.dGxAve = dGx1 / nRows;
                Sfe.dGyAve = dGy1 / nRows;
                Sfe.dGzAve = dGz1 / nRows;
                Sfe.sGxAve = sGx1 / nRows;
                Sfe.sGyAve = sGy1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Sfe.dGxStd = Sqrt((dGx2 - Pow(dGx1, 2d) / nRows) / (nRows - 1));
                Sfe.dGyStd = Sqrt((dGy2 - Pow(dGy1, 2d) / nRows) / (nRows - 1));
                Sfe.dGzStd = Sqrt((dGz2 - Pow(dGz1, 2d) / nRows) / (nRows - 1));
                Sfe.sGxStd = Sqrt((sGx2 - Pow(sGx1, 2d) / nRows) / (nRows - 1));
                Sfe.sGyStd = Sqrt((sGy2 - Pow(sGy1, 2d) / nRows) / (nRows - 1));
            }
            else
            {
                Sfe.dGxStd = 0d;
                Sfe.dGyStd = 0d;
                Sfe.dGzStd = 0d;
                Sfe.sGxStd = 0d;
                Sfe.sGyStd = 0d;
            }

            if (Sfe.dGxStdx >= Abs(Sfe.dGxAvex) | mnValidSfedGx <= 1)
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.dGxError, true);
                dGxCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.dGxError, false);
                dGxCorr = Sfe.dGxAvex;
            }

            if (Sfe.dGyStdx >= Abs(Sfe.dGyAvex) | mnValidSfedGy <= 1)
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.dGyError, true);
                dGyCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.dGyError, false);
                dGyCorr = Sfe.dGyAvex;
            }

            if (Sfe.dGzStdx >= Abs(Sfe.dGzAvex) | mnValidSfedGz <= 1)
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.dGzError, true);
                dGzCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.dGzError, false);
                dGzCorr = Sfe.dGzAvex;
            }

            if (Sfe.sGxStdx >= Abs(Sfe.sGxAvex) | mnValidSfesGx <= 1)
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.sGxError, true);
                sGxCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.sGxError, false);
                sGxCorr = Sfe.sGxAvex;
            }

            if (Sfe.sGyStdx >= Abs(Sfe.sGyAvex) | mnValidSfesGy <= 1)
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.sGyError, true);
                sGyCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Sfe.Flag, (int)eIcaFlags.sGyError, false);
                sGyCorr = Sfe.sGyAvex;
            }

            // ----- calculate the Gx, Gy and Gz values
            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {
                SfeData[nElement].Gx = (RawData[nElement].Gx - dGxCorr / 1000d) / (1d + sGxCorr / 100d);
                SfeData[nElement].Gy = (RawData[nElement].Gy - dGyCorr / 1000d) / (1d + sGyCorr / 100d);
                SfeData[nElement].Gz = RawData[nElement].Gz - dGzCorr / 1000d;
            }

            // ----- calculate inclination and highside values
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
            {
                SfeData[nElement].Inc = modSupport.Angle(SfeData[nElement].Gz, Sqrt(Pow(SfeData[nElement].Gx, 2d) + Pow(SfeData[nElement].Gy, 2d)));
                SfeData[nElement].Hsd = modSupport.Angle(-SfeData[nElement].Gx, SfeData[nElement].Gy);
                if (SfeData[nElement].Hsd < 0d)
                {
                    SfeData[nElement].Hsd = SfeData[nElement].Hsd + modConstant.gcTwoPi;
                }
            }

            // ----- calculate the Gt values
            var loopTo4 = nElements - 1;
            for (nElement = 0; nElement <= loopTo4; nElement++)
                SfeData[nElement].Gt = Sqrt(Pow(SfeData[nElement].Gx, 2d) + Pow(SfeData[nElement].Gy, 2d) + Pow(SfeData[nElement].Gz, 2d));

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGt1 = 0d;
            dGt2 = 0d;

            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                // If BitGet(SfeData(nElement).Flag, 0) Then
                nRows = nRows + 1;
                dGt1 = dGt1 + SfeData[nElement].Gt;
                dGt2 = dGt2 + Pow(SfeData[nElement].Gt, 2d);
                // End If

            }

            // ----- average
            if (nRows > 0)
            {
                Sfe.GtAve = dGt1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Sfe.GtStd = Sqrt((dGt2 - dGt1 * dGt1 / nRows) / (nRows - 1));
            }
            else
            {
                Sfe.GtStd = 0d;
            }

            // ----- calculate the maximum and minimum limits
            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                SfeData[nElement].dGxMax = SfeData[nElement].dGx + SfeData[nElement].dGxAcc;
                SfeData[nElement].dGxMin = SfeData[nElement].dGx - SfeData[nElement].dGxAcc;
                SfeData[nElement].dGyMax = SfeData[nElement].dGy + SfeData[nElement].dGyAcc;
                SfeData[nElement].dGyMin = SfeData[nElement].dGy - SfeData[nElement].dGyAcc;
                SfeData[nElement].sGxMax = SfeData[nElement].sGx + SfeData[nElement].sGxAcc;
                SfeData[nElement].sGxMin = SfeData[nElement].sGx - SfeData[nElement].sGxAcc;
                SfeData[nElement].sGyMax = SfeData[nElement].sGy + SfeData[nElement].sGyAcc;
                SfeData[nElement].sGyMin = SfeData[nElement].sGy - SfeData[nElement].sGyAcc;
            }

            return default;

        }

        private void CalcAccelErrors(ref double[,] RGdata, ref double[] RGte, ref int Nst, ref bool ErrCalc, ref double[] GErrors, ref double[] GAcc)
        {

            const double Precision = 0.000001d;

            int i;
            int j;
            int Index;
            double F;
            double Fmin;
            double Gte2;
            double Gtot;
            double Gx;
            double Gy;
            double Gz;
            double dGx;
            double dGy;
            double dGz;
            double Sx;
            double Sy;
            double StdErr;
            double dSdx;
            double dSdy;
            double dSdz;
            double dSdSx;
            double dSdSy;
            double d2Sdxx;
            double d2Sdxy;
            double d2Sdxz;
            double d2SdxSx;
            double d2SdxSy;
            double d2Sdyx;
            double d2Sdyy;
            double d2Sdyz;
            double d2SdySx;
            double d2SdySy;
            double d2Sdzx;
            double d2Sdzy;
            double d2Sdzz;
            double d2SdzSx;
            double d2SdzSy;
            double d2SdSxx;
            double d2SdSxy;
            double d2SdSxz;
            double d2SdSxSx;
            double d2SdSxSy;
            double d2SdSyx;
            double d2SdSyy;
            double d2SdSyz;
            double d2SdSySx;
            double d2SdSySy;

            // UPGRADE_WARNING: Lower bound of array H was changed from 1,1 to 0,0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            var H = new double[6, 6];
            double[,] HInv;
            // UPGRADE_WARNING: Lower bound of array G was changed from 1,1 to 0,0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            var G = new double[6, 6];
            double[,] ErrVec;
            double E, Eprev;
            bool Converged;
            bool ErrOccurred;
            int nIterations;
            double fac;

            string sMsg;

            // UPGRADE_WARNING: Lower bound of array GErrors was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            // UPGRADE_ISSUE: As Double was removed from ReDim GErrors(1 To 5) statement. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="19AFCB41-AA8E-4E6B-A441-A3E802E5FD64"'
            GErrors = new double[6];
            // UPGRADE_WARNING: Lower bound of array GAcc was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
            // UPGRADE_ISSUE: As Double was removed from ReDim GAcc(1 To 5) statement. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="19AFCB41-AA8E-4E6B-A441-A3E802E5FD64"'
            GAcc = new double[6];

            Converged = false;
            ErrOccurred = false;
            nIterations = 0;
            Eprev = 1000.0d;
            dGx = 0.0d;
            dGy = 0.0d;
            dGz = 0.0d;
            Sx = 0.0d;
            Sy = 0.0d;

            do
            {
                for (i = 1; i <= 5; i++)
                {
                    G[i, 1] = 0.0d;
                    for (j = 1; j <= 5; j++)
                        H[i, j] = 0.0d;
                }
                Fmin = 0.0d;

                var loopTo = Nst - 1;
                for (Index = 0; Index <= loopTo; Index++)
                {
                    // UPGRADE_WARNING: Couldn't resolve default property of object RGdata(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    Gx = (RGdata[Index, 1] - dGx) / (1d + Sx);
                    // UPGRADE_WARNING: Couldn't resolve default property of object RGdata(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    Gy = (RGdata[Index, 2] - dGy) / (1d + Sy);
                    // UPGRADE_WARNING: Couldn't resolve default property of object RGdata(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    Gz = RGdata[Index, 3] - dGz;
                    Gtot = Sqrt(Pow(Gx, 2d) + Pow(Gy, 2d) + Pow(Gz, 2d));
                    // UPGRADE_WARNING: Couldn't resolve default property of object RGte(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    Gte2 = Pow(RGte[Index], 2d);
                    F = Pow(Pow(Gtot, 2d) - Gte2, 2d);

                    dSdx = 4.0d * Gx * (Pow(Gtot, 2d) - Gte2);
                    dSdy = 4.0d * Gy * (Pow(Gtot, 2d) - Gte2);
                    dSdz = 4.0d * Gz * (Pow(Gtot, 2d) - Gte2);
                    dSdSx = 4.0d * Pow(Gx, 2d) * (Pow(Gtot, 2d) - Gte2);
                    dSdSy = 4.0d * Pow(Gy, 2d) * (Pow(Gtot, 2d) - Gte2);

                    d2Sdxx = 4.0d * (Pow(Gtot, 2d) - Gte2 + 2.0d * Pow(Gx, 2d));
                    d2Sdxy = 8.0d * Gx * Gy;
                    d2Sdxz = 8.0d * Gx * Gz;
                    d2SdxSx = 4.0d * Gx * (Pow(Gtot, 2d) - Gte2 + 2.0d * Pow(Gx, 2d));
                    d2SdxSy = 8.0d * Gx * Pow(Gy, 2d);

                    d2Sdyx = 8.0d * Gx * Gy;
                    d2Sdyy = 4.0d * (Pow(Gtot, 2d) - Gte2 + 2.0d * Pow(Gy, 2d));
                    d2Sdyz = 8.0d * Gy * Gz;
                    d2SdySx = 8.0d * Pow(Gx, 2d) * Gy;
                    d2SdySy = 4.0d * Gy * (Pow(Gtot, 2d) - Gte2 + 2.0d * Pow(Gy, 2d));

                    d2Sdzx = 8.0d * Gx * Gz;
                    d2Sdzy = 8.0d * Gy * Gz;
                    d2Sdzz = 4.0d * (Pow(Gtot, 2d) - Gte2 + 2.0d * Pow(Gz, 2d));
                    d2SdzSx = 8.0d * Pow(Gx, 2d) * Gz;
                    d2SdzSy = 8.0d * Pow(Gy, 2d) * Gz;

                    d2SdSxx = 8.0d * Gx * (Pow(Gtot, 2d) - Gte2 + Pow(Gx, 2d));
                    d2SdSxy = 8.0d * Pow(Gx, 2d) * Gy;
                    d2SdSxz = 8.0d * Pow(Gx, 2d) * Gz;
                    d2SdSxSx = 8.0d * Pow(Gx, 2d) * (Pow(Gtot, 2d) - Gte2 + Pow(Gx, 2d));
                    d2SdSxSy = 8.0d * Pow(Gx, 2d) * Pow(Gy, 2d);

                    d2SdSyx = 8.0d * Gx * Pow(Gy, 2d);
                    d2SdSyy = 8.0d * Gy * (Pow(Gtot, 2d) - Gte2 + Pow(Gy, 2d));
                    d2SdSyz = 8.0d * Pow(Gy, 2d) * Gz;
                    d2SdSySx = 8.0d * Pow(Gx, 2d) * Pow(Gy, 2d);
                    d2SdSySy = 8.0d * Pow(Gy, 2d) * (Pow(Gtot, 2d) - Gte2 + Pow(Gy, 2d));

                    Fmin = Fmin + F;
                    G[1, 1] = G[1, 1] + dSdx;
                    G[2, 1] = G[2, 1] + dSdy;
                    G[3, 1] = G[3, 1] + dSdz;
                    G[4, 1] = G[4, 1] + dSdSx;
                    G[5, 1] = G[5, 1] + dSdSy;

                    H[1, 1] = H[1, 1] + d2Sdxx;
                    H[1, 2] = H[1, 2] + d2Sdxy;
                    H[1, 3] = H[1, 3] + d2Sdxz;
                    H[1, 4] = H[1, 4] + d2SdxSx;
                    H[1, 5] = H[1, 5] + d2SdxSy;

                    H[2, 1] = H[2, 1] + d2Sdyx;
                    H[2, 2] = H[2, 2] + d2Sdyy;
                    H[2, 3] = H[2, 3] + d2Sdyz;
                    H[2, 4] = H[2, 4] + d2SdySx;
                    H[2, 5] = H[2, 5] + d2SdySy;

                    H[3, 1] = H[3, 1] + d2Sdzx;
                    H[3, 2] = H[3, 2] + d2Sdzy;
                    H[3, 3] = H[3, 3] + d2Sdzz;
                    H[3, 4] = H[3, 4] + d2SdzSx;
                    H[3, 5] = H[3, 5] + d2SdzSy;

                    H[4, 1] = H[4, 1] + d2SdSxx;
                    H[4, 2] = H[4, 2] + d2SdSxy;
                    H[4, 3] = H[4, 3] + d2SdSxz;
                    H[4, 4] = H[4, 4] + d2SdSxSx;
                    H[4, 5] = H[4, 5] + d2SdSxSy;

                    H[5, 1] = H[5, 1] + d2SdSyx;
                    H[5, 2] = H[5, 2] + d2SdSyy;
                    H[5, 3] = H[5, 3] + d2SdSyz;
                    H[5, 4] = H[5, 4] + d2SdSySx;
                    H[5, 5] = H[5, 5] + d2SdSySy;

                }

                HInv = modCalculations.CalcMInverse(ref H);
                if (Information.Err().Number != 0)
                {
                    ErrOccurred = true;
                    Information.Err().Clear();
                }
                else
                {
                    ErrVec = modCalculations.CalcMMult(ref HInv, ref G);
                    dGx = dGx + ErrVec[1, 1];
                    dGy = dGy + ErrVec[2, 1];
                    dGz = dGz + ErrVec[3, 1];
                    Sx = Sx + ErrVec[4, 1];
                    Sy = Sy + ErrVec[5, 1];
                    fac = 100.0d;
                    for (Index = 1; Index <= 3; Index++)
                        ErrVec[Index, 1] = fac * ErrVec[Index, 1];
                    E = modCalculations.SumSquares2(ref ErrVec);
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
                // sMsg = "Convergence failure, skipping to next station."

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
                    StdErr = Fmin;
                }
                else
                {
                    StdErr = Fmin / (Nst - 5);
                }
                // UPGRADE_WARNING: Couldn't resolve default property of object GAcc(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GAcc[1] = Sqrt(StdErr * Abs(HInv[1, 1])) * 1000.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GAcc(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GAcc[2] = Sqrt(StdErr * Abs(HInv[2, 2])) * 1000.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GAcc(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GAcc[3] = Sqrt(StdErr * Abs(HInv[3, 3])) * 1000.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GAcc(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GAcc[4] = Sqrt(StdErr * Abs(HInv[4, 4])) * 100.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GAcc(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GAcc[5] = Sqrt(StdErr * Abs(HInv[5, 5])) * 100.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GErrors(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GErrors[1] = dGx * 1000.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GErrors(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GErrors[2] = dGy * 1000.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GErrors(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GErrors[3] = dGz * 1000.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GErrors(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GErrors[4] = Sx * 100.0d;
                // UPGRADE_WARNING: Couldn't resolve default property of object GErrors(). Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                GErrors[5] = Sy * 100.0d;
            }

        }

        public bool CalculateTfcValues()
        {

            int nElement;
            int nElements;
            int nRows;

            double dGxCorr;
            double dGyCorr;
            double dGzCorr;

            double dGx1;
            double dGy1;
            double dGz1;
            double dGt1;
            double dGx2;
            double dGy2;
            double dGz2;
            double dGt2;

            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                TfcData.add(new clsTfcData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                TfcData[nElement].Flag = RawData[nElement].Flag;
                TfcData[nElement].Depth = RawData[nElement].Depth;

            }

            CalcTfc(ref nElements);

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGx1 = 0d;
            dGy1 = 0d;
            dGz1 = 0d;
            dGx2 = 0d;
            dGy2 = 0d;
            dGz2 = 0d;

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(TfcData[nElement].Flag, 0))
                {
                    if (TfcData[nElement].dGx + TfcData[nElement].dGy + TfcData[nElement].dGz != 0d)
                    {
                        nRows = nRows + 1;
                        dGx1 = dGx1 + TfcData[nElement].dGx;
                        dGy1 = dGy1 + TfcData[nElement].dGy;
                        dGz1 = dGz1 + TfcData[nElement].dGz;
                        dGx2 = dGx2 + Pow(TfcData[nElement].dGx, 2d);
                        dGy2 = dGy2 + Pow(TfcData[nElement].dGy, 2d);
                        dGz2 = dGz2 + Pow(TfcData[nElement].dGz, 2d);
                    }
                }

            }

            // ----- average
            if (nRows > 0)
            {
                Tfc.dGxAve = dGx1 / nRows;
                Tfc.dGyAve = dGy1 / nRows;
                Tfc.dGzAve = dGz1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Tfc.dGxStd = Sqrt((dGx2 - Pow(dGx1, 2d) / nRows) / (nRows - 1));
                Tfc.dGyStd = Sqrt((dGy2 - Pow(dGy1, 2d) / nRows) / (nRows - 1));
                Tfc.dGzStd = Sqrt((dGz2 - Pow(dGz1, 2d) / nRows) / (nRows - 1));
            }
            else
            {
                Tfc.dGxStd = 0d;
                Tfc.dGyStd = 0d;
                Tfc.dGzStd = 0d;
            }

            if (Tfc.dGxStdx >= Abs(Tfc.dGxAvex) | mnValidTfcdGx < 1)
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eIcaFlags.dGxError, true);
                dGxCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eIcaFlags.dGxError, false);
                dGxCorr = Tfc.dGxAvex;
            }

            if (Tfc.dGyStdx >= Abs(Tfc.dGyAvex) | mnValidTfcdGy < 1)
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eIcaFlags.dGyError, true);
                dGyCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eIcaFlags.dGyError, false);
                dGyCorr = Tfc.dGyAvex;
            }

            if (Tfc.dGzStdx >= Abs(Tfc.dGzAvex) | mnValidTfcdGz < 1)
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eIcaFlags.dGzError, true);
                dGzCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Tfc.Flag, (int)eIcaFlags.dGzError, false);
                dGzCorr = Tfc.dGzAvex;
            }

            // ----- calculate the Gx, Gy and Gz values
            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {
                TfcData[nElement].Gx = RawData[nElement].Gx - dGxCorr / 1000d; // -0.4874 -  0.318099728718218 / 1000
                TfcData[nElement].Gy = RawData[nElement].Gy - dGyCorr / 1000d; // 0.1109 - -0.39288655778458 / 1000
                TfcData[nElement].Gz = RawData[nElement].Gz - dGzCorr / 1000d; // 0.8664 - -1.58574355088357 / 1000
            }

            // ----- calculate inclination and highside values
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
            {
                TfcData[nElement].Inc = modSupport.Angle(TfcData[nElement].Gz, Sqrt(Pow(TfcData[nElement].Gx, 2d) + Pow(TfcData[nElement].Gy, 2d)));
                TfcData[nElement].Hsd = modSupport.Angle(-TfcData[nElement].Gx, TfcData[nElement].Gy);
                if (TfcData[nElement].Hsd < 0d)
                {
                    TfcData[nElement].Hsd = TfcData[nElement].Hsd + modConstant.gcTwoPi;
                }
            }

            // ----- calculate the Gt values
            var loopTo4 = nElements - 1;
            for (nElement = 0; nElement <= loopTo4; nElement++)
                TfcData[nElement].Gt = Sqrt(Pow(TfcData[nElement].Gx, 2d) + Pow(TfcData[nElement].Gy, 2d) + Pow(TfcData[nElement].Gz, 2d));

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGt1 = 0d;
            dGt2 = 0d;

            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                // If BitGet(TfcData(nElement).Flag, 0) Then
                nRows = nRows + 1;
                dGt1 = dGt1 + TfcData[nElement].Gt;
                dGt2 = dGt2 + Pow(TfcData[nElement].Gt, 2d);
                // End If

            }

            // ----- average
            if (nRows > 0)
            {
                Tfc.GtAve = dGt1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Tfc.GtStd = Sqrt((dGt2 - dGt1 * dGt1 / nRows) / (nRows - 1));
            }
            else
            {
                Tfc.GtStd = 0d;
            }

            // ----- calculate the maximum and minimum limits
            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                TfcData[nElement].dGxMax = TfcData[nElement].dGx + TfcData[nElement].dGxAcc;
                TfcData[nElement].dGxMin = TfcData[nElement].dGx - TfcData[nElement].dGxAcc;
                TfcData[nElement].dGyMax = TfcData[nElement].dGy + TfcData[nElement].dGyAcc;
                TfcData[nElement].dGyMin = TfcData[nElement].dGy - TfcData[nElement].dGyAcc;
            }

            return default;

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

            double dXVal;
            double dYVal;
            double dZVal;
            double dStudentT;
            double dStdErr;

            double[] aGx;
            double[] aGy;
            double[] aGz;
            // Dim aGr() As Double

            double[] dError;
            double[] dGError;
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

                dGError = new double[nElements];
                var loopTo = nElements - 1;
                for (nElement = 0; nElement <= loopTo; nElement++)
                    dGError[nElement] = Pow(RawData[nElement].Gx, 2d) + Pow(RawData[nElement].Gy, 2d) + Pow(RawData[nElement].Gz, 2d) - Pow(RawData[nElement].Gte, 2d);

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

                var aGErr = new double[mnRowsForSpread];
                aGx = new double[mnRowsForSpread];
                aGy = new double[mnRowsForSpread];
                aGz = new double[mnRowsForSpread];
                dError = new double[mnRowsForSpread];
                var aGe = new double[mnRowsForSpread];

                dXVal = 0d;
                dYVal = 0d;
                dZVal = 0d;
                mnValidTfcdGx = 0;
                mnValidTfcdGy = 0;
                Tfc.dGxAvex = 0d;
                Tfc.dGyAvex = 0d;
                dStudentT = modMathFuncs.TInv_dist(0.05d, mnRowsForSpread - 3);

                nRows = nValidElements - mnRowsForSpread + 1;
                nRowOffset = Conversion.Int(mnRowsForSpread / 2);

                var loopTo2 = nRows - 1;
                for (nRow = 0; nRow <= loopTo2; nRow++)
                {

                    var loopTo3 = mnRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo3; nElement++)
                    {
                        aGErr[nElement] = dGError[ValidStations[nRow + nElement]] * Pow(1000d, 2d);
                        aGe[nElement] = RawData[ValidStations[nRow + nElement]].Gte * 1000d;
                        aGx[nElement] = RawData[ValidStations[nRow + nElement]].Gx * 1000d;
                        aGy[nElement] = RawData[ValidStations[nRow + nElement]].Gy * 1000d;
                        aGz[nElement] = RawData[ValidStations[nRow + nElement]].Gz * 1000d;
                    }

                    dMatrix[1, 1] = modCalculations.SumSquares(ref aGx);
                    dMatrix[1, 2] = modCalculations.SumProduct(ref aGx, ref aGy);
                    dMatrix[1, 3] = modCalculations.SumProduct(ref aGx, ref aGz);

                    dMatrix[2, 1] = modCalculations.SumProduct(ref aGy, ref aGx);
                    dMatrix[2, 2] = modCalculations.SumSquares(ref aGy);
                    dMatrix[2, 3] = modCalculations.SumProduct(ref aGy, ref aGz);

                    dMatrix[3, 1] = modCalculations.SumProduct(ref aGz, ref aGx);
                    dMatrix[3, 2] = modCalculations.SumProduct(ref aGz, ref aGy);
                    dMatrix[3, 3] = modCalculations.SumSquares(ref aGz);

                    dVector[1, 1] = modCalculations.SumProduct(ref aGx, ref aGErr) / 2d;
                    dVector[2, 1] = modCalculations.SumProduct(ref aGy, ref aGErr) / 2d;
                    dVector[3, 1] = modCalculations.SumProduct(ref aGz, ref aGErr) / 2d;

                    nValidElement = ValidStations[nRow + nRowOffset];
                    dInvMatrix = modCalculations.CalcMInverse(ref dMatrix);

                    dMatrixMMult = modCalculations.CalcMMult(ref dInvMatrix, ref dVector);
                    TfcData[nValidElement].dGx = dMatrixMMult[1, 1];
                    TfcData[nValidElement].dGy = dMatrixMMult[2, 1];
                    TfcData[nValidElement].dGz = dMatrixMMult[3, 1];

                    var loopTo4 = mnRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo4; nElement++)
                    {
                        dError[nElement] = aGx[nElement] * TfcData[nValidElement].dGx + aGy[nElement] * TfcData[nValidElement].dGy + aGz[nElement] * TfcData[nValidElement].dGz;
                        dError[nElement] = dError[nElement] - 0.5d * aGErr[nElement];
                    }

                    dStdErr = modCalculations.SumSquares(ref dError) / (mnRowsForSpread - 3);
                    TfcData[nValidElement].dGxAcc = Sqrt(dInvMatrix[1, 1] * dStdErr);
                    TfcData[nValidElement].dGyAcc = Sqrt(dInvMatrix[2, 2] * dStdErr);
                    TfcData[nValidElement].dGzAcc = Sqrt(dInvMatrix[3, 3] * dStdErr);

                    if (TfcData[nValidElement].dGxAcc * dStudentT > Abs(TfcData[nValidElement].dGx))
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 1, true);
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 1, false);
                        dXVal = (dXVal + Pow(Tfc.dGxAvex - TfcData[nValidElement].dGx, 2d) / (mnValidTfcdGx + 1)) * mnValidTfcdGx / (mnValidTfcdGx + 1);
                        Tfc.dGxAvex = (mnValidTfcdGx * Tfc.dGxAvex + TfcData[nValidElement].dGx) / (mnValidTfcdGx + 1);
                        mnValidTfcdGx = mnValidTfcdGx + 1;
                    }

                    if (TfcData[nValidElement].dGyAcc * dStudentT > Abs(TfcData[nValidElement].dGy))
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 2, true);
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 2, false);
                        dYVal = (dYVal + Pow(Tfc.dGyAvex - TfcData[nValidElement].dGy, 2d) / (mnValidTfcdGy + 1)) * mnValidTfcdGy / (mnValidTfcdGy + 1);
                        Tfc.dGyAvex = (mnValidTfcdGy * Tfc.dGyAvex + TfcData[nValidElement].dGy) / (mnValidTfcdGy + 1);
                        mnValidTfcdGy = mnValidTfcdGy + 1;
                    }

                    if (TfcData[nValidElement].dGzAcc * dStudentT > Abs(TfcData[nValidElement].dGz))
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 3, true);
                    }
                    else
                    {
                        modSupport.BitSet(ref TfcData[nValidElement].Flag, 3, false);
                        dZVal = (dZVal + Pow(Tfc.dGzAvex - TfcData[nValidElement].dGz, 2d) / (mnValidTfcdGz + 1)) * mnValidTfcdGz / (mnValidTfcdGz + 1);
                        Tfc.dGzAvex = (mnValidTfcdGz * Tfc.dGzAvex + TfcData[nValidElement].dGz) / (mnValidTfcdGz + 1);
                        mnValidTfcdGz = mnValidTfcdGz + 1;
                    }

                }

                if (mnValidTfcdGx > 1)
                {
                    Tfc.dGxStdx = Sqrt(dXVal * mnValidTfcdGx / (mnValidTfcdGx - 1));
                }
                else
                {
                    Tfc.dGxStdx = 0d;
                }

                if (mnValidTfcdGy > 1)
                {
                    Tfc.dGyStdx = Sqrt(dYVal * mnValidTfcdGy / (mnValidTfcdGy - 1));
                }
                else
                {
                    Tfc.dGyStdx = 0d;
                }

                if (mnValidTfcdGz > 1)
                {
                    Tfc.dGzStdx = Sqrt(dZVal * mnValidTfcdGz / (mnValidTfcdGz - 1));
                }
                else
                {
                    Tfc.dGzStdx = 0d;
                }

            }

        }

        private void CalcRawHsSpread(ref int nElements)
        {

            bool bLoop;

            int nElement;
            int nStations;
            int nRowNum;
            int nValidRows;
            int nValidCount;
            int nValidElements;
            int nMinSpreadCount;
            int nRowsForSpread;
            int nRowOffset;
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
                    if (modSupport.BitGet(InputData[nElement].Flag, 0))
                    {
                        ValidStations[nValidCount] = nElement;
                        nValidCount = nValidCount + 1;
                    }
                }

                bLoop = true;
                while (bLoop)
                {

                    // ----- if number of valid stations is less than 5, we don't have enough to perform the calculations
                    // but use all the valid stations anyway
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
                            dRHsd[nStations] = RawData[ValidStations[nRowNum + nStations]].Hsd;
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
                        RawData[nRowGD].HsdSpread = dStdDev / dMaxSpread;
                        if (RawData[nRowGD].HsdSpread < dMinSpread)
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
                    else if (nMinSpreadCount == 0)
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
                        // sMsg = (sMsg, vbYesNo + vbDefaultButton2, "Insufficient Highside Spread")

                        switch (modSupport.cazMsgBox(sMsg, modConstant.gcMsgQuestYesNoCancel, "", ""))
                        {

                            case MsgBoxResult.Yes:
                                {
                                    if (mnRowsForSpread < nValidCount)
                                    {
                                        mnRowsForSpread = mnRowsForSpread + 1;
                                        var loopTo3 = nElements - 1;
                                        for (nElement = 0; nElement <= loopTo3; nElement++)
                                        {
                                            RawData[nElement].HsdSpread = 0d;
                                            modSupport.BitSet(ref RawData[nElement].Flag, 1, false);
                                        }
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

            if (nValues <= 1)
            {
                CalcStdDevRet = 0d;
            }
            else
            {
                CalcStdDevRet = Sqrt((dValue2 - dValue1 * dValue1 / nValues) / (nValues - 1));
            }

            return CalcStdDevRet;

        }


        public bool CalculateTxyValues()
        {

            int nElement;
            int nElements;
            int nRows;
            int nRow;
            int nIndex;

            double dGxCorr;
            double dGyCorr;
            double KCorr;

            double dGx1;
            double dGy1;
            double K1;
            double dGt1;
            double dGx2;
            double dGy2;
            double k2;
            double dGt2;
            ;

            // Modified
//#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
            /* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo ErrorHandler' at character 86302


                        Input:

                                On Error GoTo ErrorHandler

                         */
            mbCancelled = false;
            mbIgnoreMessages = false;
            mbError = false;

            nElements = RawData.Count;

            // ----- for each element in the array...
            var loopTo = nElements - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
            {

                // ----- transfer the values from the Input array to the Raw array
                TxyData.add(new clsTxyData(0, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
                TxyData[nElement].Flag = RawData[nElement].Flag;
                TxyData[nElement].Depth = RawData[nElement].Depth;

            }

            CalcTxy(ref nElements);

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGx1 = 0d;
            dGy1 = 0d;
            K1 = 0d;
            dGx2 = 0d;
            dGy2 = 0d;
            k2 = 0d;

            var loopTo1 = nElements - 1;
            for (nElement = 0; nElement <= loopTo1; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                if (modSupport.BitGet(TxyData[nElement].Flag, 0))
                {
                    if (TxyData[nElement].dGx + TxyData[nElement].dGy + TxyData[nElement].K != 0d)
                    {
                        nRows = nRows + 1;
                        dGx1 = dGx1 + TxyData[nElement].dGx;
                        dGy1 = dGy1 + TxyData[nElement].dGy;
                        K1 = K1 + TxyData[nElement].K;
                        dGx2 = dGx2 + Pow(TxyData[nElement].dGx, 2d);
                        dGy2 = dGy2 + Pow(TxyData[nElement].dGy, 2d);
                        k2 = k2 + Pow(TxyData[nElement].K, 2d);
                    }
                }

            }

            // ----- average
            if (nRows > 0)
            {
                Txy.dGxAve = dGx1 / nRows;
                Txy.dGyAve = dGy1 / nRows;
                Txy.KAve = K1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Txy.dGxStd = Sqrt((dGx2 - Pow(dGx1, 2d) / nRows) / (nRows - 1));
                Txy.dGyStd = Sqrt((dGy2 - Pow(dGy1, 2d) / nRows) / (nRows - 1));
                Txy.KStd = Sqrt((k2 - Pow(K1, 2d) / nRows) / (nRows - 1));
            }
            else
            {
                Txy.dGxStd = 0d;
                Txy.dGyStd = 0d;
                Txy.KStd = 0d;
            }

            if (Txy.dGxStdx >= Abs(Txy.dGxAvex) | mnValidTxydGx < 1)
            {
                modSupport.BitSet(ref Txy.Flag, (int)eIcaFlags.dGxError, true);
                dGxCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Txy.Flag, (int)eIcaFlags.dGxError, false);
                dGxCorr = Txy.dGxAvex;
            }

            if (Txy.dGyStdx >= Abs(Txy.dGyAvex) | mnValidTxydGy < 1)
            {
                modSupport.BitSet(ref Txy.Flag, (int)eIcaFlags.dGyError, true);
                dGyCorr = 0d;
            }
            else
            {
                modSupport.BitSet(ref Txy.Flag, (int)eIcaFlags.dGyError, false);
                dGyCorr = Txy.dGyAvex;
            }

            // ----- calculate the Gx, Gy and Gz values
            var loopTo2 = nElements - 1;
            for (nElement = 0; nElement <= loopTo2; nElement++)
            {
                TxyData[nElement].Gx = RawData[nElement].Gx - dGxCorr / 1000d;
                TxyData[nElement].Gy = RawData[nElement].Gy - dGyCorr / 1000d;
                TxyData[nElement].Gz = RawData[nElement].Gz; // - dGzCorr / 1000
            }

            // ----- calculate inclination and highside values
            var loopTo3 = nElements - 1;
            for (nElement = 0; nElement <= loopTo3; nElement++)
            {
                TxyData[nElement].Inc = modSupport.Angle(TxyData[nElement].Gz, Sqrt(Pow(TxyData[nElement].Gx, 2d) + Pow(TxyData[nElement].Gy, 2d)));
                TxyData[nElement].Hsd = modSupport.Angle(-TxyData[nElement].Gx, TxyData[nElement].Gy);
                if (TxyData[nElement].Hsd < 0d)
                {
                    TxyData[nElement].Hsd = TxyData[nElement].Hsd + modConstant.gcTwoPi;
                }
            }

            // ----- calculate the Gt values
            var loopTo4 = nElements - 1;
            for (nElement = 0; nElement <= loopTo4; nElement++)
                TxyData[nElement].Gt = Sqrt(Pow(TxyData[nElement].Gx, 2d) + Pow(TxyData[nElement].Gy, 2d) + Pow(TxyData[nElement].Gz, 2d));

            // ----- calculate the average and standard deviation values for each column
            nRows = 0;
            dGt1 = 0d;
            dGt2 = 0d;

            var loopTo5 = nElements - 1;
            for (nElement = 0; nElement <= loopTo5; nElement++)
            {

                // ----- if Flag(0) is set then ignore this station
                // If BitGet(TxyData(nElement).Flag, 0) Then
                nRows = nRows + 1;
                dGt1 = dGt1 + TxyData[nElement].Gt;
                dGt2 = dGt2 + Pow(TxyData[nElement].Gt, 2d);
                // End If

            }

            // ----- average
            if (nRows > 0)
            {
                Txy.GtAve = dGt1 / nRows;
            }

            // ----- standard deviation
            if (nRows > 1)
            {
                Txy.GtStd = Sqrt((dGt2 - dGt1 * dGt1 / nRows) / (nRows - 1));
            }
            else
            {
                Txy.GtStd = 0d;
            }

            // ----- calculate the maximum and minimum limits
            var loopTo6 = nElements - 1;
            for (nElement = 0; nElement <= loopTo6; nElement++)
            {
                TxyData[nElement].dGxMax = TxyData[nElement].dGx + TxyData[nElement].dGxAcc;
                TxyData[nElement].dGxMin = TxyData[nElement].dGx - TxyData[nElement].dGxAcc;
                TxyData[nElement].dGyMax = TxyData[nElement].dGy + TxyData[nElement].dGyAcc;
                TxyData[nElement].dGyMin = TxyData[nElement].dGy - TxyData[nElement].dGyAcc;
            };

            //Modified
            //#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
            /* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToZeroStatement not implemented, please report this issue in 'On Error GoTo 0' at character 91985


                        Input:

                                On Error GoTo 0

                         */
            return default;

            //Modified 2536-2561
//        ErrorHandler:
//            ;


//            switch (Information.Err().Number)
//            {
//                default:
//                    {
//                        modGlobal.gnResult = (int)modSupport.cazMsgBox("", modConstant.gcMsgStopOk, "clsIcarus", "CalculateTxyValues");
//                        if (modGlobal.gbDebugMode)
//                        {
//                            Debugger.Break();
//                            ;
//#error Cannot convert ResumeStatementSyntax - see comment for details
//                            /* Cannot convert ResumeStatementSyntax, CONVERSION ERROR: Conversion for ResumeStatement not implemented, please report this issue in 'Resume' at character 92376


//                            Input:
//                             Resume

//                             */
//                        }
//                        mbError = true;
//                        break;
//                    }

//            }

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

            double dGx;
            double dGy;
            double dK;
            double dGxAcc;
            double dGyAcc;
            double dKAcc;

            double dG;
            double dDeltaInc;
            double dMaxDeltaInc;
            double dHsd;
            double dInc;
            var dInc1 = default(double);

            double[] dRGx;
            double[] dRGy;
            double[] dRGz;
            double[] dRGxRaw;
            double[] dRGyRaw;
            double[] dRGzRaw;
            double[] dRDiff;
            double[,] dRdG = null;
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

                nRows = nValidElements - mnRowsForSpread + 1;
                nRowOffset = Conversion.Int(mnRowsForSpread / 2);

                dRGx = new double[mnRowsForSpread];
                dRGy = new double[mnRowsForSpread];
                dRGz = new double[mnRowsForSpread];
                dRGxRaw = new double[mnRowsForSpread];
                dRGyRaw = new double[mnRowsForSpread];
                dRGzRaw = new double[mnRowsForSpread];
                dDBTransSq = new double[mnRowsForSpread];
                dRDiff = new double[mnRowsForSpread];

                mnValidTxydGx = 0;
                mnValidTxydGy = 0;
                dXVal = 0d;
                dYVal = 0d;

                dStudentT = modMathFuncs.TInv_dist(0.05d, mnRowsForSpread - 3);

                var loopTo1 = nRows - 1;
                for (nRow = 0; nRow <= loopTo1; nRow++)
                {

                    var loopTo2 = mnRowsForSpread - 1;
                    for (nElement = 0; nElement <= loopTo2; nElement++)
                    {
                        dRGxRaw[nElement] = RawData[ValidStations[nRow + nElement]].Gx * 1000d;
                        dRGyRaw[nElement] = RawData[ValidStations[nRow + nElement]].Gy * 1000d;
                        dRGzRaw[nElement] = RawData[ValidStations[nRow + nElement]].Gz * 1000d;
                    }

                    dGx = 0d;
                    dGy = 0d;
                    dK = 0d;
                    dMaxDeltaInc = 0d;

                    bError = false;
                    bConverged = false;
                    nCount = 0;

                    do
                    {
                        var loopTo3 = mnRowsForSpread - 1;
                        for (nElement = 0; nElement <= loopTo3; nElement++)
                        {
                            dRGx[nElement] = dRGxRaw[nElement] - dGx;
                            dRGy[nElement] = dRGyRaw[nElement] - dGy;
                            dRGz[nElement] = dRGzRaw[nElement];

                            dInc = modSupport.Angle(dRGz[nElement], Sqrt(Pow(dRGx[nElement], 2d) + Pow(dRGy[nElement], 2d)));
                            dHsd = modSupport.Angle(-dRGx[nElement], dRGy[nElement]);

                            if (nElement == 0)
                            {
                                dInc1 = dInc;
                            }

                            dDeltaInc = dInc - dInc1;
                            if (dDeltaInc > dMaxDeltaInc)
                            {
                                dMaxDeltaInc = Abs(dDeltaInc);
                            }

                            if (dDeltaInc >= 0.001745d)
                            {
                                dRGx[nElement] = dRGx[nElement] + dRGz[nElement] * Cos(dHsd) * dDeltaInc;
                                dRGy[nElement] = dRGy[nElement] - dRGz[nElement] * Sin(dHsd) * dDeltaInc;
                            }

                            dDBTransSq[nElement] = Pow(dRGx[nElement], 2d) + Pow(dRGy[nElement], 2d);
                        }

                        dMatrix[1, 1] = modCalculations.SumSquares(ref dRGx);
                        dMatrix[1, 2] = modCalculations.SumProduct(ref dRGx, ref dRGy);
                        dMatrix[1, 3] = modCalculations.SumTotal(ref dRGx);

                        dMatrix[2, 1] = modCalculations.SumProduct(ref dRGy, ref dRGx);
                        dMatrix[2, 2] = modCalculations.SumSquares(ref dRGy);
                        dMatrix[2, 3] = modCalculations.SumTotal(ref dRGy);

                        dMatrix[3, 1] = modCalculations.SumTotal(ref dRGx);
                        dMatrix[3, 2] = modCalculations.SumTotal(ref dRGy);
                        dMatrix[3, 3] = mnRowsForSpread;

                        dVector[1, 1] = -modCalculations.SumProduct(ref dRGx, ref dDBTransSq);
                        dVector[2, 1] = -modCalculations.SumProduct(ref dRGy, ref dDBTransSq);
                        dVector[3, 1] = -modCalculations.SumTotal(ref dDBTransSq);

                        dInvMat = modCalculations.CalcMInverse(ref dMatrix);
                        if (Information.Err().Number != 0)
                        {
                            bError = true;
                            Information.Err().Clear();
                        }
                        else
                        {
                            dRdG = modCalculations.CalcMMult(ref dInvMat, ref dVector);

                            dGx = dGx - dRdG[1, 1] / 2d;
                            dGy = dGy - dRdG[2, 1] / 2d;
                            dK = -dRdG[3, 1];

                            dG = Sqrt(Pow(dRdG[1, 1], 2d) + Pow(dRdG[2, 1], 2d)) / 2d;

                            if (dG < 0.0002d * RawData[nRow].Gte * 1000d)
                            {
                                bConverged = true;
                            }
                            else
                            {
                                nCount = nCount + 1;
                            }
                        }
                    }
                    while (!(bError | bConverged | nCount > 20));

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
                            dRDiff[nElement] = 2d * dRGx[nElement] * dRdG[1, 1] / 2d + 2d * dRGy[nElement] * dRdG[2, 1] / 2d + dK;
                            dRDiff[nElement] = dRDiff[nElement] - (dRGx[nElement] * dRGx[nElement] + dRGy[nElement] * dRGy[nElement]);
                        }
                        dStdErr = modCalculations.SumSquares(ref dRDiff) / (mnRowsForSpread - 3);
                        dGxAcc = Sqrt(dInvMat[1, 1] * dStdErr) / 2d;
                        dGyAcc = Sqrt(dInvMat[2, 2] * dStdErr) / 2d;
                        dKAcc = Sqrt(dInvMat[3, 3] * dStdErr) / 2d;

                        if (dGx > 500d | dGy > 500d | dGxAcc > 500d | dGyAcc > 500d)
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
                            TxyData[nValidElement].dGx = dGx;
                            TxyData[nValidElement].dGy = dGy;
                            TxyData[nValidElement].K = Sqrt(dK);

                            TxyData[nValidElement].dGxAcc = dGxAcc;
                            TxyData[nValidElement].dGyAcc = dGyAcc;
                            TxyData[nValidElement].KAcc = Sqrt(dKAcc);

                            if (dMaxDeltaInc > 0.0873d | dGxAcc * dStudentT > Abs(dGx)) // 0.052908491067223
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 1, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 1, false);
                                dXVal = (dXVal + Pow(Txy.dGxAvex - dGx, 2d) / (mnValidTxydGx + 1)) * mnValidTxydGx / (mnValidTxydGx + 1);
                                Txy.dGxAvex = (mnValidTxydGx * Txy.dGxAvex + dGx) / (mnValidTxydGx + 1);
                                mnValidTxydGx = mnValidTxydGx + 1;
                            }

                            if (dMaxDeltaInc > 0.0873d | dGyAcc * dStudentT > Abs(dGy))
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 2, true);
                            }
                            else
                            {
                                modSupport.BitSet(ref TxyData[nValidElement].Flag, 2, false);
                                dYVal = (dYVal + Pow(Txy.dGyAvex - dGy, 2d) / (mnValidTxydGy + 1)) * mnValidTxydGy / (mnValidTxydGy + 1);
                                Txy.dGyAvex = (mnValidTxydGy * Txy.dGyAvex + dGy) / (mnValidTxydGy + 1);
                                mnValidTxydGy = mnValidTxydGy + 1;
                            }

                        }
                    }
                }

                if (mnValidTxydGx > 1)
                {
                    Txy.dGxStdx = Sqrt(dXVal * mnValidTxydGx / (mnValidTxydGx - 1));
                }
                else
                {
                    Txy.dGxStdx = 0d;
                }

                if (mnValidTxydGy > 1)
                {
                    Txy.dGyStdx = Sqrt(dYVal * mnValidTxydGy / (mnValidTxydGy - 1));
                }
                else
                {
                    Txy.dGyStdx = 0d;
                }

            }

        }

        private double CalcXYInc(double dGx, double dGy)
        {

            if (Sqrt(Pow(dGx, 2d) + Pow(dGy, 2d)) > 1d)
            {
                return modConstant.gcPiOver2;
            }
            else
            {
                return modSupport.ASin(Sqrt(Pow(dGx, 2d) + Pow(dGy, 2d)));
            }

        }

        private double CalcZInc(double dGz)
        {

            if (dGz > 1d)
            {
                return 0d;
            }
            else
            {
                return Acos(dGz);
            }

        }

        private int CountValidElements()
        {

            int nValidElements = 0;

            foreach (clsInputData oElement in InputData)
            {
                if (modSupport.BitGet(oElement.Flag, 0))
                {
                    nValidElements += 1;
                }
            }

            return nValidElements;

        }


        public clsIcarus() : base()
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

        ~clsIcarus()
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