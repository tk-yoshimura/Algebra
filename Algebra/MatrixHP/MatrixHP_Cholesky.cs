using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Computes the Cholesky decomposition.</summary>
        public static MatrixHP Cholesky(MatrixHP m, bool enable_check_symmetric = true) {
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
            MatrixHP scaled = ScaleB(m, -exponent);
            MatrixHP lower = new(CholeskyDecomposition.Factor(scaled.e), cloning: false);
            return ScaleB(lower, exponent / 2);
        }

        /// <summary>Inverts a symmetric positive definite matrix.</summary>
        public static MatrixHP InversePositiveSymmetric(MatrixHP m, bool enable_check_symmetric = true) {
            MatrixHP lower = Cholesky(m, enable_check_symmetric);
            return IsFinite(lower)
                ? new MatrixHP(CholeskyDecomposition.Invert(lower.e), cloning: false)
                : Invalid(m.Size);
        }

        /// <summary>Solves a linear system with a symmetric positive definite coefficient matrix.</summary>
        public static VectorHP SolvePositiveSymmetric(MatrixHP m, VectorHP v, bool enable_check_symmetric = true) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            MatrixHP lower = Cholesky(m, enable_check_symmetric);
            return IsFinite(lower)
                ? new VectorHP(CholeskyDecomposition.Solve(lower.e, v.v), cloning: false)
                : VectorHP.Invalid(m.Size);
        }
    }
}
