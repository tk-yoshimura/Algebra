using DoubleDouble;
using System;
using System.Diagnostics;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int singular_pivot_exponent = -200;

        private static (int[] pivot, int pivot_det, MatrixHP l, MatrixHP u) LUKernel(MatrixHP m) {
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
            qdouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, singular_pivot_exponent);
            if (sign == 0) {
                return (permutation, 0, Invalid(n), Zero(n));
            }

            var (lower, upper) = PivotedElimination.Unpack(factors);
            return (permutation, sign, new MatrixHP(lower, cloning: false), ScaleB(new MatrixHP(upper, cloning: false), exponent));
        }

        /// <summary>Computes the LU decomposition.</summary>
        public static (MatrixHP p, MatrixHP l, MatrixHP u) LU(MatrixHP m) {
            (int[] permutation, int sign, MatrixHP l, MatrixHP u) = LUKernel(m);
            MatrixHP p = sign == 0
                ? Identity(m.Size)
                : new MatrixHP(PivotedElimination.PermutationMatrix(permutation), cloning: false);
            return (p, l, u);
        }
    }
}
