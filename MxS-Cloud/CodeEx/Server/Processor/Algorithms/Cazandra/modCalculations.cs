using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Cazandra
{

    static class modCalculations
    {

        public static double Finv(int nShots)
        {

            return Conversions.ToDouble(Interaction.Choose(nShots, 0, 0, 0, 0, 10.128d, 9.5521d, 9.2766d, 9.1172d, 9.0135d, 8.9406d, 8.8867d, 8.8452d, 8.8123d, 8.7855d, 8.7633d, 8.7446d, 8.7287d, 8.7149d, 8.7029d, 8.6923d));

        }

        public static bool IsSameQuadrant(double dAzm, int nQuadType)
        {

            if (nQuadType > 0)
            {
                if (dAzm <= modConstant.gcPiOver2 | dAzm >= modConstant.gc3PiOver2)
                    return true;
            }
            else if (nQuadType < 0)
            {
                if (dAzm >= modConstant.gcPiOver2 & dAzm <= modConstant.gc3PiOver2)
                    return true;
            }

            return false;

        }

        public static double SelectSeed(double dAzm, int nQuadType)
        {

            if (nQuadType > 0)
            {
                if (dAzm > modConstant.gcPi)
                {
                    return 315d * modConstant.gcDeg2Rad;
                }
                else
                {
                    return 45d * modConstant.gcDeg2Rad;
                }
            }
            else if (nQuadType < 0)
            {
                if (dAzm > modConstant.gcPi)
                {
                    return 225d * modConstant.gcDeg2Rad;
                }
                else
                {
                    return 135d * modConstant.gcDeg2Rad;
                }
            }

            return default;

        }

        public static double SumSquares2(double[,] Wks1)
        {

            int nElement;

            double dValue;

            dValue = 0d;
            var loopTo = Information.UBound(Wks1, 1);
            for (nElement = Information.LBound(Wks1, 1); nElement <= loopTo; nElement++)
                dValue = dValue + Math.Pow(Wks1[nElement, 1], 2d);

            return dValue;

        }

        public static double SumSquares(double[] Wks1)
        {

            int nElement;

            double dValue;

            dValue = 0d;
            var loopTo = Wks1.Length - 1;
            for (nElement = 0; nElement <= loopTo; nElement++)
                dValue = dValue + Math.Pow(Wks1[nElement], 2d);

            return dValue;

        }

        public static double SumTotal(double[] Wks1)
        {

            int nElement;

            double dValue;

            dValue = 0d;
            var loopTo = Information.UBound(Wks1);
            for (nElement = Information.LBound(Wks1); nElement <= loopTo; nElement++)
                dValue = dValue + Wks1[nElement];

            return dValue;

        }

        public static double SumProduct(double[] Wks1, double[] Wks2)
        {

            int nElement;

            double dValue;

            dValue = 0d;
            if (Information.UBound(Wks1) == Information.UBound(Wks2))
            {

                var loopTo = Information.UBound(Wks1);
                for (nElement = Information.LBound(Wks1); nElement <= loopTo; nElement++)
                    dValue = dValue + Wks1[nElement] * Wks2[nElement];

            }

            return dValue;

        }

        public static double[,] CalcMInverse(double[,] Wks1)
        {

            const int cMaxElements = 10;

            int nElement;
            int nStartElement;
            int nEndElement;
            int nRow;
            var nRow1 = default(int);
            int nCol;

            double dValue;

            // Uses Gauss elimination method in order to calculate the inverse matrix [A]-1
            // Method: Puts matrix [A] at the left and the singular matrix [I] at the right:
            // [ a11 a12 a13 | 1 0 0 ]
            // [ a21 a22 a23 | 0 1 0 ]
            // [ a31 a32 a33 | 0 0 1 ]
            // Then using line operations, we try to build the singular matrix [I] at the left.
            // After we have finished, the inverse matrix [A]-1 (bij) will be at the right:
            // [ 1 0 0 | b11 b12 b13 ]
            // [ 0 1 0 | b21 b22 b23 ]
            // [ 0 0 1 | b31 b32 b33 ]

            // -----  get size of original matrix
            nStartElement = 1;
            nEndElement = Information.UBound(Wks1);

            // ----- Assign values from matrix [A] at the left
            var Wks2 = new double[nEndElement * 2 + 1, nEndElement * 2 + 1];
            var loopTo = nEndElement;
            for (nCol = nStartElement; nCol <= loopTo; nCol++)
            {
                var loopTo1 = nEndElement;
                for (nRow = nStartElement; nRow <= loopTo1; nRow++)
                    Wks2[nRow, nCol] = Wks1[nRow, nCol];
            }

            // ----- Assign values from singular matrix [I] at the right
            var loopTo2 = nEndElement;
            for (nCol = nStartElement; nCol <= loopTo2; nCol++)
            {
                var loopTo3 = nEndElement;
                for (nRow = nStartElement; nRow <= loopTo3; nRow++)
                {
                    if (nCol == nRow)
                    {
                        Wks2[nRow, nCol + nEndElement] = 1d;
                    }
                    else
                    {
                        Wks2[nRow, nCol + nEndElement] = 0d;
                    }
                }
            }

            // ----- Build the Singular matrix [I] at the left
            var loopTo4 = nEndElement;
            for (nElement = nStartElement; nElement <= loopTo4; nElement++)
            {

                // ----- Bring a non-zero element first by changes lines if necessary
                if (Wks2[nElement, nElement] == 0d)
                {

                    // ----- Find line with non-zero element
                    var loopTo5 = nEndElement;
                    for (nRow = nElement; nRow <= loopTo5; nRow++)
                    {
                        if (Wks2[nRow, nElement] != 0d)
                        {
                            nRow1 = nRow;
                            break;
                        }
                    }

                    // ----- Change line nElement with nRow1
                    var loopTo6 = nEndElement * 2;
                    for (nCol = nElement; nCol <= loopTo6; nCol++)
                    {
                        dValue = Wks2[nElement, nCol];
                        Wks2[nElement, nCol] = Wks2[nRow1, nCol];
                        Wks2[nRow1, nCol] = dValue;
                    }

                }

                dValue = Wks2[nElement, nElement];
                var loopTo7 = 2 * nEndElement;
                for (nCol = nElement; nCol <= loopTo7; nCol++)
                    Wks2[nElement, nCol] = Wks2[nElement, nCol] / dValue;

                // ----- For other lines, make a zero element by using:
                // Ai1=Aij-A11*(Aij/A11)
                // and change all the line using the same formula for other elements
                var loopTo8 = nEndElement;
                for (nRow = nStartElement; nRow <= loopTo8; nRow++)
                {
                    if (nRow == nElement & nRow == cMaxElements)
                        break; // Finished
                    if (nRow == nElement & nRow < cMaxElements)
                        nRow = nRow + 1; // Do not change that element (already equals to 1), go for next one

                    if (Wks2[nRow, nElement] != 0d) // if it is zero, stays as it is
                    {
                        dValue = Wks2[nRow, nElement] / Wks2[nElement, nElement];
                        var loopTo9 = 2 * nEndElement;
                        for (nCol = nElement; nCol <= loopTo9; nCol++)
                            Wks2[nRow, nCol] = Wks2[nRow, nCol] - Wks2[nElement, nCol] * dValue;
                    }
                }

            }

            // ----- Assign the right part to the Wks3
            var Wks3 = new double[Information.UBound(Wks1) + 1, Information.UBound(Wks1) + 1];
            var loopTo10 = nEndElement;
            for (nRow = nStartElement; nRow <= loopTo10; nRow++)
            {
                var loopTo11 = nEndElement;
                for (nCol = nStartElement; nCol <= loopTo11; nCol++)
                    Wks3[nRow, nCol] = Wks2[nRow, nEndElement + nCol];
            }
            //TODO: Suhail - Depends on VB
            //return (double[,])Microsoft.VisualBasic.Compatibility.VB6.Support.CopyArray(Wks3);
            return (double[,])(Wks3);

        }

        public static double[,] CalcMMult(double[,] Wks1, double[,] Wks2)
        {

            int nElement;
            int nStartElement;
            int nEndElement;
            int nRow;
            int nCol;

            // Calculates the product [A]*[A-1] which must be always equal to the Singular Matrix [I]
            // The same result must also come up for the product: [A-1]*[A]=[I]
            // You can try it using: Matrix_Mult(nRow, nCol) = Matrix_Mult(nRow, nCol) + Inverse_Matrix(nElement, nCol) * Matrix_A(nRow, nElement)

            nStartElement = Information.LBound(Wks1) + 1;
            nEndElement = Information.UBound(Wks1);

            var Wks3 = new double[nEndElement + 1, nEndElement + 1];

            var loopTo = nEndElement;
            for (nRow = nStartElement; nRow <= loopTo; nRow++)
            {
                var loopTo1 = nEndElement;
                for (nCol = nStartElement; nCol <= loopTo1; nCol++)
                {
                    var loopTo2 = nEndElement;
                    for (nElement = nStartElement; nElement <= loopTo2; nElement++)
                        Wks3[nRow, nCol] = Wks3[nRow, nCol] + Wks1[nRow, nElement] * Wks2[nElement, nCol];
                }
            }

            // ----- return the matric-multiplied array
            //TODO: Suhail - Depends on VB
            //return (double[,])Microsoft.VisualBasic.Compatibility.VB6.Support.CopyArray(Wks3);
            return (double[,])(Wks3);

        }

        public static double AzmVal(double dValue)
        {

            if (dValue >= modConstant.gcTwoPi)
            {
                dValue = dValue - modConstant.gcTwoPi;
            }
            else if (dValue < 0d)
            {
                dValue = dValue + modConstant.gcTwoPi;
            }

            return dValue;

        }

        public static double HsdVal(double dValue)
        {

            if (dValue > modConstant.gcPi)
            {
                dValue = dValue - modConstant.gcTwoPi;
            }
            else if (dValue < -modConstant.gcPi)
            {
                dValue = dValue + modConstant.gcTwoPi;
            }

            return dValue;

        }

        public static double TfcVal(double dValue)
        {

            if (dValue > modConstant.gcPi)
            {
                dValue = dValue - modConstant.gcTwoPi;
            }
            else if (dValue < -modConstant.gcPi)
            {
                dValue = dValue + modConstant.gcTwoPi;
            }

            return dValue;

        }

        public static double MinDouble(double dX, double dY)
        {

            if (dX < dY)
            {
                return dX;
            }
            else
            {
                return dY;
            }

        }

    }
}