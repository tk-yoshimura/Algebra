using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        private static MatrixHP Invert2x2(MatrixHP m) {
            int exponent = m.MaxExponent;
            qdouble[,] scaled = ScaleB(m, -exponent).e;
            return DivideAdjugate(SmallMatrix.Adjugate2x2(scaled), SmallMatrix.Det2x2(scaled), exponent);
        }

        private static MatrixHP Invert3x3(MatrixHP m) {
            int exponent = m.MaxExponent;
            qdouble[,] scaled = ScaleB(m, -exponent).e;
            return DivideAdjugate(SmallMatrix.Adjugate3x3(scaled), SmallMatrix.Det3x3(scaled), exponent);
        }

        private static MatrixHP DivideAdjugate(qdouble[,] adjugate, qdouble determinant, int exponent) {
            qdouble divisor = qdouble.ScaleB(determinant, exponent);
            if ((qdouble.IsFinite(divisor) && qdouble.ILogB(divisor) >= -1022) || qdouble.IsZero(determinant)) {
                return new MatrixHP(adjugate, cloning: false) / divisor;
            }

            // Keep the quotient in range until the final exponent is applied.
            int determinantExponent = qdouble.ILogB(determinant);
            qdouble mantissa = qdouble.ScaleB(determinant, -determinantExponent);
            for (int i = 0; i < adjugate.GetLength(0); i++) {
                for (int j = 0; j < adjugate.GetLength(1); j++) {
                    qdouble value = adjugate[i, j];
                    if (!qdouble.IsZero(value)) {
                        int valueExponent = qdouble.ILogB(value);
                        adjugate[i, j] = qdouble.ScaleB(qdouble.ScaleB(value, -valueExponent) / mantissa,
                            valueExponent - determinantExponent - exponent);
                    }
                }
            }
            return new MatrixHP(adjugate, cloning: false);
        }

        /// <summary>Inverts the matrix using pivoted elimination.</summary>
        private static MatrixHP GaussianEliminate(MatrixHP m) {
            int exponent = m.MaxExponent;
            qdouble[,] factors = ScaleB(m, -exponent).e;
            var (permutation, sign) = PivotedElimination.Factor(factors, singular_pivot_exponent);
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
            var (permutation, sign) = PivotedElimination.Factor(factors, singular_pivot_exponent);
            if (sign == 0) {
                return VectorHP.Invalid(m.Size);
            }

            const int safeRhsExponent = 512;
            int rhsExponent = v.MaxExponent;
            // Lift a tiny right-hand side before substitution so small quotients can survive.
            int shift = rhsExponent is >= -1074 and < -safeRhsExponent ? rhsExponent + safeRhsExponent : 0;
            VectorHP rhs = shift == 0 ? v : VectorHP.ScaleB(v, -shift);
            VectorHP solution = new(PivotedElimination.Solve(factors, permutation, rhs.v), cloning: false);
            if (rhsExponent > safeRhsExponent && !VectorHP.IsFinite(solution) && VectorHP.IsFinite(v)) {
                // Retry with headroom after an overflow, preserving the unscaled path for finite solutions.
                shift = rhsExponent - safeRhsExponent;
                rhs = VectorHP.ScaleB(v, -shift);
                solution = new VectorHP(PivotedElimination.Solve(factors, permutation, rhs.v), cloning: false);
            }
            return VectorHP.ScaleB(solution, shift - exponent);
        }
    }
}
