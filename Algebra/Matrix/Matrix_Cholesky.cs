using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        /// <summary>Computes the Cholesky decomposition.</summary>
        public static Matrix Cholesky(Matrix m, bool enable_check_symmetric = true) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int n = m.Size;
            if ((enable_check_symmetric && !IsSymmetric(m)) || !IsFinite(m)) {
                return Invalid(n);
            }
            if (IsZero(m)) {
                return Zero(n);
            }

            int exponent = (m.MaxExponent / 2) * 2;
            Matrix scaled = ScaleB(m, -exponent);
            Matrix lower = new(CholeskyDecomposition.Factor(scaled.e), cloning: false);
            return ScaleB(lower, exponent / 2);
        }

        /// <summary>Inverts a symmetric positive definite matrix.</summary>
        public static Matrix InversePositiveSymmetric(Matrix m, bool enable_check_symmetric = true) {
            Matrix lower = Cholesky(m, enable_check_symmetric);
            return IsFinite(lower)
                ? new Matrix(InvertCholeskyFactor(lower.e), cloning: false)
                : Invalid(m.Size);
        }

        private static ddouble[,] InvertCholeskyFactor(ddouble[,] lower) {
            int size = lower.GetLength(0);
            ddouble[,] inverseLower = MatrixBuffer.Identity(size);
            for (int i = 0; i < size; i++) {
                ddouble reciprocal = 1d / lower[i, i];
                for (int j = 0; j < size; j++) {
                    inverseLower[i, j] *= reciprocal;
                }
                for (int j = i + 1; j < size; j++) {
                    ddouble multiplier = lower[j, i];
                    for (int k = 0; k < size; k++) {
                        inverseLower[j, k] -= inverseLower[i, k] * multiplier;
                    }
                }
            }

            ddouble[,] result = new ddouble[size, size];
            for (int i = 0; i < size; i++) {
                for (int j = 0; j <= i; j++) {
                    ddouble sum = ddouble.Zero;
                    for (int k = i; k < size; k++) {
                        sum += inverseLower[k, i] * inverseLower[k, j];
                    }
                    result[i, j] = result[j, i] = sum;
                }
            }
            return result;
        }

        /// <summary>Solves a linear system with a symmetric positive definite coefficient matrix.</summary>
        public static Vector SolvePositiveSymmetric(Matrix m, Vector v, bool enable_check_symmetric = true) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            Matrix lower = Cholesky(m, enable_check_symmetric);
            return IsFinite(lower)
                ? new Vector(CholeskyDecomposition.Solve(lower.e, v.v), cloning: false)
                : Vector.Invalid(m.Size);
        }
    }
}
