using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericBHAModel.Utils
{
    public class Matrix
    {
        double[,] _matrix;

        public Matrix(int rows, int cols)
        {
            _matrix = new double[rows, cols];
        }

        public Matrix(Matrix m)
        {
            _matrix = new double[m.Rows, m.Cols];
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    _matrix[i, j] = m[i, j];
        }

        public int Rows { get { return _matrix.GetLength(0); } }
        public int Cols { get { return _matrix.GetLength(1); } }

        public double this[int x, int y]
        {
            get
            {
                return _matrix[x, y];
            }
            set
            {
                _matrix[x, y] = value;
            }
        }

        /// <summary>
        /// Solves a square matrix using Gaussian elimination.
        /// </summary>
        /// <param name="b">Length of b must be equal to number of Rows.</param>
        /// <param name="res">Result will have Length equal to number of Rows.</param>
        /// <returns>Returns whether or not the matrix has a unique solution.</returns>
        public bool Solve(out double[] res)
        {
            res = new double[Rows];
            double[,] m = _matrix;

            // keep track of swaps so that they can be reversed
            //int[] swaps = new int[Rows];
            //for (int i = 0; i < Rows; i++)
            //    swaps[i] = i;

            // pivot
            for (int r = 0; r < Rows - 1; r++)
            {
                int swapRow = r;
                for (int ri = r + 1; ri < Rows - 1; ri++)
                    if (m[ri, r] > m[swapRow, r])
                        swapRow = ri;

                if (m[swapRow, r] != 0)
                {
                    //int t = swaps[swapRow];
                    //swaps[swapRow] = r;
                    //swaps[r] = t;

                    double[] temp = new double[Rows + 1];
                    for (int c = 0; c < Rows + 1; c++)
                    {
                        temp[c] = m[swapRow, c];
                        m[swapRow, c] = m[r, c];
                        m[r, c] = temp[c];
                    }
                }
                else
                    return false; // the matrix has no unique solution if there is no non-zero coefficient
            }

            // forward elimination
            for (int r = 0; r < Rows - 1; r++)
            {
                for (int ri = r + 1; ri < Rows; ri++)
                {
                    double coeff = m[r, r];
                    double d = m[ri, r];
                    double factor = d / coeff;
                    for (int i = 0; i < Rows + 1; i++)
                        m[ri, i] = m[ri, i] - factor * m[r, i];
                }
            }

            // backward substituion
            for (int r = Rows - 1; r >= 0; r--)
            {
                double coeff = m[r, r];
                if (coeff == 0)
                    continue;// return false; // no solution if the coeff is 0

                for (int c = 0; c < Rows + 1; c++)
                    m[r, c] /= coeff;

                for (int ri = 0; ri < r; ri++)
                {
                    m[ri, Rows] -= m[ri, r] * m[r, Rows];
                    m[ri, r] = 0;
                }
            }

            // write out to result array in original row order
            for (int r = 0; r < Rows; r++)
            {
                //int swapRow = swaps[r];
                res[r] = m[r, Rows];
            }

            return true;
        }
        

        public Matrix Multiply(Matrix m)
        {
            if (this.Cols != m.Rows)
                return null;
            
            Matrix r = new Matrix(this.Rows, m.Cols);
            Parallel.For(0, Rows, i =>
                {
                    for (int j = 0; j < r.Cols; j++)
                        for (int k = 0; k < this.Cols; k++)
                            r[i, j] += this[i, k] * m[k, j];
                }
            );

            return r;
        }

        public Matrix Invert()
        {
            Matrix res = new Matrix(this);

            int[] perm;

            Matrix lum = Decompose(out perm);
            if (lum == null)
                return null;

            double[] b = new double[Rows];

            return this;
        }

        public Matrix Decompose(out int[] perm)
        {
            perm = new int[Rows];

            return this;
        }
    }
}
