using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        private static Matrix Invert2x2(Matrix m) {
            int exponent = m.MaxExponent;
            ddouble[,] scaled = ScaleB(m, -exponent).e;
            return DivideAdjugate(SmallMatrix.Adjugate2x2(scaled), SmallMatrix.Det2x2(scaled), exponent);
        }

        private static Matrix Invert3x3(Matrix m) {
            int exponent = m.MaxExponent;
            ddouble[,] scaled = ScaleB(m, -exponent).e;
            return DivideAdjugate(SmallMatrix.Adjugate3x3(scaled), SmallMatrix.Det3x3(scaled), exponent);
        }

        private static Matrix DivideAdjugate(ddouble[,] adjugate, ddouble determinant, int exponent) {
            ddouble divisor = ddouble.ScaleB(determinant, exponent);
            if ((ddouble.IsFinite(divisor) && ddouble.ILogB(divisor) >= -1022) || ddouble.IsZero(determinant)) {
                return new Matrix(adjugate, cloning: false) / divisor;
            }

            // Keep the quotient in range until the final exponent is applied.
            int determinantExponent = ddouble.ILogB(determinant);
            ddouble mantissa = ddouble.ScaleB(determinant, -determinantExponent);
            for (int i = 0; i < adjugate.GetLength(0); i++) {
                for (int j = 0; j < adjugate.GetLength(1); j++) {
                    ddouble value = adjugate[i, j];
                    if (!ddouble.IsZero(value)) {
                        int valueExponent = ddouble.ILogB(value);
                        adjugate[i, j] = ddouble.ScaleB(ddouble.ScaleB(value, -valueExponent) / mantissa,
                            valueExponent - determinantExponent - exponent);
                    }
                }
            }
            return new Matrix(adjugate, cloning: false);
        }

        /// <summary>Inverts the matrix using pivoted elimination.</summary>
        private static Matrix GaussianEliminate(Matrix m) {
            int exponent = m.MaxExponent;
            ddouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, singular_pivot_exponent);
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
            var (permutation, sign) = PivotedElimination.Factor(factors, singular_pivot_exponent);
            if (sign == 0) {
                return Vector.Invalid(m.Size);
            }

            const int safeRhsExponent = 512;
            int rhsExponent = v.MaxExponent;
            // Lift a tiny right-hand side before substitution so small quotients can survive.
            int shift = rhsExponent is >= -1074 and < -safeRhsExponent ? rhsExponent + safeRhsExponent : 0;
            Vector rhs = shift == 0 ? v : Vector.ScaleB(v, -shift);
            Vector solution = new(PivotedElimination.Solve(factors, permutation, rhs.v), cloning: false);
            if (rhsExponent > safeRhsExponent && !Vector.IsFinite(solution) && Vector.IsFinite(v)) {
                // Retry with headroom after an overflow, preserving the unscaled path for finite solutions.
                shift = rhsExponent - safeRhsExponent;
                rhs = Vector.ScaleB(v, -shift);
                solution = new Vector(PivotedElimination.Solve(factors, permutation, rhs.v), cloning: false);
            }
            return Vector.ScaleB(solution, shift - exponent);
        }
    }
}
