using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        private static MatrixHP Invert2x2(MatrixHP m) {
            int exponent = m.MaxExponent;
            qdouble[,] scaled = ScaleB(m, -exponent).e;
            return new MatrixHP(SmallMatrix.Adjugate2x2(scaled), cloning: false)
                / qdouble.Ldexp(SmallMatrix.Det2x2(scaled), exponent);
        }

        private static MatrixHP Invert3x3(MatrixHP m) {
            int exponent = m.MaxExponent;
            qdouble[,] scaled = ScaleB(m, -exponent).e;
            return new MatrixHP(SmallMatrix.Adjugate3x3(scaled), cloning: false)
                / qdouble.Ldexp(SmallMatrix.Det3x3(scaled), exponent);
        }

        /// <summary>Inverts the matrix using pivoted elimination.</summary>
        private static MatrixHP GaussianEliminate(MatrixHP m) {
            int exponent = m.MaxExponent;
            qdouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, SingularPivotExponent);
            if (sign == 0) {
                return Invalid(m.Size);
            }

            MatrixHP inverse = new(PivotedElimination.Invert(factors, permutation), cloning: false);
            return ScaleB(inverse, -exponent);
        }

        /// <summary>Solves a system of linear equations.</summary>
        public static VectorHP Solve(MatrixHP m, VectorHP v) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            if (!IsFinite(m)) {
                return VectorHP.Invalid(m.Size);
            }

            int exponent = m.MaxExponent;
            qdouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, SingularPivotExponent);
            if (sign == 0) {
                return VectorHP.Invalid(m.Size);
            }

            VectorHP solution = new(PivotedElimination.Solve(factors, permutation, v.v), cloning: false);
            return VectorHP.ScaleB(solution, -exponent);
        }
    }
}
