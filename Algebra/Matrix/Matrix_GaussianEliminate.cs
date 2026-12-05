using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        private static Matrix Invert2x2(Matrix m) {
            int exponent = m.MaxExponent;
            ddouble[,] scaled = ScaleB(m, -exponent).e;
            return new Matrix(SmallMatrix.Adjugate2x2(scaled), cloning: false)
                / ddouble.Ldexp(SmallMatrix.Det2x2(scaled), exponent);
        }

        private static Matrix Invert3x3(Matrix m) {
            int exponent = m.MaxExponent;
            ddouble[,] scaled = ScaleB(m, -exponent).e;
            return new Matrix(SmallMatrix.Adjugate3x3(scaled), cloning: false)
                / ddouble.Ldexp(SmallMatrix.Det3x3(scaled), exponent);
        }

        /// <summary>Inverts the matrix using pivoted elimination.</summary>
        private static Matrix GaussianEliminate(Matrix m) {
            int exponent = m.MaxExponent;
            ddouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, SingularPivotExponent);
            if (sign == 0) {
                return Invalid(m.Size);
            }

            Matrix inverse = new(PivotedElimination.Invert(factors, permutation), cloning: false);
            return ScaleB(inverse, -exponent);
        }

        /// <summary>Solves a system of linear equations.</summary>
        public static Vector Solve(Matrix m, Vector v) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            if (!IsFinite(m)) {
                return Vector.Invalid(m.Size);
            }

            int exponent = m.MaxExponent;
            ddouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, SingularPivotExponent);
            if (sign == 0) {
                return Vector.Invalid(m.Size);
            }

            Vector solution = new(PivotedElimination.Solve(factors, permutation, v.v), cloning: false);
            return Vector.ScaleB(solution, -exponent);
        }
    }
}
