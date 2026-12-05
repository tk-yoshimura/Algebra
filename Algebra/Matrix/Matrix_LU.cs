using DoubleDouble;
using System;
using System.Diagnostics;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int singular_pivot_exponent = -100;

        private static (int[] pivot, int pivot_det, Matrix l, Matrix u) LUKernel(Matrix m) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int n = m.Size;
            if (!IsFinite(m)) {
                return ([.. Enumerable.Range(0, n)], 1, Invalid(n), Invalid(n));
            }
            if (IsZero(m)) {
                return ([.. Enumerable.Range(0, n)], 1, Invalid(n), Zero(n));
            }

            int exponent = m.MaxExponent;
            ddouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, singular_pivot_exponent);
            if (sign == 0) {
                return (permutation, 0, Invalid(n), Zero(n));
            }

            var (lower, upper) = PivotedElimination.Unpack(factors);
            return (permutation, sign, new Matrix(lower, cloning: false), ScaleB(new Matrix(upper, cloning: false), exponent));
        }

        /// <summary>Computes the LU decomposition.</summary>
        public static (Matrix p, Matrix l, Matrix u) LU(Matrix m) {
            (int[] permutation, int sign, Matrix l, Matrix u) = LUKernel(m);
            Matrix p = sign == 0
                ? Identity(m.Size)
                : new Matrix(PivotedElimination.PermutationMatrix(permutation), cloning: false);
            return (p, l, u);
        }
    }
}
